using CommunityToolkit.Mvvm.ComponentModel;

namespace PEB_Automatico.RevitAddin.Models
{
    public partial class ResultadoAuditoria : ObservableObject
    {
        [ObservableProperty] private int _elementoId;
        [ObservableProperty] private string _categoria = string.Empty;
        [ObservableProperty] private string _parametro = string.Empty;
        [ObservableProperty] private string _condicion = string.Empty;
        [ObservableProperty] private string _valorEsperado = string.Empty;
        [ObservableProperty] private string _valorActual = string.Empty;
        [ObservableProperty] private bool _conforme;
        [ObservableProperty] private string _mensaje = string.Empty;
    }
}
