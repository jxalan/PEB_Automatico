using Microsoft.AspNetCore.Mvc;
using PEB_Automatico.Api.Services;
using PEB_Automatico.Shared.Models;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;

namespace PEB_Automatico.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PEBController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IMemoryCache _cache;
        private readonly HistorialPEBService _historial;
        private readonly ColaPEBService _cola;
        private readonly string _ollamaUrl;
        private readonly string _promptsDir;

        public PEBController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IMemoryCache cache,
            HistorialPEBService historial,
            ColaPEBService cola)
        {
            _httpClientFactory = httpClientFactory;
            _cache    = cache;
            _historial = historial;
            _cola     = cola;
            _ollamaUrl  = configuration["Ollama:Url"] ?? "http://localhost:11434/v1/chat/completions";
            _promptsDir = Path.Combine(AppContext.BaseDirectory, "Prompts");
        }

        // Endpoint: generar PEB con IA (Ollama)
        [HttpPost("generar")]
        public async Task<ActionResult<PEBContrato>> GenerarPeb([FromBody] PEBRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.TextoEIR))
                return BadRequest("Los requerimientos EIR no pueden estar vacios.");

            // Cache check
            var hashEIR = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.TextoEIR + request.ModeloIA)));
            if (_cache.TryGetValue(hashEIR, out PEBContrato? pebCacheado) && pebCacheado is not null)
                return Ok(pebCacheado);

            try
            {
                var httpClient = _httpClientFactory.CreateClient("ollama");
                var systemPrompt = await BuildSystemPromptAsync(request.TipoProyecto);

                var requestBody = new
                {
                    model = request.ModeloIA,
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user",   content = request.TextoEIR }
                    },
                    response_format = new { type = "json_object" },
                    temperature = 0.0
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(_ollamaUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Error de Ollama: {error}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();

                string? contentString;
                try
                {
                    using var jsonDoc = JsonDocument.Parse(jsonResponse);
                    contentString = jsonDoc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();
                }
                catch (JsonException)
                {
                    contentString = jsonResponse;
                }

                if (string.IsNullOrWhiteSpace(contentString))
                    return StatusCode(500, "El modelo devolvio una respuesta vacia.");

                contentString = LimpiarJson(contentString);

                PEBContrato? contratoGenerado;
                try
                {
                    var opcionesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    contratoGenerado = JsonSerializer.Deserialize<PEBContrato>(contentString, opcionesJson);
                }
                catch (JsonException ex)
                {
                    var preview = contentString.Length > 500 ? contentString[..500] + "..." : contentString;
                    return StatusCode(500, $"El modelo devolvio JSON invalido: {ex.Message}\n\nVista previa:\n{preview}");
                }

                if (contratoGenerado is null)
                    return StatusCode(500, "No se pudo deserializar la respuesta del modelo.");

                _cache.Set(hashEIR, contratoGenerado, TimeSpan.FromHours(24));
                return Ok(contratoGenerado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // Endpoint SSE: streaming de tokens desde Ollama
        [HttpPost("stream")]
        public async Task StreamPeb([FromBody] PEBRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request?.TextoEIR))
            {
                Response.StatusCode = 400;
                return;
            }

            Response.ContentType = "text/event-stream";
            Response.Headers["Cache-Control"] = "no-cache";
            Response.Headers["X-Accel-Buffering"] = "no";

            await Response.Body.FlushAsync(cancellationToken);

            var httpClient = _httpClientFactory.CreateClient("ollama");
            var systemPrompt = await BuildSystemPromptAsync(request.TipoProyecto);

            // Estimated token budget for progress calculation (~2000 tokens for a full PEB)
            const int estimatedTokens = 2000;
            int receivedTokens = 0;

            var requestBody = new
            {
                model = request.ModeloIA,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user",   content = request.TextoEIR }
                },
                response_format = new { type = "json_object" },
                temperature = 0.0,
                stream = true
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, _ollamaUrl)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            var fullJson = new StringBuilder();

            try
            {
                using var ollamaResponse = await httpClient.SendAsync(
                    httpRequest,
                    HttpCompletionOption.ResponseHeadersRead,
                    cancellationToken);

                if (!ollamaResponse.IsSuccessStatusCode)
                {
                    var err = await ollamaResponse.Content.ReadAsStringAsync(cancellationToken);
                    await WriteSseEvent(Response, "error", err, cancellationToken);
                    return;
                }

                using var stream = await ollamaResponse.Content.ReadAsStreamAsync(cancellationToken);
                using var reader = new System.IO.StreamReader(stream);

                while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
                {
                    var line = await reader.ReadLineAsync(cancellationToken);
                    if (string.IsNullOrEmpty(line)) continue;

                    // OpenAI-compatible SSE: "data: {...}"
                    if (line.StartsWith("data: "))
                        line = line["data: ".Length..].Trim();

                    if (line == "[DONE]") break;

                    string? tokenText = null;
                    bool isDone = false;

                    try
                    {
                        using var tokenDoc = JsonDocument.Parse(line);
                        var root = tokenDoc.RootElement;

                        // OpenAI-style chunk: choices[0].delta.content
                        if (root.TryGetProperty("choices", out var choices) &&
                            choices.GetArrayLength() > 0)
                        {
                            var delta = choices[0];
                            if (delta.TryGetProperty("delta", out var d) &&
                                d.TryGetProperty("content", out var ct))
                                tokenText = ct.GetString();

                            if (delta.TryGetProperty("finish_reason", out var fr) &&
                                fr.ValueKind != JsonValueKind.Null &&
                                fr.GetString() == "stop")
                                isDone = true;
                        }
                        // Ollama native style: response + done
                        else if (root.TryGetProperty("response", out var resp))
                        {
                            tokenText = resp.GetString();
                            if (root.TryGetProperty("done", out var doneEl) && doneEl.GetBoolean())
                                isDone = true;
                        }
                    }
                    catch (JsonException) { continue; }

                    if (!string.IsNullOrEmpty(tokenText))
                    {
                        fullJson.Append(tokenText);
                        receivedTokens++;

                        int progress = (int)Math.Min(99.0 * receivedTokens / estimatedTokens, 99);
                        var tokenPayload = JsonSerializer.Serialize(new { token = tokenText, progress });
                        await WriteSseEvent(Response, "token", tokenPayload, cancellationToken);
                    }

                    if (isDone) break;
                }

                // Parse and return the completed JSON
                var rawJson = LimpiarJson(fullJson.ToString());
                var opcionesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var contrato = JsonSerializer.Deserialize<PEBContrato>(rawJson, opcionesJson);

                if (contrato is null)
                {
                    await WriteSseEvent(Response, "error", "No se pudo deserializar el JSON del modelo.", cancellationToken);
                    return;
                }

                var resultPayload = JsonSerializer.Serialize(contrato);
                await WriteSseEvent(Response, "done", resultPayload, cancellationToken);
            }
            catch (OperationCanceledException) { /* client disconnected */ }
            catch (Exception ex)
            {
                await WriteSseEvent(Response, "error", ex.Message, cancellationToken);
            }
        }

        private static async Task WriteSseEvent(
            HttpResponse response, string eventType, string data, CancellationToken ct)
        {
            var bytes = Encoding.UTF8.GetBytes($"event: {eventType}\ndata: {data}\n\n");
            await response.Body.WriteAsync(bytes, ct);
            await response.Body.FlushAsync(ct);
        }

        // ?? Endpoint: generar Word .docx desde PEBContrato ???????????????????
        [HttpPost("generar-word")]
        public IActionResult GenerarWord([FromBody] PEBContrato peb)
        {
            if (peb is null)
                return BadRequest("El cuerpo de la solicitud no puede ser nulo.");

            try
            {
                var bytes = WordDocumentService.GenerarPEB(peb);
                var id = string.IsNullOrWhiteSpace(peb.InfoProyecto?.IdProyecto)
                    ? (peb.Proyecto ?? "SinNombre").Replace(" ", "_")
                    : peb.InfoProyecto.IdProyecto;
                var nombreArchivo = $"PEB_{id}_{DateTime.Now:yyyyMMdd}.docx";
                return File(bytes,
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    nombreArchivo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error generando documento Word: {ex.Message}");
            }
        }

        // Endpoint: validación EIR ? PEB (Mejora 1)
        [HttpPost("validar")]
        public ActionResult<ValidacionEIR> ValidarEIR([FromBody] ValidarEIRRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.TextoEIR) || request.Peb is null)
                return BadRequest("Se requiere TextoEIR y Peb.");
            var resultado = ValidadorEIRService.ValidarCobertura(request.TextoEIR, request.Peb);
            return Ok(resultado);
        }

        // Endpoint: encolar trabajo via SignalR (Mejora 6)
        [HttpPost("encolar")]
        public async Task<ActionResult<string>> EncolarPeb([FromBody] PEBRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.TextoEIR))
                return BadRequest("TextoEIR requerido.");
            var jobId = await _cola.EnviarAsync(request);
            return Ok(jobId);
        }

        // Endpoints historial (Mejora 3)
        [HttpGet("historial")]
        public async Task<ActionResult<List<VersionPEB>>> ObtenerHistorial()
            => Ok(await _historial.ObtenerTodos());

        [HttpPost("historial")]
        public async Task<IActionResult> GuardarVersion([FromBody] VersionPEB version)
        {
            if (version is null) return BadRequest();
            await _historial.Guardar(version);
            return Ok();
        }

        [HttpDelete("historial/{id}")]
        public async Task<IActionResult> EliminarVersion(string id)
        {
            var eliminado = await _historial.EliminarPorId(id);
            return eliminado ? Ok() : NotFound();
        }

        // Load system prompt from file, concatenating base + type-specific
        private async Task<string> BuildSystemPromptAsync(TipoProyecto tipo = TipoProyecto.General)
        {
            var baseFile = Path.Combine(_promptsDir, "base_iso19650.txt");
            var basePrompt = System.IO.File.Exists(baseFile)
                ? await System.IO.File.ReadAllTextAsync(baseFile)
                : BuildSystemPromptFallback();

            var tipoFile = tipo switch
            {
                TipoProyecto.EdificacionResidencial => "edificacion_residencial.txt",
                TipoProyecto.Infraestructura        => "infraestructura.txt",
                TipoProyecto.Hospital               => "hospital.txt",
                TipoProyecto.DataCenter             => "data_center.txt",
                _                                   => string.Empty
            };

            if (!string.IsNullOrEmpty(tipoFile))
            {
                var tipoPath = Path.Combine(_promptsDir, tipoFile);
                if (System.IO.File.Exists(tipoPath))
                {
                    var tipoPrompt = await System.IO.File.ReadAllTextAsync(tipoPath);
                    return $"{basePrompt}\n\n{tipoPrompt}";
                }
            }

            return basePrompt;
        }

        // Fallback hardcoded prompt (used only if Prompts/base_iso19650.txt is missing)
        private static string BuildSystemPromptFallback() =>
            "Eres un BIM Manager Senior certificado ISO 19650-2 y experto en la Estrategia Nacional Plan BIM Peru (MEF, D.S. 329-2020-EF).\n"
          + "Analiza el EIR y genera un PEB completo segun el Formato N° 05 MEF / ISO 19650-2 Anexo A.\n\n"
          + "REGLA ABSOLUTA: Responde EXCLUSIVAMENTE con JSON valido. CERO texto adicional. CERO markdown. Empieza con { y termina con }.\n"
          + "Rellena TODOS los campos. Nunca uses null. Si no hay dato explicito usa estandares profesionales ISO 19650 / Plan BIM Peru.\n\n"
          + "ESTRUCTURA JSON REQUERIDA:\n"
          + "{\n"
          + "  \"proyecto\": \"<nombre>\",\n"
          + "  \"fase\": \"<ej: Fase 2 - Diseno Ejecutivo>\",\n"
          + "  \"infoProyecto\": {\n"
          + "    \"codigoCui\": \"<codigo Invierte.pe o SNIP>\",\n"
          + "    \"idProyecto\": \"<ej: PRY-2025-001>\",\n"
          + "    \"nombreProyecto\": \"<nombre completo>\",\n"
          + "    \"descripcion\": \"<alcance>\",\n"
          + "    \"cliente\": \"<nombre>\",\n"
          + "    \"entidadEjecutora\": \"<ej: Municipalidad Provincial de Lima>\",\n"
          + "    \"contactoCliente\": \"<nombre y correo>\",\n"
          + "    \"faseIso19650\": \"<ej: Fase 2 - Diseno>\",\n"
          + "    \"ubicacion\": \"<ciudad, pais>\",\n"
          + "    \"departamento\": \"<ej: Lima>\",\n"
          + "    \"provincia\": \"<ej: Lima>\",\n"
          + "    \"distrito\": \"<ej: Miraflores>\",\n"
          + "    \"direccionObra\": \"<direccion completa>\",\n"
          + "    \"sistemaCoordenadas\": \"WGS84 / UTM Zona 18S\",\n"
          + "    \"numeroContrato\": \"<numero>\",\n"
          + "    \"fechaInicio\": \"<YYYY-MM-DD>\",\n"
          + "    \"fechaFin\": \"<YYYY-MM-DD>\",\n"
          + "    \"presupuestoReferencial\": \"<ej: S/ 5,000,000>\",\n"
          + "    \"disciplinas\": \"ARQ, EST, MEP\",\n"
          + "    \"nivelGobierno\": \"<Local / Regional / Nacional>\"\n"
          + "  },\n"
          + "  \"equipoEjecucion\": [\n"
          + "    { \"rolOficial\": \"Lider BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"liderbim@empresa.com\", \"telefono\": \"\", \"certificacion\": \"ISO 19650\", \"disciplina\": \"Gestion\", \"nivelAccesoCDE\": \"Administrador\" },\n"
          + "    { \"rolOficial\": \"Gestor BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"gestorbim@empresa.com\", \"telefono\": \"\", \"certificacion\": \"\", \"disciplina\": \"Gestion\", \"nivelAccesoCDE\": \"Administrador\" },\n"
          + "    { \"rolOficial\": \"Coordinador BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"coordinador@empresa.com\", \"telefono\": \"\", \"certificacion\": \"\", \"disciplina\": \"ARQ\", \"nivelAccesoCDE\": \"Editor\" },\n"
          + "    { \"rolOficial\": \"Modelador BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"modelador@empresa.com\", \"telefono\": \"\", \"certificacion\": \"\", \"disciplina\": \"ARQ\", \"nivelAccesoCDE\": \"Contribuidor\" },\n"
          + "    { \"rolOficial\": \"Supervisor BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Cliente\", \"correo\": \"supervisor@cliente.com\", \"telefono\": \"\", \"certificacion\": \"\", \"disciplina\": \"Supervision\", \"nivelAccesoCDE\": \"Lector\" }\n"
          + "  ],\n"
          + "  \"matrizRaci\": [\n"
          + "    { \"hito\": \"Elaboracion del PEB\", \"liderBim\": \"A\", \"gestorBim\": \"R\", \"coordinadorBim\": \"R\", \"modeladorBim\": \"C\", \"supervisorBim\": \"I\", \"cliente\": \"A\" },\n"
          + "    { \"hito\": \"Modelo BIM LOD 200\", \"liderBim\": \"A\", \"gestorBim\": \"C\", \"coordinadorBim\": \"R\", \"modeladorBim\": \"R\", \"supervisorBim\": \"C\", \"cliente\": \"I\" },\n"
          + "    { \"hito\": \"Coordinacion MEP LOD 300\", \"liderBim\": \"A\", \"gestorBim\": \"C\", \"coordinadorBim\": \"R\", \"modeladorBim\": \"R\", \"supervisorBim\": \"C\", \"cliente\": \"I\" },\n"
          + "    { \"hito\": \"Entrega Final As-Built\", \"liderBim\": \"A\", \"gestorBim\": \"R\", \"coordinadorBim\": \"R\", \"modeladorBim\": \"C\", \"supervisorBim\": \"A\", \"cliente\": \"A\" }\n"
          + "  ],\n"
          + "  \"objetivosBim\": [\n"
          + "    { \"prioridad\": \"Alta\", \"usoBim\": \"Modelado BIM\", \"descripcion\": \"<objetivo>\", \"usosBim\": \"<usos>\", \"fase\": \"Diseno\", \"responsable\": \"Coordinador BIM\", \"software\": \"Revit 2024\" }\n"
          + "  ],\n"
          + "  \"hitosEntrega\": [\n"
          + "    { \"nombre\": \"Modelo Conceptual ARQ\", \"fecha\": \"<YYYY-MM-DD>\", \"fase\": \"Fase 1\", \"entregable\": \"Modelo BIM Arquitectonico\", \"formato\": \".rvt, .ifc, .pdf\", \"loinAlfanumerico\": \"LOI 2\", \"loinGeometrico\": \"LOD 200\", \"disciplinas\": \"ARQ\", \"responsable\": \"Coordinador BIM\", \"criteriosAceptacion\": \"Sin clashes criticos\", \"estadoCDE\": \"SHA\" }\n"
          + "  ],\n"
          + "  \"configCDE\": {\n"
          + "    \"plataforma\": \"Autodesk Construction Cloud (ACC)\",\n"
          + "    \"urlCDE\": \"https://acc.autodesk.com/proyecto\",\n"
          + "    \"administrador\": \"<nombre del BIM Manager>\",\n"
          + "    \"descripcionWIP\": \"Trabajo en Progreso — edicion activa del autor\",\n"
          + "    \"descripcionSHA\": \"Compartido — en revision por Coordinador BIM\",\n"
          + "    \"descripcionPUB\": \"Publicado — aprobado y liberado al cliente\",\n"
          + "    \"descripcionARCH\": \"Archivado — version historica inmutable\",\n"
          + "    \"contenedoresWIP\": \"WIP/ARQ, WIP/EST, WIP/MEP\",\n"
          + "    \"contenedoresSHA\": \"SHA/Coordinacion\",\n"
          + "    \"contenedoresPUB\": \"PUB/Entregables\",\n"
          + "    \"contenedoresARCH\": \"ARCH/Historico\",\n"
          + "    \"politicaVersionado\": \"Revision alfabetica A,B,C para WIP; numerica 01,02 para PUB\",\n"
          + "    \"politicaBackup\": \"Backup diario automatico en CDE + copia local semanal\"\n"
          + "  },\n"
          + "  \"normas\": {\n"
          + "    \"patronNomenclatura\": \"[Proyecto]-[Orig]-[Zona]-[Nivel]-[Tipo]-[Disc]-[Num]\",\n"
          + "    \"ejemploNomenclatura\": \"<ej: HOSP-ABC-Z01-N03-MOD-ARQ-0001.rvt>\",\n"
          + "    \"codigoProyecto\": \"<ej: HOSP>\",\n"
          + "    \"codigosDisciplina\": \"ARQ=Arquitectura, EST=Estructura, MEP=Instalaciones\",\n"
          + "    \"codigosTipoDocumento\": \"MOD=Modelo, PLN=Plano, ESP=Especificacion\",\n"
          + "    \"codigosZona\": \"Z01=Bloque A, Z02=Bloque B\",\n"
          + "    \"codigosNivel\": \"N00=Sotano, N01=Piso 1, N02=Piso 2\",\n"
          + "    \"sistemaClasificacion\": \"OmniClass 2012 / Uniclass 2015\",\n"
          + "    \"tablaOmniClass21\": \"21-01 02 00 Substructure, 21-02 10 00 Shell, 21-03 00 00 Interiors\",\n"
          + "    \"tablaOmniClass23\": \"23-13 31 00 Concrete, 23-17 00 00 Steel, 23-21 11 00 Plumbing\",\n"
          + "    \"versionUniclass\": \"Uniclass 2015 Rev 1.7\",\n"
          + "    \"metodosValidacion\": \"Clash Detection Navisworks, COBie, IFC Validation Solibri\",\n"
          + "    \"frecuenciaRevision\": \"Quincenal y antes de cada hito de entrega\",\n"
          + "    \"herramientaClash\": \"Navisworks Manage 2024\",\n"
          + "    \"herramientaValidacion\": \"Solibri Office / BIMCollab Zoom\",\n"
          + "    \"responsableQC\": \"Coordinador BIM\"\n"
          + "  },\n"
          + "  \"reglasAuditoria\": [\n"
          + "    { \"categoriaRevit\": \"OST_Walls\", \"parametroRequerido\": \"Uniclass_Code\", \"tipoDato\": \"String\", \"condicion\": \"No_Vacio\", \"valorEsperado\": \"N/A\", \"codigoOmniClass\": \"21-02 10 10\" },\n"
          + "    { \"categoriaRevit\": \"OST_Doors\", \"parametroRequerido\": \"ID_Elemento\", \"tipoDato\": \"String\", \"condicion\": \"No_Vacio\", \"valorEsperado\": \"N/A\", \"codigoOmniClass\": \"21-03 12 00\" },\n"
          + "    { \"categoriaRevit\": \"OST_Floors\", \"parametroRequerido\": \"Nivel_Referencia\", \"tipoDato\": \"String\", \"condicion\": \"No_Vacio\", \"valorEsperado\": \"N/A\", \"codigoOmniClass\": \"21-03 31 00\" },\n"
          + "    { \"categoriaRevit\": \"OST_StructuralColumns\", \"parametroRequerido\": \"OmniClass_Code\", \"tipoDato\": \"String\", \"condicion\": \"No_Vacio\", \"valorEsperado\": \"N/A\", \"codigoOmniClass\": \"21-01 12 20\" }\n"
          + "  ],\n"
          + "  \"gestionInfo\": {\n"
          + "    \"plataformaCDE\": \"Autodesk Construction Cloud (ACC)\",\n"
          + "    \"urlCDE\": \"https://acc.autodesk.com/proyecto\",\n"
          + "    \"administradorCDE\": \"<nombre>\",\n"
          + "    \"estadoWIP\": \"Trabajo en progreso\",\n"
          + "    \"estadoShared\": \"Compartido — en revision\",\n"
          + "    \"estadoPublished\": \"Publicado — aprobado\",\n"
          + "    \"estadoArchived\": \"Archivado\",\n"
          + "    \"patronNombramiento\": \"[PROJ]-[ORIG]-[DISC]-[TYPE]-[ZONE]-[LEV]-[SEQ]\",\n"
          + "    \"ejemploNombramiento\": \"HOSP-ABC-ARQ-MOD-Z01-N03-0001.rvt\",\n"
          + "    \"codigosDisciplina\": \"ARQ, EST, MEP\",\n"
          + "    \"codigosTipoDocumento\": \"MOD=Modelo, PLN=Plano\",\n"
          + "    \"codigosEstado\": \"S0=WIP, S1=SHA, S2=PUB\",\n"
          + "    \"politicaVersionado\": \"A,B,C para WIP; 01,02 para PUB\",\n"
          + "    \"politicaBackup\": \"Backup diario CDE + copia semanal local\"\n"
          + "  },\n"
          + "  \"matrizResponsabilidades\": [\n"
          + "    { \"rol\": \"BIM Manager\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"bimmanager@empresa.com\", \"funciones\": \"Liderar estrategia BIM y CDE\", \"nivelAccesoCDE\": \"Administrador\", \"raci\": \"A\" },\n"
          + "    { \"rol\": \"Coordinador BIM\", \"nombre\": \"Por asignar\", \"empresa\": \"Empresa Lider\", \"correo\": \"coordinador@empresa.com\", \"funciones\": \"Coordinar disciplinas y clash detection\", \"nivelAccesoCDE\": \"Editor\", \"raci\": \"R\" }\n"
          + "  ],\n"
          + "  \"estandares\": {\n"
          + "    \"versionRevit\": \"Revit 2024\",\n"
          + "    \"softwareModelado\": \"Revit 2024, AutoCAD 2024\",\n"
          + "    \"softwareCoordinacion\": \"Navisworks Manage 2024\",\n"
          + "    \"sistemaClasificacion\": \"OmniClass 2012 / Uniclass 2015\",\n"
          + "    \"unidadesMedida\": \"SI - metros y kilogramos\",\n"
          + "    \"formatoIntercambio\": \"IFC 4.0\",\n"
          + "    \"esquemaIfc\": \"IFC4 ADD2 TC1\",\n"
          + "    \"nivelInformacion\": \"LOD 300 / LOI 3\",\n"
          + "    \"nomenclaturaArchivos\": \"[Proyecto]-[Disc]-[Tipo]-[Zona]-[Nivel]\",\n"
          + "    \"esquemaNomenclatura\": \"HOSP-ARQ-MOD-Z01-N03-0001.rvt\",\n"
          + "    \"pluginsRequeridos\": \"Dynamo 2.x, BIMcollab Zoom 6.x\",\n"
          + "    \"plantillasRevit\": \"plantilla corporativa ISO19650.rte\",\n"
          + "    \"bibliotecaFamilias\": \"biblioteca ISO 19650 corporativa v3\"\n"
          + "  },\n"
          + "  \"colaboracion\": {\n"
          + "    \"plataformaCDE\": \"Autodesk Construction Cloud (ACC)\",\n"
          + "    \"urlCDE\": \"https://acc.autodesk.com/proyecto\",\n"
          + "    \"flujoAprobacion\": \"WIP > SHA > PUB > ARCH\",\n"
          + "    \"frecuenciaCoordinacion\": \"Reunion BIM semanal\",\n"
          + "    \"herramientaClash\": \"Navisworks Manage 2024\",\n"
          + "    \"frecuenciaClash\": \"Quincenal\",\n"
          + "    \"protocoloComunicacion\": \"Microsoft Teams + correo oficial\",\n"
          + "    \"herramientaRFI\": \"Autodesk Construction Cloud RFIs\",\n"
          + "    \"procesoRFI\": \"RFI emitido > 48h respuesta > cierre en CDE\"\n"
          + "  },\n"
          + "  \"infraestructura\": {\n"
          + "    \"hardwareMinimo\": \"Intel Core i7 12a gen, RAM 32 GB, GPU 8 GB VRAM\",\n"
          + "    \"sistemaOperativo\": \"Windows 10/11 64-bit\",\n"
          + "    \"almacenamientoLocal\": \"SSD NVMe 500 GB minimo\",\n"
          + "    \"conexionRed\": \"100 Mbps simetrico\",\n"
          + "    \"pluginsRevit\": \"Dynamo 2.x, BIMcollab Zoom 6.x, Enscape 3.x\",\n"
          + "    \"softwareAdicional\": \"Navisworks Manage 2024, Solibri Office\",\n"
          + "    \"seguridad\": \"VPN corporativa, autenticacion 2FA en CDE\",\n"
          + "    \"capacitacion\": \"8h taller ISO 19650, 4h taller CDE\"\n"
          + "  }\n"
          + "}\n\n"
          + "Categorias Revit: muros=OST_Walls, puertas=OST_Doors, ventanas=OST_Windows, columnas=OST_StructuralColumns, "
          + "vigas=OST_StructuralFraming, losas=OST_Floors, techos=OST_Roofs, tuberias=OST_PipeCurves, ductos=OST_DuctCurves, luminarias=OST_LightingFixtures.\n"
          + "Condiciones: No_Vacio, Mayor_Que, Menor_Que, Igual_a, Contiene, Es_Verdadero.\n"
          + "Codigos OmniClass Table 21 frecuentes: 21-01=Substructure, 21-02=Shell, 21-03=Interiors, 21-04=Services, 21-05=Equipment.\n"
          + "Usos BIM Plan BIM Peru: Modelado BIM, Coordinacion 3D, Deteccion de Interferencias, Planificacion 4D, Gestion de Costos 5D, Modelo As-Built, Generacion de Planos 2D, Presupuesto de Obra.";

        // ?? Limpieza defensiva del JSON devuelto por el modelo ????????????????
        private static string LimpiarJson(string raw)
        {
            raw = Regex.Replace(raw, @"```(?:json)?", string.Empty, RegexOptions.IgnoreCase).Trim();

            var inicio = raw.IndexOf('{');
            var fin    = raw.LastIndexOf('}');

            if (inicio >= 0 && fin > inicio)
                raw = raw[inicio..(fin + 1)];

            return raw.Trim();
        }
    }

    public class ValidarEIRRequest
    {
        public string TextoEIR { get; set; } = string.Empty;
        public PEBContrato? Peb { get; set; }
    }
}
