# Changelog — PEB_Automatico

Todos los cambios notables de este proyecto se documentan en este archivo.
Formato basado en [Keep a Changelog](https://keepachangelog.com/es/1.0.0/).
Versionado siguiendo [Semantic Versioning](https://semver.org/lang/es/).

---

## [2.1.0] — 2025-07

### Added
- `COPILOT_DIRECTIVAS.md` — directiva persistente para GitHub Copilot con reglas de encoding, comandos prohibidos, checklist de PR y referencias de arquitectura.
- Tabla de comandos prohibidos ampliada: `$path = ...`, `$Content = ...`, `[System.IO.File]::WriteAllText`, `[System.IO.File]::WriteAllLines`, `[System.IO.File]::ReadAllText` en terminal.
- Nota explícita sobre fallo CRLF en `replace_string_in_file` ? usar `remove_file` + `create_file`.

### Fixed
- **Fix 1 — `num_ctx`**: `ContextoMaxTokens` subido de 8192 a **32768** en `appsettings.json` — crítico para que el modelo tenga ventana suficiente para generar el PEB completo.
- **Fix 2 — validación `tieneContenido`**: condición ampliada con `CodigoCui`, `Ubicacion`, `Fase`, `GestionInfo.PlataformaCDE`, `Normas.PatronNomenclatura`, `ObjetivosBim`, `MatrizResponsabilidades` y `ReglasAuditoria` — evita rechazar PEBs válidos que el modelo genera sin campo raíz `proyecto`.
- **Fix 3 — log diagnóstico RAW**: añadido `_logger.LogInformation("Stream RAW (primeros 1000c): {Raw}", ...)` con sanitización ASCII antes del parseo, para diagnosticar respuestas del modelo en logs del servidor.

### Changed
- `COPILOT_DIRECTIVAS.md`: año actualizado a 2025.
- `README.md`: eliminado título duplicado con caracteres corruptos `# ???` en línea 1; copyright actualizado a 2025; añadido badge `CHANGELOG` al índice de navegación y sección `#sec-changelog`.

---

## [2.0.0] — 2025-06

### Added
- **Wizard PEB en 5 pasos** en `Home.razor`: Proyecto ? Equipo BIM ? Hitos LOIN ? CDE/Nomenclatura ? Exportar.
- **Badges de confianza** por sección: ?? Alta (dato literal del EIR) · ?? Media (inferido) · ?? Baja (por defecto ISO 19650).
- **Historial de versiones** (`Historial.razor`): revisiones P01/C01/A01 con estados Preliminar / Coordinación / Aprobado — persistido en `historial/*.json`.
- **Exportación DOCX** (`/api/peb/generar-word`): Formato N°05 MEF con portada institucional, RACI, hitos LOIN, OmniClass y pie ISO 19650-2 usando `DocumentFormat.OpenXml`.
- **Validación EIR ? PEB** (`/api/peb/validar`): cobertura de 10 secciones ISO 19650 con porcentaje global y lista de requisitos faltantes.
- Página `Instrucciones.razor` — manual de uso embebido en la UI.
- Prompts especializados por tipo de proyecto: `edificacion_residencial.txt`, `infraestructura.txt`, `hospital.txt`, `data_center.txt`.
- Tres EIRs de ejemplo en `ejemplos/`: vivienda residencial, infraestructura vial, hospital comarcal.
- `docs/MANUAL_COORDINADOR_BIM.md`, `docs/MANUAL_DESARROLLADOR.md`, `docs/ARQUITECTURA.md`.

### Changed
- `PEBContrato.cs` ampliado con `GestionInfo`, `Estandares`, `Colaboracion`, `Infraestructura`, `ConfigCDE`, `MatrizRaci`, `ObjetivosBim`, `MatrizResponsabilidades`, `ReglasAuditoria`.
- System prompt `base_iso19650.txt` actualizado con estructura JSON completa del nuevo `PEBContrato`.

---

## [1.1.0] — 2025-05

### Added
- **Streaming SSE** (`/api/peb/stream`): barra de progreso en tiempo real, etapas visibles Analizando EIR ? Generando ? Finalizando.
- **Cola SignalR** (`ColaPEBService`): `BackgroundService` + `Channel<T>` + `IHubContext` — encola EIRs complejos y notifica al completar vía `PEBHub`.
- **Caché SHA256** (`IMemoryCache`): hash `EIR + modelo` ? respuesta instantánea en repeticiones, TTL 24 horas.
- **Plugin RevitAddin** (`.NET Framework 4.8`): carga PEB JSON, valida elementos Revit vs `ReglasAuditoria`, reporta incumplimientos en panel WPF.
- `SignalR Hub` en `/hubs/peb` con eventos `progreso`, `completado` y `error`.
- `docker-compose.yml`: servicios `ollama` (con soporte GPU) + `api` + volumen persistente `peb_historial`.
- `Dockerfile` multi-stage `.NET 8` para `PEB_Automatico.Api`.

### Changed
- `appsettings.json`: añadidos `NumGPU`, `NumThread`, `TimeoutMinutes`, `ModeloPrimario`, `ModeloSecundario`.
- `PEBController`: truncado automático de EIR a 25 000 chars si supera el `num_ctx`; wrapping en `<eir_document>` para forzar output JSON en modo stream.

---

## [1.0.0] — 2025-04

### Added
- Generación de PEB completo desde texto EIR libre usando Ollama local.
- Soporte para modelos `phi3.5` (GPU parcial, ~1 min) y `mistral` (CPU, ~4 min).
- Endpoint `/api/peb/generar` con verificación de caché antes de llamar a Ollama.
- `PEBContrato.cs` en `PEB_Automatico.Shared` (`.NET Standard 2.0`) con campos ISO 19650-2 / MEF Formato N°05.
- `BuildSystemPromptAsync` con carga desde archivo + fallback hardcoded.
- `LimpiarJson` + `PatchTruncatedJson` para robustez ante JSON truncado o con markdown fences.
- `ExtraerYDeserializarPEB` con opciones tolerantes: `AllowTrailingCommas`, `NumberHandling`, `PropertyNameCaseInsensitive`.
- UI Blazor WASM (`PEB_Automatico.Web`) con selector de tipo de proyecto y modelo IA.
- Validación básica de EIR vacío y respuesta vacía del modelo.
- `README.md` inicial con badges, arquitectura ASCII, guía de inicio rápido y troubleshooting.
