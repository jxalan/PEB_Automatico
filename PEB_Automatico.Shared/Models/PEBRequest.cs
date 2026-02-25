namespace PEB_Automatico.Shared.Models
{
    public enum TipoProyecto
    {
        General,
        EdificacionResidencial,
        Infraestructura,
        Hospital,
        DataCenter
    }

    public class PEBRequest
    {
        public string TextoEIR { get; set; } = string.Empty;
        public TipoProyecto TipoProyecto { get; set; } = TipoProyecto.General;
        public string ModeloIA { get; set; } = "phi3.5";
    }
}
