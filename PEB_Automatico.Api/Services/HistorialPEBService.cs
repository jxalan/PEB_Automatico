using PEB_Automatico.Shared.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PEB_Automatico.Api.Services
{
    public class HistorialPEBService
    {
        private readonly string _historialDir;
        private readonly JsonSerializerOptions _jsonOpts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

        public HistorialPEBService(IConfiguration configuration)
        {
            _historialDir = Path.Combine(
                configuration["Historial:Directorio"] ?? AppContext.BaseDirectory,
                "historial");
            Directory.CreateDirectory(_historialDir);
        }

        public async Task<List<VersionPEB>> ObtenerTodos()
        {
            var resultado = new List<VersionPEB>();
            foreach (var archivo in Directory.EnumerateFiles(_historialDir, "PEB_*.json").OrderByDescending(f => f))
            {
                try
                {
                    var json    = await File.ReadAllTextAsync(archivo);
                    var version = JsonSerializer.Deserialize<VersionPEB>(json, _jsonOpts);
                    if (version is not null)
                        resultado.Add(version);
                }
                catch { /* skip malformed files */ }
            }
            return resultado;
        }

        public async Task Guardar(VersionPEB version)
        {
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var revision  = string.IsNullOrWhiteSpace(version.CodigoRevision) ? "P01" : version.CodigoRevision;
            var nombreArchivo = $"PEB_{timestamp}_{revision}.json";
            var ruta = Path.Combine(_historialDir, nombreArchivo);
            var json = JsonSerializer.Serialize(version, _jsonOpts);
            await File.WriteAllTextAsync(ruta, json);
        }

        public Task<bool> EliminarPorId(string id)
        {
            var archivo = Directory
                .EnumerateFiles(_historialDir, "PEB_*.json")
                .FirstOrDefault(f =>
                {
                    try
                    {
                        var json    = File.ReadAllText(f);
                        var version = JsonSerializer.Deserialize<VersionPEB>(json, _jsonOpts);
                        return version?.Id == id;
                    }
                    catch { return false; }
                });

            if (archivo is null) return Task.FromResult(false);
            File.Delete(archivo);
            return Task.FromResult(true);
        }
    }
}
