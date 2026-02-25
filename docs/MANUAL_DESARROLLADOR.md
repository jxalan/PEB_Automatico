# Manual del Desarrollador
## Sistema PEB_Automatico — Guía Técnica

---

## 1. Arquitectura del sistema

```
PEB_Automatico.sln
??? PEB_Automatico.Shared    (.NET Standard 2.0) — Modelos compartidos
??? PEB_Automatico.Api       (.NET 8)            — API REST + SignalR
??? PEB_Automatico.Web       (.NET 8 Blazor WASM)— Interfaz de usuario
??? PEB_Automatico.RevitAddin(.NET 4.8)          — Plugin Revit
```

Ver `docs/ARQUITECTURA.md` para el diagrama completo.

---

## 2. Añadir un nuevo tipo de proyecto

1. En `PEB_Automatico.Shared/Models/PEBRequest.cs`, añade el nuevo valor al enum `TipoProyecto`:
   ```csharp
   public enum TipoProyecto { General, EdificacionResidencial, Infraestructura, Hospital, DataCenter, NuevoTipo }
   ```

2. Crea el archivo de prompt en `PEB_Automatico.Api/Prompts/nuevo_tipo.txt` con las instrucciones específicas.

3. En `PEB_Automatico.Api/Controllers/PEBController.cs`, añade el caso en el switch de `BuildSystemPromptAsync`:
   ```csharp
   TipoProyecto.NuevoTipo => "nuevo_tipo.txt",
   ```

4. En `PEB_Automatico.Web/Pages/Home.razor`, añade la opción al `<select>` de tipo de proyecto:
   ```html
   <option value="NuevoTipo">?? Nuevo Tipo</option>
   ```

---

## 3. Editar los prompts de IA

Los prompts están en `PEB_Automatico.Api/Prompts/`:

| Archivo | Descripción |
|---------|-------------|
| `base_iso19650.txt` | System prompt base con reglas y few-shot examples |
| `edificacion_residencial.txt` | Contexto adicional para residencial |
| `infraestructura.txt` | Contexto adicional para vial/civil |
| `hospital.txt` | Contexto adicional para sanitario |
| `data_center.txt` | Contexto adicional para data center |

**Importante:** Los archivos `.txt` se marcan como `Content` con `CopyToOutputDirectory=Always` en el `.csproj`. No olvides hacer esto si añades nuevos archivos.

---

## 4. Cambiar el modelo IA

En `PEB_Automatico.Api/appsettings.json`:
```json
{
  "Ollama": {
    "Url": "http://localhost:11434/v1/chat/completions",
    "ModeloPrimario": "phi3.5",
    "ModeloSecundario": "mistral",
    "NumGPU": 20,
    "NumThread": 8,
    "ContextoMaxTokens": 4096
  }
}
```

Para añadir un nuevo modelo en la UI, edita el `<select>` de modelo en `Home.razor`.

---

## 5. Configurar Docker Compose

```bash
# Arrancar todos los servicios (Ollama + API)
docker compose up -d

# Ver logs de la API
docker compose logs -f api

# Parar todo
docker compose down
```

El archivo `docker-compose.yml` en la raíz configura:
- **ollama**: Servidor Ollama con soporte GPU
- **api**: API .NET 8 compilada desde el `Dockerfile`

---

## 6. SignalR — Cola de trabajos

Para EIRs largos, el endpoint `/api/peb/encolar` encola el trabajo y retorna un `jobId`. El cliente Blazor se conecta al hub `/hubs/peb` y recibe eventos:
- `progreso` — Actualización de porcentaje
- `completado` — PEB generado (payload JSON)
- `error` — Error durante la generación

Ver `PEB_Automatico.Api/Services/ColaPEBService.cs` y `PEB_Automatico.Api/Hubs/PEBHub.cs`.

---

## 7. Extender el plugin de Revit

El plugin Revit (`.NET 4.8`) carga el JSON del PEB y valida los elementos del modelo contra las reglas QA/QC de la sección `ReglasAuditoria`.

- Vista principal: `PEB_Automatico.RevitAddin/Views/PEB_AutomaticoRevitAddinView.xaml`
- Para añadir una nueva regla, añade un elemento a `ReglasAuditoria` en el PEB JSON.

---

## 8. Tests

Para añadir tests de los servicios nuevos:
```bash
dotnet test
```

Los tests de `ValidadorEIRService` y `HistorialPEBService` se encuentran en el proyecto de tests (si existe). Al añadir nuevos servicios, crea tests unitarios para `ValidarCobertura` y `ObtenerTodos`.
