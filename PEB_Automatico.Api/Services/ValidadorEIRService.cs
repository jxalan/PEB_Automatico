using PEB_Automatico.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace PEB_Automatico.Api.Services
{
    public static class ValidadorEIRService
    {
        // Palabras clave ISO 19650 por sección
        private static readonly Dictionary<string, string[]> _palabrasClave = new()
        {
            ["Información del Proyecto"] = new[] { "proyecto", "cliente", "contrato", "presupuesto", "plazo", "ubicacion", "fecha", "cui", "obra", "promotor" },
            ["Usos BIM"] = new[] { "uso bim", "coordinacion", "clash detection", "interferencias", "quantity takeoff", "mediciones", "4d", "5d", "as-built", "planificacion" },
            ["Software y Formatos"] = new[] { "revit", "navisworks", "ifc", "cobie", "civil 3d", "bentley", "bim 360", "acc", "solibri", "landxml" },
            ["Niveles de Información (LOD/LOI)"] = new[] { "lod", "loi", "loin", "200", "300", "350", "400", "500", "nivel de informacion", "geometria" },
            ["CDE (Common Data Environment)"] = new[] { "cde", "wip", "shared", "published", "archived", "bim 360", "acc", "publicacion", "estado", "contenedor" },
            ["Matriz de Responsabilidades"] = new[] { "bim manager", "coordinador bim", "modelador bim", "supervisor bim", "lider bim", "raci", "responsable", "roles" },
            ["Hitos de Entrega"] = new[] { "hito", "entregable", "fecha", "plazo", "milestone", "entrega", "revision", "aprobacion" },
            ["Estándares y Clasificación"] = new[] { "iso 19650", "uniclass", "omniclass", "ifc", "cobie", "nomenclatura", "clasificacion", "estandar" },
            ["Criterios de Aceptación"] = new[] { "criterio", "aceptacion", "rechazo", "validacion", "clash", "tolerancia", "penalizacion", "calidad" },
            ["Seguridad de la Información"] = new[] { "confidencial", "seguridad", "acceso", "vpn", "retencion", "privacidad", "proteccion", "datos" },
        };

        public static ValidacionEIR ValidarCobertura(string textoEIR, PEBContrato peb)
        {
            if (string.IsNullOrWhiteSpace(textoEIR) || peb is null)
                return new ValidacionEIR { PorcentajeCumplimiento = 0 };

            var eirNorm = textoEIR.ToLowerInvariant();
            var pebJson = JsonSerializer.Serialize(peb).ToLowerInvariant();

            var secciones = new List<SeccionValidada>();
            var faltantes = new List<string>();

            foreach (var (seccion, palabras) in _palabrasClave)
            {
                var hitosEIR  = palabras.Count(p => eirNorm.Contains(p));
                var hitosPEB  = palabras.Count(p => pebJson.Contains(p));
                var cubierta  = hitosEIR >= 2 && hitosPEB >= 2;
                var evidencia = cubierta
                    ? $"Palabras clave encontradas: {string.Join(", ", palabras.Where(p => eirNorm.Contains(p)).Take(3))}"
                    : $"Cobertura parcial — palabras en EIR: {hitosEIR}, en PEB: {hitosPEB}";

                NivelConfianza confianza;
                if (hitosEIR >= 3 && hitosPEB >= 3)      confianza = NivelConfianza.Alta;
                else if (hitosEIR >= 1 && hitosPEB >= 1) confianza = NivelConfianza.Media;
                else                                      confianza = NivelConfianza.Baja;

                secciones.Add(new SeccionValidada
                {
                    Nombre    = seccion,
                    Cubierta  = cubierta,
                    Evidencia = evidencia,
                    Confianza = confianza
                });

                if (!cubierta)
                    faltantes.Add(seccion);
            }

            int pct = secciones.Count > 0
                ? (int)Math.Round(100.0 * secciones.Count(s => s.Cubierta) / secciones.Count)
                : 0;

            return new ValidacionEIR
            {
                Secciones              = secciones,
                PorcentajeCumplimiento = pct,
                RequisitosFaltantes    = faltantes
            };
        }
    }
}
