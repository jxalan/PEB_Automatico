using System.Collections.Generic;

namespace PEB_Automatico.Shared.Models
{
    public class ValidacionEIR
    {
        public List<SeccionValidada> Secciones { get; set; } = new List<SeccionValidada>();
        public int PorcentajeCumplimiento { get; set; }
        public List<string> RequisitosFaltantes { get; set; } = new List<string>();
    }

    public class SeccionValidada
    {
        public string Nombre { get; set; } = string.Empty;
        public bool Cubierta { get; set; }
        public string Evidencia { get; set; } = string.Empty;
        public NivelConfianza Confianza { get; set; }
    }

    public enum NivelConfianza
    {
        Alta,
        Media,
        Baja
    }
}
