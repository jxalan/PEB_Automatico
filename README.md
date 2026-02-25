# ??? PEB_Automatico
# PEB_Automatico
### Generador Automatico de Plan de Ejecucion BIM — ISO 19650-2 / MEF Formato N05

Convierte un EIR (Exchange Information Requirements) en un PEB/BEP completo, estructurado y listo para auditoria, usando IA local con Ollama. Sin envio de datos a la nube.

---

## Caracteristicas principales

- Generacion IA con `phi3.5` (~1 min) o `mistral` (~4 min) — 100% local
- Plantillas por tipo de proyecto: Residencial, Infraestructura, Hospital, Data Center
- Validacion EIR <-> PEB: cobertura automatica por secciones ISO 19650
- Indicadores de confianza por seccion (Alta / Media / Baja)
- Exportacion DOCX: Formato N05 MEF con portada, RACI, hitos, OmniClass
- Historial de versiones: P01, C01, A01 con estados Preliminar/Coordinacion/Aprobado
- Streaming SSE con barra de progreso en tiempo real
- Cola SignalR para EIRs complejos
- Cache inteligente por hash SHA256 del EIR (TTL 24h)
- Docker Compose con Ollama + API
- Plugin Revit (.NET 4.8) con auditoria QA/QC automatica

---

## Arquitectura del sistema

```
+--------------------------------------------------+
|  Blazor WebAssembly — PEB_Automatico.Web         |
|  Wizard PEB · Validacion EIR · Historial         |
|  Badges confianza · Export DOCX/JSON             |
+--------------------------------------------------+
        | HTTP REST + SSE + SignalR WebSocket
        v
+--------------------------------------------------+
|  ASP.NET Core 8 — PEB_Automatico.Api             |
|  PEBController · ValidadorEIR · HistorialPEB     |
|  ColaPEBService · PEBHub · IMemoryCache          |
|  WordDocumentService · Prompts/*.txt             |
+--------------------------------------------------+
        | HTTP localhost:11434
        v
+--------------------------------------------------+
|  Ollama — phi3.5 (GPU) / mistral (CPU)           |
|  IA local — ISO 19650 / Plan BIM Peru            |
+--------------------------------------------------+
        | Exporta PEB.json
        v
+--------------------------------------------------+
|  Plugin Revit — PEB_Automatico.RevitAddin        |
|  Lee reglasAuditoria y valida el modelo BIM      |
+--------------------------------------------------+
```

Ver [docs/ARQUITECTURA.md](docs/ARQUITECTURA.md) para el diagrama completo con flujos de datos.

---

## Proyectos de la solucion

| Proyecto | Framework | Descripcion |
|---|---|---|
| `PEB_Automatico.Shared` | .NET Standard 2.0 | Modelos compartidos: PEBContrato, ValidacionEIR, VersionPEB |
| `PEB_Automatico.Api` | .NET 8 | API REST + SignalR + exportacion DOCX + historial |
| `PEB_Automatico.Web` | .NET 8 Blazor WASM | Interfaz web — wizard, validacion, historial |
| `PEB_Automatico.RevitAddin` | .NET Framework 4.8 | Plugin Revit — auditoria QA/QC desde PEB JSON |

---

## Requisitos

| Herramienta | Version minima |
|---|---|
| .NET SDK | 8.0 |
| Visual Studio | 2022 v17.8+ |
| Ollama | Ultima disponible |
| Autodesk Revit | 2022 o superior (solo para plugin) |

### Hardware recomendado (Dell Inspiron i5577)
| Recurso | Valor |
|---|---|
| CPU | i7-7700HQ (8 hilos, `num_thread=8`) |
| RAM | 16 GB |
| GPU | GTX 1050 4GB VRAM (`num_gpu=20` capas para phi3.5) |
| SSD | 512 GB (modelos Ollama ~6.8 GB) |

---

## Inicio rapido

### Con Docker Compose
```bash
docker compose up -d
# API disponible en http://localhost:7071
# Ollama en http://localhost:11434
```

### Sin Docker (desarrollo local)
```bash
# 1. Arrancar Ollama
ollama serve

# 2. Descargar modelos (solo primera vez)
ollama pull phi3.5
ollama pull mistral

# 3. Arrancar la API
cd PEB_Automatico.Api
dotnet run

# 4. Arrancar la Web (en otra terminal)
cd PEB_Automatico.Web
dotnet run
```

---

## Documentacion

| Documento | Audiencia | Descripcion |
|---|---|---|
| [docs/MANUAL_COORDINADOR_BIM.md](docs/MANUAL_COORDINADOR_BIM.md) | Coordinadores BIM | Como usar la app, indicadores confianza, glosario BIM |
| [docs/MANUAL_DESARROLLADOR.md](docs/MANUAL_DESARROLLADOR.md) | Desarrolladores | Arquitectura, extender el sistema, Docker, tests |
| [docs/ARQUITECTURA.md](docs/ARQUITECTURA.md) | Tecnicos | Diagrama ASCII, flujos de datos, decisiones de diseno |

---

## EIRs de ejemplo

En la carpeta [ejemplos/](ejemplos/) hay EIRs completos listos para copiar en la UI:

| Archivo | Tipo | Descripcion |
|---|---|---|
| `EIR_ejemplo_vivienda.txt` | Residencial | Edificio 48 viviendas, Madrid — 6.2M EUR |
| `EIR_ejemplo_infraestructura.txt` | Infraestructura | Ampliacion vial 8.6 km — 48.7M EUR |
| `EIR_ejemplo_hospital.txt` | Hospital | Hospital comarcal 320 camas — 87.4M EUR |

Tambien cargables directamente desde la UI con el boton **Cargar EIR de ejemplo**.

---

## Endpoints API principales

| Metodo | Ruta | Descripcion |
|---|---|---|
| POST | `/api/peb/generar` | Genera PEB completo (con cache SHA256) |
| POST | `/api/peb/stream` | Genera PEB con streaming SSE y progreso |
| POST | `/api/peb/validar` | Validacion cobertura EIR <-> PEB |
| POST | `/api/peb/generar-word` | Exporta PEB a DOCX (Formato N05 MEF) |
| POST | `/api/peb/encolar` | Encola trabajo de generacion via SignalR |
| GET  | `/api/peb/historial` | Lista todas las versiones guardadas |
| POST | `/api/peb/historial` | Guarda nueva version con revision y estado |
| DELETE | `/api/peb/historial/{id}` | Elimina version del historial |

---

> Convierte un EIR (Exchange Information Requirements) en texto libre en un PEB/BEP completo, estructurado y listo para auditoría, usando IA local con Ollama + Llama 3.1. Sin envío de datos a la nube.

---

## ?? Descripción

**PEB_Automatico** automatiza la generación del **Plan de Ejecución BIM (PEB / BEP)** conforme a la **ISO 19650-2 Anexo A**. El usuario pega el contenido del EIR del cliente, la IA lo analiza y devuelve un PEB estructurado con:

- Información completa del proyecto (nombre, cliente, ubicación, fechas)
- Hitos de entrega con fechas y responsables
- Matriz de responsabilidades BIM (BIM Manager, Coordinador, Modelador)
- Estándares y software requeridos (Revit, IFC, Uniclass, LOD/LOI)
- Estrategia de colaboración y CDE (Common Data Environment)
- Reglas de auditoría listas para el plugin de Revit

---

## ??? Arquitectura del Sistema

```
????????????????????????????????????????????????????
?  Blazor WebAssembly — PEB_Automatico.Web         ?
?  https://localhost:7136                          ?
????????????????????????????????????????????????????
                  ?  POST api/peb/generar (JSON)
                  ?
????????????????????????????????????????????????????
?  ASP.NET Core 8 API — PEB_Automatico.Api         ?
?  https://localhost:7071                          ?
?  PEBController ? System Prompt ISO 19650-2       ?
????????????????????????????????????????????????????
                  ?  HTTP localhost:11434
                  ?
????????????????????????????????????????????????????
?  Ollama — Llama 3.1 (IA local, sin internet)     ?
????????????????????????????????????????????????????
                  ?  Exporta PEB.json
                  ?
????????????????????????????????????????????????????
?  Plugin Revit — PEB_Automatico.RevitAddin        ?
?  Lee reglasAuditoria y valida el modelo BIM      ?
????????????????????????????????????????????????????
```

---

## ?? Proyectos de la Solución

| Proyecto | Framework | Descripción |
|---|---|---|
| `PEB_Automatico.Shared` | .NET Standard 2.0 | Modelos de datos compartidos entre todos los proyectos |
| `PEB_Automatico.Api` | .NET 8 | API REST — orquesta la llamada a Ollama y genera el PEB |
| `PEB_Automatico.Web` | .NET 8 · Blazor WASM | Interfaz web con dashboard de acordeones y exportación JSON |
| `PEB_Automatico.RevitAddin` | .NET Framework 4.8 | Plugin de Revit — lee el JSON y audita el modelo |

---

## ? Requisitos Previos

| Herramienta | Versión mínima | Enlace |
|---|---|---|
| .NET SDK | 8.0 | https://dotnet.microsoft.com/download |
| Visual Studio | 2022 v17.8+ | https://visualstudio.microsoft.com/ |
| Ollama | Última disponible | https://ollama.com/download |
| Autodesk Revit | 2022 o superior | Requiere licencia activa |

---

## ?? Guía de Instalación

### Paso 1 — Instalar y configurar Ollama

1. Descarga e instala Ollama desde https://ollama.com/download
2. Abre una terminal y descarga el modelo:
   ```
   ollama pull llama3.1
   ```
3. Verifica que Ollama esté corriendo en el puerto `11434`:
   ```
   ollama serve
   ```

### Paso 2 — Abrir la solución en Visual Studio

1. Clona o descarga el repositorio.
2. Abre el archivo `PEB_Automatico.sln` en **Visual Studio 2022**.
3. Restaura los paquetes NuGet si se solicita.

### Paso 3 — Configurar proyectos de inicio múltiple

1. Click derecho en la solución ? **Propiedades**.
2. En **Proyecto de inicio**, selecciona **Proyectos de inicio múltiples**.
3. Establece la acción de los siguientes proyectos en **Iniciar**:
   - `PEB_Automatico.Api`
   - `PEB_Automatico.Web`
4. Acepta y cierra.

### Paso 4 — Ejecutar

Presiona **F5**. Se abrirán dos procesos:
- **API** en `https://localhost:7071/swagger`
- **Web** en `https://localhost:7136`

---

## ?? Puertos por Defecto

| Proyecto | URL HTTPS | URL HTTP |
|---|---|---|
| `PEB_Automatico.Api` | https://localhost:7071 | http://localhost:5148 |
| `PEB_Automatico.Web` | https://localhost:7136 | http://localhost:5106 |
| Ollama | http://localhost:11434 | — |

> ?? Si cambias los puertos en `launchSettings.json`, actualiza también la `BaseAddress` del `HttpClient` en `PEB_Automatico.Web/Program.cs`.

---

## ?? Privacidad y Seguridad

Todo el procesamiento de IA ocurre **localmente** en tu máquina mediante Ollama. Ningún dato del proyecto, EIR ni información sensible es enviada a servicios externos o a la nube.

---

## ?? Estructura del Repositorio

```
PEB_Automatico/
??? PEB_Automatico.Shared/
?   ??? Models/
?       ??? PEBContrato.cs          # Modelos ISO 19650-2
??? PEB_Automatico.Api/
?   ??? Controllers/
?   ?   ??? PEBController.cs        # Lógica IA + limpieza JSON
?   ??? Program.cs                  # CORS + pipeline
??? PEB_Automatico.Web/
?   ??? Pages/
?   ?   ??? Home.razor              # Dashboard con acordeones
?   ?   ??? Instrucciones.razor     # Guía técnica ISO 19650
?   ??? Components/
?   ?   ??? InfoItem.razor          # Componente clave-valor
?   ??? Layout/
?   ?   ??? NavMenu.razor           # Navegación lateral
?   ??? wwwroot/
?       ??? index.html              # JSInterop: descargarArchivo()
??? PEB_Automatico.RevitAddin/      # Plugin Revit .NET 4.8
??? README.md
??? INSTRUCCIONES.md                # Manual del Coordinador BIM
```

---

## ?? Licencia

MIT License — libre para uso personal y comercial.