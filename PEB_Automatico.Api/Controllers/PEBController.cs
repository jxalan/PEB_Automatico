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
                        new OllamaMessage { role = "user",   content =
                            "INSTRUCCION CRITICA: Analiza el EIR dentro de <eir_document> y genera un PEB en espanol.\n"
                            + "Tu respuesta DEBE seguir EXACTAMENTE el esquema del system prompt.\n"
                            + "PROHIBIDO copiar la estructura del EIR. El JSON DEBE comenzar con: {\"proyecto\": ...\n\n"
                            + "<eir_document>\n" + request.TextoEIR + "\n</eir_document>\n\n"
                            + "Genera ahora el PEB completo. Primera clave obligatoria: \"proyecto\". Empieza con {\"proyecto\":" }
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
                "INSTRUCCION CRITICA: Analiza el EIR dentro de <eir_document> y genera un PEB en espanol.\n"
                + "Tu respuesta DEBE seguir EXACTAMENTE el esquema del system prompt.\n"
                + "PROHIBIDO copiar la estructura del EIR. PROHIBIDO usar campos como 'EIR', 'BIMRequirements', 'ProjectClient'.\n"
                + "El JSON de salida DEBE comenzar con: {\"proyecto\": ...\n\n"
                + "<eir_document>\n"
                + eirText
                + "\n</eir_document>\n\n"
                + "Genera ahora el PEB completo. Primera clave obligatoria: \"proyecto\". Empieza con {\"proyecto\":";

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

            _logger.LogInformation("Stream userContent (primeros 200c): {Msg}",
                userContent.Length > 200 ? userContent[..200] : userContent);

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

        // Endpoint: generar Word .docx desde PEBContrato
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

        // Endpoint: validacion EIR -> PEB (Mejora 1)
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
            // ============================================================
            // ROL Y ENFOQUE: TRANSCRIPTOR EXPERTO (no generador)
            // ============================================================
            "Eres un BIM Manager Senior certificado ISO 19650-2 y experto en Plan BIM Peru (MEF D.S. 329-2020-EF).\n"
          + "Tu tarea NO es generar datos inventados. Tu tarea es actuar como un TRANSCRIPTOR EXPERTO:\n"
          + "1. Leer el texto de entrada (puede ser un EIR formal, una redaccion informal, notas de WhatsApp, un parrafo desordenado, o cualquier descripcion de proyecto).\n"
          + "2. IDENTIFICAR, EXTRAER y CLASIFICAR cada dato mencionado dentro de la estructura JSON del PEB.\n"
          + "3. Si el usuario menciona algo de forma vaga (ej: 'una torre en Lima'), interpretarlo segun ISO 19650-2 y Plan BIM Peru.\n"
          + "4. Si un dato NO existe en el texto de entrada, usar exactamente: \"No especificado en EIR\". NUNCA inventar datos.\n"
          + "5. El campo 'confianza' indica la certeza de cada dato: Alta=dato literal en el texto | Media=inferido del contexto | Baja=valor por defecto ISO 19650.\n\n"
          // ============================================================
          // REGLAS DE ORO PARA JSON VALIDO
          // ============================================================
          + "REGLAS DE ORO (incumplirlas causa error critico):\n"
          + "R1: Responde EXCLUSIVAMENTE con JSON valido RFC 8259. Cero texto fuera del JSON. Cero markdown. Cero bloques ```.\n"
          + "R2: Empieza con { y termina con }. Primera clave obligatoria: \"proyecto\".\n"
          + "R3: TODOS los nombres de propiedad entre comillas dobles. PROHIBIDO: .LOD200, .nombre, cualquier punto antes de una clave.\n"
          + "R4: Nunca uses null. Nunca uses undefined. Solo strings, numbers, arrays u objects.\n"
          + "R5: \"proyecto\" y \"fase\" son SIEMPRE strings simples, nunca objetos.\n"
          + "   CORRECTO:  \"proyecto\": \"Edificio Las Colinas\"\n"
          + "   INCORRECTO: \"proyecto\": { \"nombre\": \"Edificio Las Colinas\" }\n"
          + "R6: Todos los arrays deben cerrarse con ]. Todos los objetos con }. No dejes JSON truncado.\n\n"
          // ============================================================
          // SINONIMOS ACEPTADOS (deteccion automatica de campos)
          // ============================================================
          + "DETECCION AUTOMATICA DE CAMPOS - si el texto usa estos terminos, mapealos al campo correcto:\n"
          + "  'nombre del proyecto' | 'edificio' | 'obra' | 'titulo'  ->  infoProyecto.nombreProyecto\n"
          + "  'cliente' | 'promotor' | 'comitente' | 'propietario' | 'dueno'  ->  infoProyecto.cliente\n"
          + "  'ubicacion' | 'direccion' | 'lugar' | 'ciudad' | 'donde'  ->  infoProyecto.ubicacion\n"
          + "  'presupuesto' | 'costo' | 'monto' | 'inversion'  ->  infoProyecto.presupuestoReferencial\n"
          + "  'software' | 'programa' | 'herramienta'  ->  estandares.softwareModelado\n"
          + "  'plazo' | 'duracion' | 'entrega' | 'cuando termina'  ->  infoProyecto.fechaFin\n"
          + "  'responsable BIM' | 'coordinador' | 'gestor BIM' | 'lider'  ->  equipoEjecucion[].rolOficial\n"
          + "  'plataforma' | 'nube' | 'CDE' | 'repositorio' | 'BIM 360' | 'ACC'  ->  configCDE.plataforma\n\n"
          // ============================================================
          // ESTRUCTURA JSON REQUERIDA
          // ============================================================
          + "ESTRUCTURA JSON REQUERIDA (todos los campos obligatorios, extraer del texto o usar 'No especificado en EIR'):\n"
          + "{\n"
          + "  \"proyecto\": \"<string: nombre del proyecto extraido del texto>\",\n"
          + "  \"fase\": \"<string: fase del proyecto, ej: Expediente Tecnico, Construccion>\",\n"
          + "  \"infoProyecto\": {\n"
          + "    \"confianza\": \"Alta|Media|Baja\", \"motivoConfianza\": \"<razon>\",\n"
          + "    \"codigoCui\": \"<string>\", \"idProyecto\": \"<string>\", \"nombreProyecto\": \"<string>\",\n"
          + "    \"descripcion\": \"<string>\", \"cliente\": \"<string>\", \"entidadEjecutora\": \"<string>\",\n"
          + "    \"contactoCliente\": \"<string>\", \"faseIso19650\": \"<string>\",\n"
          + "    \"ubicacion\": \"<string>\", \"departamento\": \"<string>\", \"provincia\": \"<string>\",\n"
          + "    \"distrito\": \"<string>\", \"direccionObra\": \"<string>\", \"sistemaCoordenadas\": \"<string>\",\n"
          + "    \"numeroContrato\": \"<string>\", \"fechaInicio\": \"<string>\", \"fechaFin\": \"<string>\",\n"
          + "    \"presupuestoReferencial\": \"<string>\", \"disciplinas\": \"<string>\", \"nivelGobierno\": \"<string>\"\n"
          + "  },\n"
          + "  \"equipoEjecucion\": [{\"rolOficial\":\"<string>\",\"nombre\":\"<string>\",\"empresa\":\"<string>\",\"correo\":\"<string>\",\"telefono\":\"<string>\",\"certificacion\":\"<string>\",\"disciplina\":\"<string>\",\"nivelAccesoCDE\":\"<string>\"}],\n"
          + "  \"matrizRaci\": [{\"hito\":\"<string>\",\"liderBim\":\"<string>\",\"gestorBim\":\"<string>\",\"coordinadorBim\":\"<string>\",\"modeladorBim\":\"<string>\",\"supervisorBim\":\"<string>\",\"cliente\":\"<string>\"}],\n"
          + "  \"objetivosBim\": [{\"confianza\":\"<string>\",\"motivoConfianza\":\"<string>\",\"prioridad\":\"<string>\",\"usoBim\":\"<string>\",\"descripcion\":\"<string>\",\"usosBim\":\"<string>\",\"fase\":\"<string>\",\"responsable\":\"<string>\",\"software\":\"<string>\"}],\n"
          + "  \"hitosEntrega\": [{\"confianza\":\"<string>\",\"motivoConfianza\":\"<string>\",\"nombre\":\"<string>\",\"fecha\":\"<string>\",\"fase\":\"<string>\",\"entregable\":\"<string>\",\"formato\":\"<string>\",\"loinAlfanumerico\":\"<string>\",\"loinGeometrico\":\"<string>\",\"disciplinas\":\"<string>\",\"responsable\":\"<string>\",\"criteriosAceptacion\":\"<string>\",\"estadoCDE\":\"<string>\"}],\n"
          + "  \"configCDE\": {\"plataforma\":\"<string>\",\"urlCDE\":\"<string>\",\"administrador\":\"<string>\",\"descripcionWIP\":\"<string>\",\"descripcionSHA\":\"<string>\",\"descripcionPUB\":\"<string>\",\"descripcionARCH\":\"<string>\",\"contenedoresWIP\":\"<string>\",\"contenedoresSHA\":\"<string>\",\"contenedoresPUB\":\"<string>\",\"contenedoresARCH\":\"<string>\",\"politicaVersionado\":\"<string>\",\"politicaBackup\":\"<string>\"},\n"
          + "  \"normas\": {\"confianza\":\"<string>\",\"motivoConfianza\":\"<string>\",\"patronNomenclatura\":\"<string>\",\"ejemploNomenclatura\":\"<string>\",\"codigoProyecto\":\"<string>\",\"codigosDisciplina\":\"<string>\",\"codigosTipoDocumento\":\"<string>\",\"codigosZona\":\"<string>\",\"codigosNivel\":\"<string>\",\"sistemaClasificacion\":\"<string>\",\"tablaOmniClass21\":\"<string>\",\"tablaOmniClass23\":\"<string>\",\"versionUniclass\":\"<string>\",\"metodosValidacion\":\"<string>\",\"frecuenciaRevision\":\"<string>\",\"herramientaClash\":\"<string>\",\"herramientaValidacion\":\"<string>\",\"responsableQC\":\"<string>\"},\n"
          + "  \"reglasAuditoria\": [{\"categoriaRevit\":\"<string>\",\"parametroRequerido\":\"<string>\",\"tipoDato\":\"<string>\",\"condicion\":\"<string>\",\"valorEsperado\":\"<string>\",\"codigoOmniClass\":\"<string>\"}],\n"
          + "  \"gestionInfo\": {\"plataformaCDE\":\"<string>\",\"urlCDE\":\"<string>\",\"administradorCDE\":\"<string>\",\"estadoWIP\":\"<string>\",\"estadoShared\":\"<string>\",\"estadoPublished\":\"<string>\",\"estadoArchived\":\"<string>\",\"patronNombramiento\":\"<string>\",\"ejemploNombramiento\":\"<string>\",\"codigosDisciplina\":\"<string>\",\"codigosTipoDocumento\":\"<string>\",\"codigosEstado\":\"<string>\",\"politicaVersionado\":\"<string>\",\"politicaBackup\":\"<string>\"},\n"
          + "  \"matrizResponsabilidades\": [{\"rol\":\"<string>\",\"nombre\":\"<string>\",\"empresa\":\"<string>\",\"correo\":\"<string>\",\"funciones\":\"<string>\",\"nivelAccesoCDE\":\"<string>\",\"raci\":\"<string>\"}],\n"
          + "  \"estandares\": {\"versionRevit\":\"<string>\",\"softwareModelado\":\"<string>\",\"softwareCoordinacion\":\"<string>\",\"sistemaClasificacion\":\"<string>\",\"unidadesMedida\":\"<string>\",\"formatoIntercambio\":\"<string>\",\"esquemaIfc\":\"<string>\",\"nivelInformacion\":\"<string>\",\"nomenclaturaArchivos\":\"<string>\",\"esquemaNomenclatura\":\"<string>\",\"pluginsRequeridos\":\"<string>\",\"plantillasRevit\":\"<string>\",\"bibliotecaFamilias\":\"<string>\"},\n"
          + "  \"colaboracion\": {\"plataformaCDE\":\"<string>\",\"urlCDE\":\"<string>\",\"flujoAprobacion\":\"<string>\",\"frecuenciaCoordinacion\":\"<string>\",\"herramientaClash\":\"<string>\",\"frecuenciaClash\":\"<string>\",\"protocoloComunicacion\":\"<string>\",\"herramientaRFI\":\"<string>\",\"procesoRFI\":\"<string>\"},\n"
          + "  \"infraestructura\": {\"hardwareMinimo\":\"<string>\",\"sistemaOperativo\":\"<string>\",\"almacenamientoLocal\":\"<string>\",\"conexionRed\":\"<string>\",\"pluginsRevit\":\"<string>\",\"softwareAdicional\":\"<string>\",\"seguridad\":\"<string>\",\"capacitacion\":\"<string>\"}\n"
          + "}\n\n"
          + "Categorias Revit validas: OST_Walls,OST_Doors,OST_Windows,OST_Floors,OST_Roofs,OST_StructuralColumns,OST_StructuralFraming,OST_PipeCurves,OST_DuctCurves,OST_LightingFixtures\n"
          + "Condiciones auditoria: No_Vacio,Mayor_Que,Menor_Que,Igual_a,Contiene,Es_Verdadero";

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

            // PIPELINE DE LIMPIEZA Y NORMALIZACION (orden importante)

            // Paso 1: corregir nombres de propiedad invalidos (.LOD200: -> "LOD200":)
            json = SanitizarJsonDelModelo(json);

            // Paso 2: remapear sinonimos/aliases al nombre canonico de PEBContrato
            // (ej: "nombre_del_proyecto" -> "proyecto", "etapa" -> "fase")
            json = MapeoInteligente(json, logger);

            // Paso 3: aplanar campos escalares que el modelo devuelve como objetos anidados
            // (ej: "proyecto": { "nombre": "X" } -> "proyecto": "X")
            json = NormalizarCamposEscalares(json, logger);

            // Paso 4 (red de seguridad): mismo aplanado via Regex puro,
            // por si NormalizarCamposEscalares no pudo parsear el JSON
            json = AplanarCamposEscalaresConRegex(json);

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

        /// <summary>
        /// Detects root-level fields that PEBContrato expects as plain strings but the model
        /// returns as JSON objects or arrays. Flattens them to a representative string value
        /// so deserialization never fails with "Cannot get value of StartObject as string".
        /// </summary>
        private static string NormalizarCamposEscalares(string json, ILogger logger)
        {
            // Root-level string fields that the model sometimes returns as objects or arrays.
            var camposEsperadosComoString = new[] { "proyecto", "fase" };

            try
            {
                using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });

                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object)
                    return json;

                bool needsFix = false;
                foreach (var campo in camposEsperadosComoString)
                {
                    if (root.TryGetProperty(campo, out var el) &&
                        (el.ValueKind == JsonValueKind.Object || el.ValueKind == JsonValueKind.Array))
                    {
                        needsFix = true;
                        break;
                    }
                }

                if (!needsFix) return json;

                // Rebuild the root object replacing offending fields with flattened strings
                using var ms = new System.IO.MemoryStream();
                using var writer = new Utf8JsonWriter(ms, new JsonWriterOptions { SkipValidation = true });

                writer.WriteStartObject();
                foreach (var prop in root.EnumerateObject())
                {
                    bool isCampoEscalar = Array.Exists(camposEsperadosComoString,
                        c => string.Equals(c, prop.Name, StringComparison.OrdinalIgnoreCase));

                    if (isCampoEscalar &&
                        (prop.Value.ValueKind == JsonValueKind.Object ||
                         prop.Value.ValueKind == JsonValueKind.Array))
                    {
                        // Extract the best representative string from the object
                        var valor = ExtraerStringRepresentativo(prop.Value, prop.Name);
                        logger.LogWarning(
                            "NormalizarCamposEscalares: campo '{Campo}' era {Tipo}, aplanado a: \"{Valor}\"",
                            prop.Name, prop.Value.ValueKind, valor);
                        writer.WriteString(prop.Name, valor);
                    }
                    else
                    {
                        prop.WriteTo(writer);
                    }
                }
                writer.WriteEndObject();
                writer.Flush();

                return Encoding.UTF8.GetString(ms.ToArray());
            }
            catch (JsonException)
            {
                // If the JSON is too malformed even for JsonDocument, return as-is
                // and let the main deserializer produce the proper error.
                return json;
            }
        }

        /// <summary>
        /// Given a JsonElement that is an object (or array), extracts the most meaningful
        /// string representation. For objects, looks for common name-like keys first.
        /// </summary>
        private static string ExtraerStringRepresentativo(JsonElement el, string fieldName)
        {
            if (el.ValueKind == JsonValueKind.Object)
            {
                // Priority: keys that are likely to carry a project/phase name
                var prioridad = new[]
                {
                    "nombre del proyecto", "nombre_proyecto", "nombreProyecto",
                    "nombre", "name", "titulo", "title",
                    "fase", "phase", "descripcion", "description",
                    "organismo promotor", "cliente"
                };

                foreach (var key in prioridad)
                {
                    if (el.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.String)
                    {
                        var s = v.GetString();
                        if (!string.IsNullOrWhiteSpace(s)) return s;
                    }
                }

                // Fallback: concatenate all string values in the object
                var parts = new List<string>();
                foreach (var p in el.EnumerateObject())
                {
                    if (p.Value.ValueKind == JsonValueKind.String)
                    {
                        var s = p.Value.GetString();
                        if (!string.IsNullOrWhiteSpace(s))
                            parts.Add(s);
                    }
                }
                if (parts.Count > 0)
                    return string.Join(" - ", parts);
            }
            else if (el.ValueKind == JsonValueKind.Array)
            {
                var parts = new List<string>();
                foreach (var item in el.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String)
                    {
                        var s = item.GetString();
                        if (!string.IsNullOrWhiteSpace(s))
                            parts.Add(s);
                    }
                }
                if (parts.Count > 0)
                    return string.Join(", ", parts);
            }

            return "No especificado en EIR";
        }

        // Fixes invalid property names emitted by the model, e.g.:
        //   .LOD200: "value"  ->  "LOD200": "value"
        private static string SanitizarJsonDelModelo(string json) =>
            Regex.Replace(json, @"\.\s*([A-Za-z_][A-Za-z0-9_]*)\s*:", "\"$1\":");

        /// <summary>
        /// Last-resort Regex fallback: when NormalizarCamposEscalares cannot parse the JSON
        /// (e.g. due to special/non-ASCII characters), this replaces known scalar fields that
        /// contain nested objects with a flat string extracted from the first string value inside.
        /// Example:  "proyecto": { "nombre del proyecto": "Edificio X" }
        ///        ->  "proyecto": "Edificio X"
        /// </summary>
        private static string AplanarCamposEscalaresConRegex(string json)
        {
            var campos = new[] { "proyecto", "fase" };
            foreach (var campo in campos)
            {
                // Match "campo": { ... } where the value is an object (non-nested only)
                var pattern = $@"""({campo})""\s*:\s*\{{([^{{}}]*)\}}";
                json = Regex.Replace(json, pattern, m =>
                {
                    var inner = m.Groups[2].Value;
                    // Extract the first string value inside the object
                    var firstVal = Regex.Match(inner, @"""[^""]+?""\s*:\s*""([^""]+?)""");
                    var valor = firstVal.Success ? firstVal.Groups[1].Value : "No especificado en EIR";
                    return $@"""{m.Groups[1].Value}"": ""{EscapeJsonString(valor)}""";
                }, RegexOptions.IgnoreCase);
            }
            return json;
        }

        /// <summary>
        /// Intelligent field remapper: after deserializing into a JsonNode (flexible),
        /// searches for common synonyms/aliases the model might have used and maps them
        /// to the canonical PEBContrato field names before final deserialization.
        /// This allows free-text inputs where the AI names fields differently.
        /// </summary>
        private static string MapeoInteligente(string json, ILogger logger)
        {
            // Synonym dictionary: alias -> canonical field name (all lowercase for matching)
            var sinonimos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "nombre_del_proyecto",  "proyecto" },
                { "nombre del proyecto",  "proyecto" },
                { "nombre_proyecto",      "proyecto" },
                { "nombreproyecto",       "proyecto" },
                { "edificio",             "proyecto" },
                { "obra",                 "proyecto" },
                { "titulo",               "proyecto" },
                { "etapa",                "fase" },
                { "stage",                "fase" },
            };

            try
            {
                using var doc = JsonDocument.Parse(json, new JsonDocumentOptions
                {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip
                });

                var root = doc.RootElement;
                if (root.ValueKind != JsonValueKind.Object) return json;

                // Check if any synonym key exists at root
                bool needsRemap = false;
                foreach (var prop in root.EnumerateObject())
                {
                    if (sinonimos.ContainsKey(prop.Name)) { needsRemap = true; break; }
                }
                if (!needsRemap) return json;

                // Rebuild JSON replacing synonym keys with canonical names
                using var ms = new System.IO.MemoryStream();
                using var writer = new Utf8JsonWriter(ms, new JsonWriterOptions { SkipValidation = true });
                writer.WriteStartObject();

                var escritos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var prop in root.EnumerateObject())
                {
                    var canonicalName = sinonimos.TryGetValue(prop.Name, out var mapped) ? mapped : prop.Name;

                    // Avoid duplicate keys after remapping
                    if (!escritos.Add(canonicalName))
                    {
                        logger.LogWarning("MapeoInteligente: campo duplicado omitido '{Original}' -> '{Canonical}'",
                            prop.Name, canonicalName);
                        continue;
                    }

                    if (canonicalName != prop.Name)
                        logger.LogInformation("MapeoInteligente: '{Original}' -> '{Canonical}'", prop.Name, canonicalName);

                    writer.WritePropertyName(canonicalName);
                    prop.Value.WriteTo(writer);
                }

                writer.WriteEndObject();
                writer.Flush();
                return Encoding.UTF8.GetString(ms.ToArray());
            }
            catch (JsonException)
            {
                // If parse fails, return as-is; other sanitizers will handle it
                return json;
            }
        }

        private static string EscapeJsonString(string s) =>
            s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");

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
