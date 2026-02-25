
using Autodesk.Revit.DB;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using PEB_Automatico.RevitAddin.Models;
using PEB_Automatico.Shared.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace PEB_Automatico.RevitAddin.ViewModels
{
    public sealed partial class PEB_AutomaticoRevitAddinViewModel : ObservableObject
    {
        private Document? _documento;

        // ── Estado general ────────────────────────────────────────────────
        [ObservableProperty] private string _rutaArchivo = string.Empty;
        [ObservableProperty] private string _estado = "Sin PEB cargado.";
        [ObservableProperty] private bool _pebCargado;
        [ObservableProperty] private bool _auditando;

        // ── Resumen del PEB ───────────────────────────────────────────────
        [ObservableProperty] private string _nombreProyecto = string.Empty;
        [ObservableProperty] private string _codigoCui = string.Empty;
        [ObservableProperty] private string _cliente = string.Empty;
        [ObservableProperty] private string _faseIso = string.Empty;
        [ObservableProperty] private int _totalReglas;

        // ── Resultados ────────────────────────────────────────────────────
        [ObservableProperty] private int _totalElementos;
        [ObservableProperty] private int _elementosConformes;
        [ObservableProperty] private int _elementosNoConformes;

        public ObservableCollection<ResultadoAuditoria> Resultados { get; } = new();

        private PEBContrato? _peb;

        // ── Inicializar con el documento Revit activo ─────────────────────
        public void SetDocumento(Document doc) => _documento = doc;

        // ── Comando: Cargar PEB ───────────────────────────────────────────
        [RelayCommand]
        private void CargarPeb()
        {
            var dlg = new OpenFileDialog
            {
                Title = "Seleccionar archivo PEB (.json)",
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                DefaultExt = ".json"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                RutaArchivo = dlg.FileName;
                var json = File.ReadAllText(RutaArchivo);
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _peb = JsonSerializer.Deserialize<PEBContrato>(json, opciones);

                if (_peb is null)
                {
                    Estado = "Error: archivo JSON no válido.";
                    return;
                }

                NombreProyecto = _peb.InfoProyecto.NombreProyecto;
                CodigoCui = _peb.InfoProyecto.CodigoCui;
                Cliente = _peb.InfoProyecto.Cliente;
                FaseIso = _peb.InfoProyecto.FaseIso19650;
                TotalReglas = _peb.ReglasAuditoria.Count;
                PebCargado = true;
                Estado = $"PEB cargado: {TotalReglas} reglas de auditoría. Listo para auditar.";

                Resultados.Clear();
                TotalElementos = 0;
                ElementosConformes = 0;
                ElementosNoConformes = 0;
            }
            catch (Exception ex)
            {
                Estado = $"Error al cargar el PEB: {ex.Message}";
                PebCargado = false;
            }
        }

        // ── Comando: Auditar Modelo ───────────────────────────────────────
        [RelayCommand]
        private void AuditarModelo()
        {
            if (_peb is null || _documento is null)
            {
                MessageBox.Show("Carga primero un archivo PEB y asegúrate de tener un documento Revit activo.",
                    "Auditoría", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Auditando = true;
            Estado = "Auditando modelo…";
            Resultados.Clear();

            try
            {
                var resultados = new List<ResultadoAuditoria>();

                foreach (var regla in _peb.ReglasAuditoria)
                {
                    if (string.IsNullOrWhiteSpace(regla.CategoriaRevit)) continue;

                    // Buscar elementos por categoría BuiltInCategory
                    var elementos = ObtenerElementosPorCategoria(_documento, regla.CategoriaRevit);

                    foreach (var elem in elementos)
                    {
                        var valorActual = ObtenerValorParametro(elem, regla.ParametroRequerido);
                        var conforme = EvaluarCondicion(valorActual, regla.Condicion, regla.ValorEsperado, regla.TipoDato);

                        resultados.Add(new ResultadoAuditoria
                        {
                            ElementoId = elem.Id.IntegerValue,
                            Categoria = regla.CategoriaRevit,
                            Parametro = regla.ParametroRequerido,
                            Condicion = regla.Condicion,
                            ValorEsperado = regla.ValorEsperado,
                            ValorActual = valorActual,
                            Conforme = conforme,
                            Mensaje = conforme
                                ? "OK"
                                : $"Parámetro '{regla.ParametroRequerido}' no cumple condición '{regla.Condicion}'"
                        });
                    }
                }

                foreach (var r in resultados)
                    Resultados.Add(r);

                TotalElementos = resultados.Count;
                ElementosConformes = resultados.Count(r => r.Conforme);
                ElementosNoConformes = resultados.Count(r => !r.Conforme);

                var porcentaje = TotalElementos > 0
                    ? (ElementosConformes * 100 / TotalElementos)
                    : 0;

                Estado = $"Auditoría completada: {ElementosConformes}/{TotalElementos} elementos conformes ({porcentaje}%).";
            }
            catch (Exception ex)
            {
                Estado = $"Error durante la auditoría: {ex.Message}";
            }
            finally
            {
                Auditando = false;
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private static IList<Element> ObtenerElementosPorCategoria(Document doc, string categoriaOst)
        {
            if (!Enum.TryParse<BuiltInCategory>(categoriaOst, out var bic))
                return Array.Empty<Element>();

            return new FilteredElementCollector(doc)
                .OfCategory(bic)
                .WhereElementIsNotElementType()
                .ToElements();
        }

        private static string ObtenerValorParametro(Element elem, string nombreParametro)
        {
            var param = elem.LookupParameter(nombreParametro);
            if (param is null) return string.Empty;

            return param.StorageType switch
            {
                StorageType.String => param.AsString() ?? string.Empty,
                StorageType.Integer => param.AsInteger().ToString(),
                StorageType.Double => param.AsDouble().ToString("F4"),
                StorageType.ElementId => param.AsElementId().IntegerValue.ToString(),
                _ => string.Empty
            };
        }

        private static bool EvaluarCondicion(string valorActual, string condicion, string valorEsperado, string tipoDato)
        {
            return condicion switch
            {
                "No_Vacio" => !string.IsNullOrWhiteSpace(valorActual),
                "Igual_a" => string.Equals(valorActual, valorEsperado, StringComparison.OrdinalIgnoreCase),
                "Contiene" => valorActual.Contains(valorEsperado, StringComparison.OrdinalIgnoreCase),
                "Es_Verdadero" => valorActual == "1" || valorActual.Equals("true", StringComparison.OrdinalIgnoreCase),
                "Mayor_Que" => double.TryParse(valorActual, out var va) && double.TryParse(valorEsperado, out var ve) && va > ve,
                "Menor_Que" => double.TryParse(valorActual, out var va2) && double.TryParse(valorEsperado, out var ve2) && va2 < ve2,
                _ => false
            };
        }
    }
}

