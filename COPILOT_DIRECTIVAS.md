# ?? COPILOT_DIRECTIVAS — Reglas de Trabajo para GitHub Copilot

> **Este archivo es una directiva persistente para GitHub Copilot en este workspace.**
> Debe leerse y aplicarse en **todas** las sesiones de trabajo sobre este proyecto.
> Referencia: `PEB_Automatico` — ISO 19650-2 / MEF Formato N°05 / Ollama IA Local.

---

## ?? COMANDOS PROHIBIDOS

Las siguientes instrucciones **nunca deben usarse** en respuestas de Copilot para este proyecto:

| Comando prohibido | Motivo | Alternativa |
|---|---|---|
| `Get-ChildItem -Path` | Genera salida de consola no manejable en el contexto de edición | Usar `file_search` o `get_files_in_project` |
| `Set-Content -Path` | Puede sobreescribir archivos sin control de encoding | Usar `replace_string_in_file` o `create_file` |
| `$path = ...` (variable PowerShell para rutas de archivo) | Antecede comandos de edición de archivos prohibidos | No usar variables de ruta en terminal — usar rutas directas solo en comandos permitidos |
| `$Content = ...` (variable PowerShell con contenido de archivo) | Se usa para sobreescribir archivos via `Set-Content`, con riesgo de pérdida de encoding | Usar `replace_string_in_file` o `create_file` — nunca capturar contenido en variable para reescribir |
| `[System.IO.File]::WriteAllText(...)` / `[System.IO.File]::WriteAllLines(...)` | Llamadas .NET directas desde PowerShell que sobreescriben archivos sin garantía de encoding UTF-8 BOM | Usar `replace_string_in_file` o `create_file` |
| `[System.IO.File]::ReadAllText(...)` en terminal para edición | Lectura de archivo en terminal seguida de modificación y reescritura — patrón de edición prohibido | Usar `get_file` para leer y `replace_string_in_file` para editar |
| Cualquier comando PowerShell para **editar** archivos | Riesgo de pérdida de encoding UTF-8 BOM | Usar siempre las herramientas de edición del IDE |

> ?? El uso de la terminal (`run_command_in_terminal`) está **permitido solo** para:
> - `dotnet build` / `dotnet run`
> - `ollama pull`, `ollama list`, `ollama serve`
> - `docker compose` (subir/bajar servicios)
> - `git` (consultas de estado, no edición de archivos)

---

## ? FLUJO DE VERIFICACIÓN OBLIGATORIO

Antes de dar por finalizada cualquier tarea, Copilot debe ejecutar este checklist:

### 1. Verificar compilación
```
? Usar run_build() para verificar que el build es exitoso
? Si hay errores: corregir y volver a ejecutar run_build()
? No dar la tarea por terminada si el build falla
```

### 2. Verificar errores de archivo
```
? Usar get_errors() sobre los archivos modificados
? Cero errores de compilación antes de reportar éxito
```

### 3. Revisar caracteres especiales
```
? Buscar cadenas "??", "???", "?" en archivos .razor y .cs
? Cualquier ? sustituyendo emojis o caracteres especiales indica
  problema de encoding — corregir con replace_string_in_file
? Los archivos .cs y .razor deben guardarse con UTF-8 BOM
```

---

## ?? ENCODING — REGLA CRÍTICA

Todos los archivos del proyecto deben usar **UTF-8 con firma (BOM)**:

| Tipo de archivo | Encoding requerido | Síntoma de error |
|---|---|---|
| `.cs` | UTF-8 BOM | Caracteres `?` en lugar de `ó`, `á`, `ú`, `°`, `—` |
| `.razor` | UTF-8 BOM | Emojis corruptos `??` o `???` |
| `.txt` (Prompts) | UTF-8 BOM | Guiones `—` o `°` aparecen como `?` |
| `.json` | UTF-8 sin BOM | — (JSON no usa BOM por estándar) |
| `.md` | UTF-8 sin BOM | — |

**Cómo corregir en Visual Studio:**
> Archivo ? Guardar [nombre] como ? botón desplegable "Guardar" ? "Guardar con codificación" ? **Unicode (UTF-8 con firma) - Página de código 65001**

---

## ?? REGLAS DE EDICIÓN DE CÓDIGO

### Herramientas preferidas (en orden de prioridad)

1. **`multi_replace_string_in_file`** — para múltiples cambios en uno o varios archivos
2. **`replace_string_in_file`** — para un único cambio puntual
3. **`create_file`** — solo para archivos nuevos que no existen
4. **`remove_file`** — para eliminar archivos obsoletos

### Reglas de contexto en replace_string_in_file

- Incluir siempre **mínimo 3-5 líneas de contexto** antes y después del cambio
- El `oldString` debe ser **único** en el archivo — verificar antes de editar
- Si hay múltiples instancias similares: usar `get_file` con `includeLineNumbers: true` para identificar la correcta
- **Si `replace_string_in_file` falla en archivos `.txt` con CRLF** (`\r\n`): usar `remove_file` + `create_file` para reescribir el archivo completo — **nunca** usar PowerShell para editar

### Reglas de estilo de código

- No añadir comentarios innecesarios — respetar el estilo existente del archivo
- Usar las **mismas convenciones de nomenclatura** que el código existente (camelCase, PascalCase según corresponda)
- No actualizar versiones de paquetes NuGet salvo que sea estrictamente necesario para la tarea
- Mantener compatibilidad con .NET Standard 2.0 en el proyecto `PEB_Automatico.Shared`

---

## ??? ARQUITECTURA — REGLAS DE PROYECTO

### Estructura de proyectos

| Proyecto | Framework | Restricción |
|---|---|---|
| `PEB_Automatico.Shared` | .NET Standard 2.0 | Solo modelos POCO — sin dependencias de ASP.NET o Blazor |
| `PEB_Automatico.Api` | .NET 8 | API REST + SignalR. No agregar UI aquí. |
| `PEB_Automatico.Web` | .NET 8 Blazor WASM | Solo UI. No lógica de negocio. Llama siempre a la API. |
| `PEB_Automatico.RevitAddin` | .NET Framework 4.8 | Solo referencias compatibles con .NET 4.8 y Revit API |

### Carpetas importantes

| Carpeta | Contenido | Regla |
|---|---|---|
| `PEB_Automatico.Api/Prompts/` | Archivos `.txt` de system prompts | Siempre marcados como `Content` + `CopyToOutputDirectory=Always` en `.csproj` |
| `PEB_Automatico.Api/historial/` | JSONs de versiones PEB (en runtime) | No versionar en git — ya en `.gitignore` |
| `docs/` | Documentación por audiencia | No compilar — archivos Markdown puros |
| `ejemplos/` | EIRs de prueba | Archivos `.txt` — no modificar sin revisar el contenido BIM |

### Reglas de la API

- El endpoint `/api/peb/generar` **siempre** verifica caché antes de llamar a Ollama
- Los prompts se cargan desde `Prompts/base_iso19650.txt` + prompt específico del tipo de proyecto
- El fallback de `BuildSystemPromptFallback()` solo se activa si el archivo `.txt` no existe
- La URL de Ollama se lee siempre de `configuration["Ollama:Url"]`

---

## ?? REGLAS DE IA / PROMPTS

### Parámetros de Ollama (no cambiar sin justificación)

```json
{
  "temperature": 0.0,
  "num_gpu": 20,
  "num_thread": 8,
  "num_ctx": 4096
}
```

- `temperature = 0.0` — crítico para JSON consistente y determinista
- No subir `temperature` por encima de 0.2 en ningún caso
- `num_gpu = 20` — optimizado para GTX 1050 4GB con phi3.5

### Modelos soportados

| Modelo | Alias en código | Uso |
|---|---|---|
| `phi3.5` | modelo primario | Uso diario, demos, generación rápida |
| `mistral` | modelo secundario | Entrega final, EIR complejos |

---

## ?? CHECKLIST DE PR / ENTREGA

Antes de reportar cualquier tarea como completa:

- [ ] `run_build()` retorna éxito (cero errores)
- [ ] No hay caracteres `?` ni `??` en archivos modificados
- [ ] Los archivos `.txt` de `Prompts/` están marcados como `CopyToOutputDirectory=Always`
- [ ] No se usaron `Get-ChildItem -Path`, `Set-Content -Path`, `$path = ...`, `$Content = ...`, `[System.IO.File]::WriteAllText` ni `[System.IO.File]::WriteAllLines`
- [ ] Los nuevos servicios están registrados en `Program.cs`
- [ ] Si se añadió una nueva página Blazor: hay entrada en `NavMenu.razor`
- [ ] Si se modificó `PEBContrato.cs`: el system prompt refleja los nuevos campos
- [ ] `README.md` no contiene `???` ni emojis corruptos

---

## ?? ARCHIVOS DE REFERENCIA

| Archivo | Propósito |
|---|---|
| `PEB_Automatico.Api/Ref/SUPERPROMPT.md` | Especificación completa de todas las mejoras (Mejoras 1-12) |
| `PEB_Automatico.Api/Ref/README_guia.md` | Guía de estilo para el README (botoneras, secciones, formato) |
| `docs/MANUAL_COORDINADOR_BIM.md` | Manual de usuario para Coordinadores BIM |
| `docs/MANUAL_DESARROLLADOR.md` | Manual técnico para desarrolladores |
| `docs/ARQUITECTURA.md` | Diagrama y decisiones de arquitectura |
| `COPILOT_DIRECTIVAS.md` | **Este archivo** — leer en cada sesión |

---

*Última actualización: 2025 — PEB_Automatico v2*
