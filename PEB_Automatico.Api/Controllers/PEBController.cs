using Microsoft.AspNetCore.Mvc;
using PEB_Automatico.Shared.Models;
using System.Text.Json;
using System.Text;
using System.Text.RegularExpressions;

namespace PEB_Automatico.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PEBController : ControllerBase
    {
        private const string OllamaUrl = "http://localhost:11434/v1/chat/completions";
        private readonly IHttpClientFactory _httpClientFactory;

        public PEBController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("generar")]
        public async Task<ActionResult<PEBContrato>> GenerarPeb([FromBody] string requerimientosEir)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient("ollama");

                var systemPrompt = @"Eres un BIM Manager Senior certificado ISO 19650-2 con 15 años de experiencia en proyectos internacionales.
Tu única tarea es analizar el documento EIR (Exchange Information Requirements) provisto por el usuario y generar un Plan de Ejecución BIM (PEB/BEP) completo según el Anexo A de la ISO 19650-2.

REGLA ABSOLUTA: Responde EXCLUSIVAMENTE con el objeto JSON. CERO texto adicional. CERO markdown. El JSON inicia con { y termina con }.

Si el EIR no menciona algún dato (hardware, CDE, plugins, etc.), propón estándares profesionales basados en Best Practices ISO 19650 adecuados al tipo de proyecto.

Genera el siguiente JSON con TODOS los campos rellenos, nunca uses null ni omitas propiedades:

{
  ""proyecto"": ""<nombre del proyecto>"",
  ""fase"": ""<fase ISO 19650, ej: Fase 2 - Diseño Ejecutivo>"",
  ""infoProyecto"": {
    ""idProyecto"": ""<codigo unico, ej: PRY-2025-001>"",
    ""nombreProyecto"": ""<nombre completo>"",
    ""descripcion"": ""<descripcion del alcance>"",
    ""cliente"": ""<nombre del cliente>"",
    ""faseIso19650"": ""<fase, ej: Fase 2 - Diseno>"",
    ""ubicacion"": ""<ciudad, pais>"",
    ""sistemaCoordenadas"": ""<ej: WGS84>"",
    ""numeroContrato"": ""<numero>"",
    ""fechaInicio"": ""<YYYY-MM-DD>"",
    ""fechaFin"": ""<YYYY-MM-DD>""
  },
  ""objetivosBim"": [
    {
      ""prioridad"": ""Alta"",
      ""descripcion"": ""<objetivo BIM>"",
      ""usosBim"": ""<usos BIM asociados>""
    }
  ],
  ""matrizResponsabilidades"": [
    {
      ""rol"": ""BIM Manager"",
      ""nombre"": ""Por asignar"",
      ""empresa"": ""Empresa Lider"",
      ""funciones"": ""Liderar estrategia BIM y supervisar el CDE"",
      ""nivelAccesoCDE"": ""Administrador"",
      ""raci"": ""A""
    },
    {
      ""rol"": ""Coordinador BIM"",
      ""nombre"": ""Por asignar"",
      ""empresa"": ""Empresa Lider"",
      ""funciones"": ""Coordinar disciplinas y clash detection"",
      ""nivelAccesoCDE"": ""Editor"",
      ""raci"": ""R""
    },
    {
      ""rol"": ""Modelador BIM"",
      ""nombre"": ""Por asignar"",
      ""empresa"": ""Empresa Lider"",
      ""funciones"": ""Modelar segun LOD/LOI definidos en el PEB"",
      ""nivelAccesoCDE"": ""Contribuidor"",
      ""raci"": ""R""
    }
  ],
  ""hitosEntrega"": [
    {
      ""nombre"": ""Modelo de Diseno Conceptual"",
      ""fecha"": ""<YYYY-MM-DD>"",
      ""entregable"": ""Modelo BIM Arquitectonico"",
      ""formato"": "".rvt, .ifc, .pdf"",
      ""loinAlfanumerico"": ""LOI 2 - Datos basicos de identificacion"",
      ""loinGeometrico"": ""LOD 200 - Geometria aproximada"",
      ""responsable"": ""Coordinador BIM""
    }
  ],
  ""estandares"": {
    ""versionRevit"": ""Revit 2024"",
    ""sistemaClasificacion"": ""Uniclass 2015"",
    ""unidadesMedida"": ""SI - metros y kilogramos"",
    ""formatoIntercambio"": ""IFC 4.0 (schema IFC4)"",
    ""nivelInformacion"": ""LOD 300 / LOI 3"",
    ""nomenclaturaArchivos"": ""[Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Nivel]"",
    ""esquemaNomenclatura"": ""Ej: HOSP-ARQ-MOD-Z01-N03.rvt"",
    ""pluginsRequeridos"": ""Dynamo 2.x, BIMcollab Zoom, Enscape""
  },
  ""colaboracion"": {
    ""plataformaCDE"": ""Autodesk Construction Cloud (ACC)"",
    ""urlCDE"": ""https://acc.autodesk.com/proyecto"",
    ""flujoAprobacion"": ""WIP (trabajo) - Shared (revision coordinador) - Published (aprobado cliente)"",
    ""frecuenciaCoordinacion"": ""Reunion BIM semanal - martes 9:00 AM"",
    ""herramientaClash"": ""Navisworks Manage 2024"",
    ""frecuenciaClash"": ""Deteccion quincenal con reporte en Navisworks"",
    ""protocoloComunicacion"": ""Microsoft Teams para coordinacion diaria + correo oficial para aprobaciones""
  },
  ""reglasAuditoria"": [
    {
      ""categoriaRevit"": ""OST_Walls"",
      ""parametroRequerido"": ""Uniclass_Code"",
      ""tipoDato"": ""String"",
      ""condicion"": ""No_Vacio"",
      ""valorEsperado"": ""N/A""
    }
  ],
  ""infraestructura"": {
    ""hardwareMinimo"": ""Intel Core i7 12a gen / AMD Ryzen 7, RAM 32 GB, GPU 8 GB VRAM"",
    ""sistemaOperativo"": ""Windows 10/11 64-bit"",
    ""almacenamientoLocal"": ""SSD NVMe 500 GB minimo"",
    ""conexionRed"": ""100 Mbps simetrico"",
    ""pluginsRevit"": ""Dynamo 2.x, BIMcollab Zoom 6.x, Enscape 3.x"",
    ""softwareAdicional"": ""Navisworks Manage 2024, Solibri Office""
  }
}

Mapeo de categorias Revit: muros=OST_Walls, puertas=OST_Doors, ventanas=OST_Windows, columnas=OST_Columns, columnas estructurales=OST_StructuralColumns, vigas=OST_StructuralFraming, losas=OST_Floors, techos=OST_Roofs, escaleras=OST_Stairs, tuberias=OST_PipeCurves, ductos=OST_DuctCurves, luminarias=OST_LightingFixtures, mobiliario=OST_Furniture.
Condiciones validas: No_Vacio, Mayor_Que, Menor_Que, Igual_a, Contiene, Es_Verdadero.";

                var requestBody = new
                {
                    model = "llama3.1",
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = requerimientosEir }
                    },
                    response_format = new { type = "json_object" },
                    temperature = 0.0
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(OllamaUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return BadRequest($"Error de Ollama: {error}");
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();

                using var jsonDoc = JsonDocument.Parse(jsonResponse);
                var contentString = jsonDoc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrWhiteSpace(contentString))
                    return StatusCode(500, "El modelo devolvio una respuesta vacia.");

                contentString = LimpiarJson(contentString);

                var opcionesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var contratoGenerado = JsonSerializer.Deserialize<PEBContrato>(contentString, opcionesJson);

                return Ok(contratoGenerado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        private static string LimpiarJson(string raw)
        {
            raw = Regex.Replace(raw, @"```(?:json)?", string.Empty, RegexOptions.IgnoreCase).Trim();

            var inicio = raw.IndexOf('{');
            var fin = raw.LastIndexOf('}');

            if (inicio >= 0 && fin > inicio)
                raw = raw[inicio..(fin + 1)];

            return raw.Trim();
        }
    }
}
