using Microsoft.AspNetCore.SignalR;
using PEB_Automatico.Api.Hubs;
using PEB_Automatico.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace PEB_Automatico.Api.Services
{
    public sealed class ColaPEBService : BackgroundService
    {
        private readonly Channel<(string JobId, PEBRequest Request)> _canal;
        private readonly IHubContext<PEBHub> _hub;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly string _promptsDir;

        public ColaPEBService(
            IHubContext<PEBHub> hub,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _hub              = hub;
            _httpClientFactory = httpClientFactory;
            _configuration    = configuration;
            _promptsDir       = System.IO.Path.Combine(AppContext.BaseDirectory, "Prompts");
            _canal            = Channel.CreateBounded<(string, PEBRequest)>(
                new BoundedChannelOptions(50) { FullMode = BoundedChannelFullMode.Wait });
        }

        public async Task<string> EnviarAsync(PEBRequest request)
        {
            var jobId = Guid.NewGuid().ToString();
            await _canal.Writer.WriteAsync((jobId, request));
            return jobId;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var (jobId, request) in _canal.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await _hub.Clients.Group(jobId).SendAsync("progreso",
                        JsonSerializer.Serialize(new { mensaje = "Procesando EIR con IA...", porcentaje = 10 }),
                        stoppingToken);

                    var client       = _httpClientFactory.CreateClient("ollama");
                    var ollamaUrl    = _configuration["Ollama:Url"] ?? "http://localhost:11434/v1/chat/completions";
                    var systemPrompt = await BuildSystemPromptAsync(request.TipoProyecto);

                    var userContent =
                        "INSTRUCCION CRITICA: Analiza el EIR dentro de <eir_document> y genera un PEB en espanol.\n"
                        + "Tu respuesta DEBE seguir EXACTAMENTE el esquema del system prompt.\n"
                        + "PROHIBIDO copiar la estructura del EIR. El JSON DEBE comenzar con: {\"proyecto\": ...\n\n"
                        + "<eir_document>\n" + request.TextoEIR + "\n</eir_document>\n\n"
                        + "Genera ahora el PEB completo. Primera clave obligatoria: \"proyecto\". Empieza con {\"proyecto\":";

                    var requestBody = new
                    {
                        model    = request.ModeloIA,
                        messages = new[]
                        {
                            new { role = "system", content = systemPrompt },
                            new { role = "user",   content = userContent }
                        },
                        format      = "json",
                        temperature = 0.0
                    };

                    await _hub.Clients.Group(jobId).SendAsync("progreso",
                        JsonSerializer.Serialize(new { mensaje = "Generando PEB...", porcentaje = 40 }),
                        stoppingToken);

                    var content  = new System.Net.Http.StringContent(
                        JsonSerializer.Serialize(requestBody),
                        System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(ollamaUrl, content, stoppingToken);

                    if (!response.IsSuccessStatusCode)
                    {
                        var err = await response.Content.ReadAsStringAsync(stoppingToken);
                        await _hub.Clients.Group(jobId).SendAsync("error", err, stoppingToken);
                        continue;
                    }

                    await _hub.Clients.Group(jobId).SendAsync("progreso",
                        JsonSerializer.Serialize(new { mensaje = "Parseando respuesta...", porcentaje = 85 }),
                        stoppingToken);

                    var jsonResponse = await response.Content.ReadAsStringAsync(stoppingToken);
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
                    catch { contentString = jsonResponse; }

                    contentString = LimpiarJson(contentString ?? string.Empty);
                    var opts      = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var contrato  = JsonSerializer.Deserialize<PEBContrato>(contentString, opts);

                    await _hub.Clients.Group(jobId).SendAsync("completado",
                        JsonSerializer.Serialize(contrato), stoppingToken);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    await _hub.Clients.Group(jobId).SendAsync("error", ex.Message, stoppingToken);
                }
            }
        }

        private async Task<string> BuildSystemPromptAsync(TipoProyecto tipo)
        {
            var baseFile = System.IO.Path.Combine(_promptsDir, "base_iso19650.txt");
            var basePrompt = System.IO.File.Exists(baseFile)
                ? await System.IO.File.ReadAllTextAsync(baseFile)
                : "Eres un BIM Manager Senior. Genera un PEB JSON valido.";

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
                var tipoPath = System.IO.Path.Combine(_promptsDir, tipoFile);
                if (System.IO.File.Exists(tipoPath))
                {
                    var tipoPrompt = await System.IO.File.ReadAllTextAsync(tipoPath);
                    return $"{basePrompt}\n\n{tipoPrompt}";
                }
            }
            return basePrompt;
        }

        private static string LimpiarJson(string raw)
        {
            raw = System.Text.RegularExpressions.Regex
                .Replace(raw, @"```(?:json)?", string.Empty,
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();
            var inicio = raw.IndexOf('{');
            var fin    = raw.LastIndexOf('}');
            if (inicio >= 0 && fin > inicio) raw = raw[inicio..(fin + 1)];
            return raw.Trim();
        }
    }
}
