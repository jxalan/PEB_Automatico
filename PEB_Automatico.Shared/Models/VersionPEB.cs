using System;

namespace PEB_Automatico.Shared.Models
{
    public class VersionPEB
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;
        public string CodigoRevision { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Autor { get; set; } = "";
        public string ModeloUsado { get; set; } = "";
        public PEBContrato Contenido { get; set; }
        public string HashEIR { get; set; } = "";
    }
}
