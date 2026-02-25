using Microsoft.AspNetCore.Mvc;
using PEB_Automatico.Api.Services;
using PEB_Automatico.Shared.Models;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        private readonly ILogger<PEBController> _logger;
        private readonly string _ollamaUrl;
        private readonly string _promptsDir;
        private readonly int _numGpu;
        private readonly int _numThread;
        private readonly int _numCtx;

        public PEBController(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IMemoryCache cache,
            HistorialPEBService historial,
            ColaPEBService cola,
            ILogger<PEBController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _cache    = cache;
            _historial = historial;
            _cola     = cola;
            _logger   = logger;
            _ollamaUrl  = configuration["Ollama:Url"] ?? "http://localhost:11434/v1/chat/completions";
            _promptsDir = Path.Combine(AppContext.BaseDirectory, "Prompts");
            _numGpu    = configuration.GetValue<int>("Ollama:NumGPU", 20);
            _numThread = configuration.GetValue<int>("Ollama:NumThread", 8);
            _numCtx    = configuration.GetValue<int>("Ollama:ContextoMaxTokens", 8192);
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

                var requestBody = new OllamaRequest
                {
                    model = request.ModeloIA,
                    messages = new[]
                    {
                        new OllamaMessage { role = "system", content = systemPrompt },
                        new OllamaMessage { role = "user",   content = request.TextoEIR }
                    },
                    format = "json",
                    temperature = 0.0,
                    options = new OllamaOptions { num_gpu = _numGpu, num_thread = _numThread, num_ctx = _numCtx }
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

                PEBContrato? contratoGenerado = ExtraerYDeserializarPEB(contentString, _logger);
                if (contratoGenerado is null)
                {
                    var preview = contentString.Length > 500 ? contentString[..500] + "..." : contentString;
                    return StatusCode(500, $"El modelo devolvio JSON invalido.\n\nVista previa:\n{preview}");
                }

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

            // Estimated chars for a full PEB JSON (~8000 chars). Used for real progress tracking.
            const int estimatedChars = 8000;
            int receivedTokens = 0;

            // Guard: truncate EIR if it exceeds ~25000 chars (~6000 tokens).
            // This reserves space in the num_ctx (8192) window for the system prompt and response.
            const int maxEirChars = 25000;
            var eirText = request.TextoEIR;
            if (eirText.Length > maxEirChars)
            {
                _logger.LogWarning("EIR truncado de {Original} a {Max} chars para caber en num_ctx.",
                    eirText.Length, maxEirChars);
                eirText = eirText[..maxEirChars];
            }

            // Wrap EIR in XML tags and repeat JSON instruction before and after.
            // This is the most reliable pattern for forcing JSON output in streaming mode.
            var userContent =
                "INSTRUCCION: Responde UNICAMENTE con JSON valido segun el esquema del system prompt. Sin texto. Sin markdown.\n\n"
                + "<eir_document>\n"
                + eirText
                + "\n</eir_document>\n\n"
                + "Genera el PEB completo en JSON. Empieza AHORA con {";

            var requestBody = new OllamaRequest
            {
                model = request.ModeloIA,
                messages = new[]
                {
                    new OllamaMessage { role = "system", content = systemPrompt },
                    new OllamaMessage { role = "user",   content = userContent }
                },
                format = "json",
                temperature = 0.0,
                stream = true,
                options = new OllamaOptions { num_gpu = _numGpu, num_thread = _numThread, num_ctx = _numCtx }
            };

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, _ollamaUrl)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            // format="json" guarantees Ollama starts the response with '{'. No pre-fill needed.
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

                        // Emit every 3 tokens; progress based on actual chars accumulated
                        if (receivedTokens % 3 == 0 || receivedTokens <= 5)
                        {
                            int progress = (int)Math.Min(95.0 * fullJson.Length / estimatedChars, 95);
                            var tokenPayload = JsonSerializer.Serialize(new { token = tokenText, progress });
                            await WriteSseEvent(Response, "token", tokenPayload, cancellationToken);
                        }
                    }

                    if (isDone) break;
                }

                // Parse and return the completed JSON
                var rawCollected = fullJson.ToString();
                _logger.LogInformation("Stream: {Chars} chars recibidos del modelo.", rawCollected.Length);

                // Diagnostic log: show first 1000 chars of raw output (sanitized for console safety)
                var rawPreviewLog = rawCollected.Length > 1000 ? rawCollected[..1000] : rawCollected;
                var safeRawLog = new string(rawPreviewLog.Select(c => c < 128 ? c : '?').ToArray());
                _logger.LogInformation("Stream RAW (primeros 1000c): {Raw}", safeRawLog);

                // Detect Ollama metadata response (returned when model is not found or format is wrong)
                if (rawCollected.Contains("\"base_model\"") || rawCollected.Contains("\"model_info\""))
                {
                    await WriteSseEvent(Response, "error",
                        "Ollama devolvio metadatos en lugar de un PEB. Verifica que el modelo este instalado: ejecuta 'ollama list' y confirma que el nombre sea exactamente 'phi3.5' o 'mistral'.", cancellationToken);
                    return;
                }

                var rawJson = LimpiarJson(rawCollected);

                if (string.IsNullOrWhiteSpace(rawJson) || rawJson == "{}")
                {
                    await WriteSseEvent(Response, "error",
                        "El modelo devolvio una respuesta vacia. Verifica que Ollama este corriendo y el modelo este descargado.", cancellationToken);
                    return;
                }

                var contrato = ExtraerYDeserializarPEB(rawJson, _logger);
                if (contrato is null)
                {
                    var preview = rawJson.Length > 400 ? rawJson[..400] + "..." : rawJson;
                    await WriteSseEvent(Response, "error",
                        $"JSON invalido o no parseable del modelo. Vista previa: {preview}", cancellationToken);
                    return;
                }

                // Validate that the model actually filled the PEB (not an empty/error response).
                // Check many fields so a valid PEB is not rejected because one root field is missing.
                bool tieneContenido =
                    !string.IsNullOrWhiteSpace(contrato.InfoProyecto?.NombreProyecto) ||
                    !string.IsNullOrWhiteSpace(contrato.InfoProyecto?.Cliente) ||
                    !string.IsNullOrWhiteSpace(contrato.InfoProyecto?.CodigoCui) ||
                    !string.IsNullOrWhiteSpace(contrato.InfoProyecto?.Ubicacion) ||
                    !string.IsNullOrWhiteSpace(contrato.Proyecto) ||
                    !string.IsNullOrWhiteSpace(contrato.Fase) ||
                    !string.IsNullOrWhiteSpace(contrato.GestionInfo?.PlataformaCDE) ||
                    !string.IsNullOrWhiteSpace(contrato.Normas?.PatronNomenclatura) ||
                    contrato.EquipoEjecucion?.Count > 0 ||
                    contrato.ObjetivosBim?.Count > 0 ||
                    contrato.HitosEntrega?.Count > 0 ||
                    contrato.MatrizResponsabilidades?.Count > 0 ||
                    contrato.ReglasAuditoria?.Count > 0;

                if (!tieneContenido)
                {
                    var preview = rawJson.Length > 400 ? rawJson[..400] + "..." : rawJson;
                    await WriteSseEvent(Response, "error",
                        $"El modelo devolvio un PEB vacio (sin proyecto ni equipo). Respuesta del modelo: {preview}", cancellationToken);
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

        // Robust JSON extractor: handles markdown fences, leading text, trailing commas
        private static readonly JsonSerializerOptions _tolerantOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        private static PEBContrato? ExtraerYDeserializarPEB(string raw, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var json = LimpiarJson(raw);

            if (string.IsNullOrWhiteSpace(json) || json == "{}")
            {
                logger.LogWarning("ExtraerYDeserializarPEB: JSON vacio despues de limpieza. Raw (200c): {Raw}",
                    raw.Length > 200 ? raw[..200] : raw);
                return null;
            }

            try
            {
                var contrato = JsonSerializer.Deserialize<PEBContrato>(json, _tolerantOpts);
                if (contrato is null)
                    logger.LogWarning("ExtraerYDeserializarPEB: Deserializo como null. JSON (300c): {Json}",
                        json.Length > 300 ? json[..300] : json);
                return contrato;
            }
            catch (JsonException ex)
            {
                // Sanitize the preview: replace any non-ASCII character with '?' to prevent
                // Cyrillic or other multi-byte sequences from crashing the Windows console logger.
                var rawPreview = json.Length > 500 ? json[..500] : json;
                var safePreview = new string(rawPreview.Select(c => c < 128 ? c : '?').ToArray());
                logger.LogError(ex, "ExtraerYDeserializarPEB: JsonException. JSON intentado (500c): {Json}",
                    safePreview);
                return null;
            }
        }

        // Robust JSON cleanup: strips markdown fences, extracts { ... }, patches truncated JSON
        private static string LimpiarJson(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;

            // Remove markdown code fences
            raw = Regex.Replace(raw, @"```(?:json)?\s*", string.Empty, RegexOptions.IgnoreCase).Trim();

            // Collapse multiple leading braces (e.g. "{{" produced by phi3.5 assistant pre-fill echo)
            raw = Regex.Replace(raw, @"^\{2,}", "{");

            var inicio = raw.IndexOf('{');
            if (inicio < 0) return string.Empty;

            var fin = raw.LastIndexOf('}');

            // If properly closed, extract and return
            if (fin > inicio)
                return raw[inicio..(fin + 1)].Trim();

            // JSON was truncated: attempt to patch it by closing open brackets/braces
            var truncated = raw[inicio..].Trim();
            var patched = PatchTruncatedJson(truncated);
            return patched;
        }

        // Counts unclosed { and [ in a truncated JSON string and appends the missing closers.
        private static string PatchTruncatedJson(string json)
        {
            var stack = new Stack<char>();
            bool inString = false;
            bool escape = false;

            foreach (var ch in json)
            {
                if (escape) { escape = false; continue; }
                if (ch == '\\' && inString) { escape = true; continue; }

                if (ch == '"')
                {
                    inString = !inString;
                    continue;
                }
                if (inString) continue;

                if (ch == '{' || ch == '[') stack.Push(ch);
                else if (ch == '}' || ch == ']')
                {
                    if (stack.Count > 0) stack.Pop();
                }
            }

            // Trim trailing comma or colon before closing (common truncation artifacts)
            var sb = new StringBuilder(json.TrimEnd().TrimEnd(',', ':'));

            // If we ended mid-string, close it
            if (inString) sb.Append('"');

            // Close all unclosed brackets in LIFO order
            while (stack.Count > 0)
            {
                var opener = stack.Pop();
                sb.Append(opener == '{' ? '}' : ']');
            }

            return sb.ToString();
        }
    }

    public class ValidarEIRRequest
    {
        public string TextoEIR { get; set; } = string.Empty;
        public PEBContrato? Peb { get; set; }
    }

    // DTOs for Ollama API requests (avoids anonymous types that don't serialize well with options)
    internal sealed class OllamaRequest
    {
        public string model { get; set; } = string.Empty;
        public OllamaMessage[] messages { get; set; } = [];
        /// <summary>
        /// Ollama native JSON mode. Use "json" to enforce strict JSON output.
        /// This maps to the root-level "format" field in Ollama's API (not OpenAI's response_format).
        /// </summary>
        public string? format { get; set; }
        public double temperature { get; set; } = 0.0;
        public bool stream { get; set; } = false;
        public OllamaOptions? options { get; set; }
    }

    internal sealed class OllamaMessage
    {
        public string role { get; set; } = string.Empty;
        public string content { get; set; } = string.Empty;
    }

    internal sealed class OllamaOptions
    {
        public int num_gpu { get; set; } = 20;
        public int num_thread { get; set; } = 8;
        public int num_ctx { get; set; } = 8192;
    }
}
