# ??? PEB_Automatico
# 🏗️ PEB_Automatico
### Generador Automático de Plan de Ejecución BIM — ISO 19650-2 / MEF Formato N°05

Convierte un **EIR (Exchange Information Requirements)** en un **PEB/BEP completo**, estructurado y listo para auditoría, usando **IA local con Ollama**. Sin envío de datos a la nube.

---

## ✨ Características principales

| # | Característica | Detalle |
|---|---|---|
| 1 | 🤖 **Generación IA** | `phi3.5` (~1 min GPU) o `mistral` (~4 min CPU) — 100% local, sin internet |
| 2 | 🏗️ **Plantillas por tipo** | Residencial · Infraestructura · Hospital · Data Center · General |
| 3 | 🔍 **Validación EIR ↔ PEB** | Cobertura automática de 10 secciones ISO 19650 con % de cumplimiento |
| 4 | 🟢 **Indicadores de confianza** | Badge por sección: 🟢 Alta (literal del EIR) · 🟡 Media (inferido) · 🔴 Baja (por defecto) |
| 5 | 📄 **Exportación DOCX** | Formato N°05 MEF: portada institucional, RACI, hitos LOIN, OmniClass, pie ISO 19650-2 |
| 6 | 💾 **Historial de versiones** | Revisiones P01/C01/A01 · Estados Preliminar/Coordinación/Aprobado · JSON persistente |
| 7 | ⚡ **Streaming SSE** | Barra de progreso en tiempo real con etapas (Analizando EIR → Generando → Finalizando) |
| 8 | 🔄 **Cola SignalR** | Para EIRs complejos (+800 palabras): encola, retorna jobId, notifica al completar |
| 9 | 📦 **Caché SHA256** | Hash del EIR + modelo → respuesta instantánea en repeticiones (TTL 24h) |
| 10 | 🐳 **Docker Compose** | Servicios `ollama` (GPU) + `api` con volumen persistente para historial |
| 11 | 🔌 **Plugin Revit** | .NET 4.8 · Auditoría QA/QC automática sobre el modelo BIM desde el PEB JSON |
| 12 | 📋 **Wizard PEB** | 5 pasos: Asistente IA → Proyecto → Roles → Estrategia → Estandares → Generar |

---

## 🏛️ Arquitectura del sistema

```
┌──────────────────────────────────────────────────────────────────┐
│  👤 USUARIO  (Coordinador BIM / Jefe de Proyecto)                │
└──────────────────────────┬───────────────────────────────────────┘
                           │  HTTPS — Browser
                           ▼
┌──────────────────────────────────────────────────────────────────┐
│  🌐  PEB_Automatico.Web  (.NET 8 · Blazor WASM)                  │
│                                                                  │
│  ┌─────────────────┐  ┌──────────────────┐  ┌────────────────┐  │
│  │  🤖 Asistente IA │  │  📂 Historial    │  │  📖 Instruc.  │  │
│  │  Tipo proyecto  │  │  Versiones P/C/A │  │  Manual EIR   │  │
│  │  Modelo IA      │  │  Descargar JSON  │  └────────────────┘  │
│  │  EIR textarea   │  │  Eliminar        │                      │
│  │  EIRs ejemplo   │  └──────────────────┘                      │
│  │  Wizard 5 pasos │                                             │
│  │  🔍 Validación  │  ┌──────────────────────────────────────┐   │
│  │  🟢🟡🔴 Badges  │  │  SignalR Client · eventos SSE        │   │
│  │  Export DOCX    │  │  progreso / completado / error       │   │
│  │  Export JSON    │  └──────────────────────────────────────┘   │
│  │  💾 Historial   │                                             │
│  └─────────────────┘                                             │
└──────────────────────────┬───────────────────────────────────────┘
                           │  HTTP REST + SSE + SignalR WebSocket
                           ▼
┌──────────────────────────────────────────────────────────────────┐
│  ⚙️  PEB_Automatico.Api  (.NET 8 · ASP.NET Core)                 │
│                                                                  │
│  POST /api/peb/generar       → Genera PEB (caché + Ollama)       │
│  POST /api/peb/stream        → Streaming SSE de tokens           │
│  POST /api/peb/validar       → Validación EIR ↔ PEB              │
│  POST /api/peb/generar-word  → Exporta a DOCX Formato N°05       │
│  POST /api/peb/encolar       → Encola trabajo via SignalR         │
│  GET|POST|DELETE /api/peb/historial → Gestión de versiones       │
│                                                                  │
│  ┌──────────────┐ ┌──────────────┐ ┌──────────────────────────┐  │
│  │ WordDocument │ │ ValidadorEIR │ │  HistorialPEB            │  │
│  │ Service      │ │ Service      │ │  Service (JSON files)    │  │
│  │ (OpenXml)    │ │ (ISO 19650   │ │  historial/*.json        │  │
│  └──────────────┘ │  keywords)   │ └──────────────────────────┘  │
│                   └──────────────┘                               │
│  ┌──────────────────────────────┐  ┌──────────────────────────┐  │
│  │  ColaPEBService              │  │  IMemoryCache            │  │
│  │  BackgroundService           │  │  SHA256(EIR+modelo)      │  │
│  │  Channel<T> · IHubContext    │  │  TTL 24 horas            │  │
│  └──────────┬───────────────────┘  └──────────────────────────┘  │
│             │                                                    │
│  ┌──────────▼───────────────────┐  ┌──────────────────────────┐  │
│  │  PEBHub (SignalR)            │  │  Prompts/*.txt           │  │
│  │  /hubs/peb · grupos jobId   │  │  base_iso19650.txt       │  │
│  └──────────────────────────────┘  │  edificacion_resi…txt   │  │
│                                    │  infraestructura.txt    │  │
│                                    │  hospital.txt           │  │
│                                    │  data_center.txt        │  │
│                                    └──────────────────────────┘  │
└──────────────────────────┬───────────────────────────────────────┘
                           │  HTTP localhost:11434
                           ▼
┌──────────────────────────────────────────────────────────────────┐
│  🦙  Ollama  (proceso local)                                     │
│  http://localhost:11434/v1/chat/completions                      │
│                                                                  │
│  ┌──────────────────────────┐  ┌──────────────────────────────┐  │
│  │  ⚡ phi3.5  (3.8B)       │  │  🎯 mistral  (7B)            │  │
│  │  GPU: GTX 1050 parcial  │  │  CPU: i7-7700HQ 8 hilos      │  │
│  │  ~45-90 seg             │  │  ~3-6 min                    │  │
│  │  temperature = 0.0      │  │  temperature = 0.0           │  │
│  └──────────────────────────┘  └──────────────────────────────┘  │
└──────────────────────────┬───────────────────────────────────────┘
                           │  Exporta PEB.json
                           ▼
┌──────────────────────────────────────────────────────────────────┐
│  🔌  PEB_Automatico.RevitAddin  (.NET Framework 4.8)             │
│  Carga el JSON · Valida elementos Revit vs ReglasAuditoria       │
│  Reporta incumplimientos: Error / Advertencia en panel WPF       │
└──────────────────────────────────────────────────────────────────┘
```

> Ver [`docs/ARQUITECTURA.md`](docs/ARQUITECTURA.md) para flujos de datos y decisiones de diseño.

---

## 📦 Proyectos de la solución

| Proyecto | Framework | Descripción |
|---|---|---|
| `PEB_Automatico.Shared` | .NET Standard 2.0 | Modelos compartidos: `PEBContrato`, `ValidacionEIR`, `VersionPEB`, `PEBRequest` |
| `PEB_Automatico.Api` | .NET 8 | API REST · SignalR · Exportación DOCX · Historial · Caché · Prompts IA |
| `PEB_Automatico.Web` | .NET 8 · Blazor WASM | Wizard PEB · Validación EIR · Historial versiones · Badges confianza |
| `PEB_Automatico.RevitAddin` | .NET Framework 4.8 | Plugin Revit: carga PEB JSON y ejecuta auditoría QA/QC automática |

---

## ⚙️ Requisitos previos

| Herramienta | Versión mínima | Notas |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | **8.0** | Requerido para Api y Web |
| [Visual Studio](https://visualstudio.microsoft.com/) | **2022 v17.8+** | Con carga de trabajo ASP.NET y Blazor |
| [Ollama](https://ollama.com/download) | Última disponible | Instalar primero, antes de correr la API |
| Autodesk Revit | **2022** o superior | Solo para el plugin RevitAddin |

### 💻 Hardware recomendado — Dell Inspiron i5577

| Componente | Valor | Uso en el sistema |
|---|---|---|
| CPU | i7-7700HQ (8 hilos) | `num_thread=8` en Ollama para capas CPU |
| RAM | 16 GB | Mínimo 8 GB libres antes de generar un PEB |
| GPU | GTX 1050 · 4 GB VRAM | `num_gpu=20` capas → phi3.5 usa GPU parcialmente |
| SSD | 512 GB | Modelos Ollama ocupan ~6.8 GB en `C:\Users\…\.ollama\models` |

> ⚠️ **Antes de generar un PEB:** cierra Chrome, Teams y Revit para liberar RAM/VRAM.

---

## 🚀 Inicio rápido

### 🐳 Opción A — Con Docker Compose (recomendado para producción)

```bash
# Arranca Ollama + API en contenedores
docker compose up -d

# Verificar que los servicios están corriendo
docker compose ps

# Ver logs de la API
docker compose logs -f api
```

- **API** disponible en → `http://localhost:7071`
- **Ollama** disponible en → `http://localhost:11434`
- **Historial** persistente en volumen Docker `peb_historial`

> ⚠️ La primera vez descarga los modelos dentro del contenedor:
> ```bash
> docker exec -it peb_automatico-ollama-1 ollama pull phi3.5
> docker exec -it peb_automatico-ollama-1 ollama pull mistral
> ```

---

### 💻 Opción B — Desarrollo local (Visual Studio / dotnet run)

#### Paso 1 — Instalar y verificar Ollama
```bash
# Abrir en navegador — debe mostrar "Ollama is running"
http://localhost:11434

# Si no está corriendo, ejecutar en terminal:
ollama serve
```

#### Paso 2 — Descargar los modelos (solo la primera vez)
```bash
# Modelo primario: rápido, usa GPU parcialmente (~45-90 seg/PEB)
ollama pull phi3.5

# Modelo secundario: mayor calidad, corre en CPU (~3-6 min/PEB)
ollama pull mistral

# Verificar que están instalados
ollama list
```

#### Paso 3 — Configurar proyectos de inicio en Visual Studio
1. Clic derecho en la solución → **Propiedades**
2. Seleccionar **Proyectos de inicio múltiples**
3. Establecer en **Iniciar**: `PEB_Automatico.Api` y `PEB_Automatico.Web`
4. Aceptar y presionar **F5**

#### Paso 4 — URLs de acceso
| Proyecto | HTTPS | Swagger |
|---|---|---|
| `PEB_Automatico.Api` | `https://localhost:7071` | `https://localhost:7071/swagger` |
| `PEB_Automatico.Web` | `https://localhost:7136` | — |
| Ollama | `http://localhost:11434` | — |

---

## 📖 Cómo usar la aplicación

### 1️⃣ Seleccionar tipo de proyecto
Elige el tipo antes de pegar el EIR. Esto carga un prompt especializado:

| Tipo | Prompt cargado | Disciplinas típicas |
|---|---|---|
| 🏠 Edificación Residencial | `edificacion_residencial.txt` | ARQ · EST · MEP |
| 🛣️ Infraestructura | `infraestructura.txt` | CIV · DRE · EST · GIS |
| 🏥 Hospital | `hospital.txt` | ARQ · EST · MEP · GAS · EQP |
| 🖥️ Data Center | `data_center.txt` | MEP-ELE · HVAC · TEC · SEG |
| 📋 General | `base_iso19650.txt` | Todas las disciplinas |

### 2️⃣ Seleccionar modelo IA

| Modelo | Velocidad | Calidad | Cuándo usarlo |
|---|---|---|---|
| ⚡ `phi3.5` | ~45-90 seg | Buena | Pruebas, demos, EIR cortos (<500 palabras) |
| 🎯 `mistral` | ~3-6 min | Excelente | Entrega final, EIR complejos (+800 palabras) |

### 3️⃣ Pegar el EIR y generar
- Pega el texto completo del EIR en el área de texto
- O usa el botón **📂 Cargar EIR de ejemplo** para cargar uno de los 3 ejemplos incluidos
- Pulsa **🤖 Asistente IA — Generar PEB**
- La barra de progreso muestra el avance en tiempo real (SSE)

### 4️⃣ Revisar con el Wizard
El PEB generado se muestra en 5 pestañas editables:
- **Paso 1** — Datos del proyecto (CUI, nombre, cliente, fechas)
- **Paso 2** — Equipo de ejecución BIM (roles, empresa, correo)
- **Paso 3** — Hitos de entrega LOIN (LOD + LOI por disciplina)
- **Paso 4** — CDE, nomenclatura, clasificación OmniClass
- **Paso 5** — Exportar DOCX / JSON / Guardar en historial

### 5️⃣ Interpretar los indicadores de confianza

| Badge | Significado | Acción recomendada |
|---|---|---|
| 🟢 **Alta** | Dato extraído literalmente del EIR | Verificar formato, no requiere cambios |
| 🟡 **Media** | Inferido del contexto del EIR | Revisar y confirmar con el cliente |
| 🔴 **Baja** | Generado por defecto (no estaba en el EIR) | **Completar manualmente** |

### 6️⃣ Validar cobertura EIR ↔ PEB
Después de generar el PEB, expande la sección **🔍 Validación EIR ↔ PEB**:
- Pulsa **Ejecutar Validación**
- El sistema analiza 10 secciones ISO 19650 por keywords
- La barra de progreso muestra el % de cobertura
- Los requisitos en ❌ rojo son los que debes completar manualmente

---

## 📚 Documentación

| Documento | Audiencia | Contenido |
|---|---|---|
| [📘 docs/MANUAL_COORDINADOR_BIM.md](docs/MANUAL_COORDINADOR_BIM.md) | Coordinadores BIM | Cómo usar la app, indicadores de confianza, exportar DOCX, historial, glosario BIM |
| [🔧 docs/MANUAL_DESARROLLADOR.md](docs/MANUAL_DESARROLLADOR.md) | Desarrolladores | Añadir tipos de proyecto, editar prompts, Docker, tests, extender plugin Revit |
| [🏛️ docs/ARQUITECTURA.md](docs/ARQUITECTURA.md) | Técnicos | Diagrama ASCII completo, flujos de datos, decisiones de diseño |

---

## 📂 EIRs de ejemplo

En la carpeta [`ejemplos/`](ejemplos/) hay EIRs completos con vocabulario técnico BIM real (Revit, IFC, COBie, Uniclass 2015, NBS Chorus), listos para pegar en la UI o cargar con el botón **📂 Cargar EIR de ejemplo**:

| Archivo | Tipo | Descripción | Presupuesto |
|---|---|---|---|
| `EIR_ejemplo_vivienda.txt` | 🏠 Residencial | Edificio 48 viviendas · 2 bloques · Madrid | 6.2M EUR |
| `EIR_ejemplo_infraestructura.txt` | 🛣️ Infraestructura | Ampliación vial 8.6 km · N-320A · Madrid | 48.7M EUR |
| `EIR_ejemplo_hospital.txt` | 🏥 Hospital | Hospital comarcal 320 camas · Vic, Barcelona | 87.4M EUR |

Cada EIR incluye: información del proyecto, usos BIM obligatorios, software (Revit/Navisworks/BIM 360), formatos IFC 2x3/4/COBie, niveles LOD/LOI por fase, configuración CDE, responsabilidades, hitos, estándares ISO 19650 y criterios de aceptación.

---

## 🔌 Endpoints API

| Método | Ruta | Descripción | Body / Params |
|---|---|---|---|
| `POST` | `/api/peb/generar` | Genera PEB completo con caché SHA256 | `PEBRequest` {TextoEIR, TipoProyecto, ModeloIA} |
| `POST` | `/api/peb/stream` | Genera PEB con streaming SSE token a token | `PEBRequest` |
| `POST` | `/api/peb/validar` | Valida cobertura EIR ↔ PEB (10 secciones ISO 19650) | `{TextoEIR, Peb}` |
| `POST` | `/api/peb/generar-word` | Exporta PEB a DOCX Formato N°05 MEF | `PEBContrato` |
| `POST` | `/api/peb/encolar` | Encola trabajo de generación vía SignalR → retorna `jobId` | `PEBRequest` |
| `GET` | `/api/peb/historial` | Lista todas las versiones guardadas | — |
| `POST` | `/api/peb/historial` | Guarda nueva versión con revisión y estado | `VersionPEB` |
| `DELETE` | `/api/peb/historial/{id}` | Elimina versión del historial por ID | `id` (GUID) |

### 📡 SignalR Hub — `/hubs/peb`

Eventos que el cliente Blazor recibe:

| Evento | Payload | Descripción |
|---|---|---|
| `progreso` | `{mensaje, porcentaje}` | Actualización de avance durante la generación |
| `completado` | `PEBContrato` (JSON) | PEB generado y listo para mostrar |
| `error` | `string` | Mensaje de error durante la generación |

---

## 🗂️ Estructura del repositorio

```
PEB_Automatico/
├── 📁 PEB_Automatico.Shared/
│   └── Models/
│       ├── PEBContrato.cs         ← Modelo principal ISO 19650-2
│       ├── PEBRequest.cs          ← Request con TipoProyecto + ModeloIA
│       ├── ValidacionEIR.cs       ← ValidacionEIR, SeccionValidada, NivelConfianza
│       └── VersionPEB.cs          ← Versionado con revisión P01/C01/A01
│
├── 📁 PEB_Automatico.Api/
│   ├── Controllers/
│   │   └── PEBController.cs       ← Todos los endpoints + ValidarEIRRequest
│   ├── Services/
│   │   ├── ValidadorEIRService.cs ← String matching por keywords ISO 19650
│   │   ├── HistorialPEBService.cs ← CRUD de versiones en historial/*.json
│   │   ├── ColaPEBService.cs      ← BackgroundService + Channel<T> + SignalR
│   │   └── WordDocumentService.cs ← Genera DOCX con DocumentFormat.OpenXml
│   ├── Hubs/
│   │   └── PEBHub.cs              ← SignalR Hub /hubs/peb
│   ├── Prompts/
│   │   ├── base_iso19650.txt      ← System prompt + few-shot examples
│   │   ├── edificacion_residencial.txt
│   │   ├── infraestructura.txt
│   │   ├── hospital.txt
│   │   └── data_center.txt
│   ├── Program.cs                 ← CORS + SignalR + Caché + Cola
│   ├── appsettings.json           ← Ollama URL, modelos, num_gpu, num_thread
│   └── Dockerfile                 ← Multi-stage build .NET 8
│
├── 📁 PEB_Automatico.Web/
│   ├── Pages/
│   │   ├── Home.razor             ← Wizard PEB, validación, badges confianza
│   │   ├── Historial.razor        ← Tabla de versiones + descarga + eliminar
│   │   └── Instrucciones.razor    ← Manual de uso en la UI
│   ├── Layout/
│   │   └── NavMenu.razor          ← Navegación: Inicio · Historial · Instrucciones
│   └── wwwroot/index.html         ← JSInterop: descargarArchivo, descargarArchivoBytes
│
├── 📁 PEB_Automatico.RevitAddin/  ← Plugin .NET 4.8, panel WPF, auditoría
│
├── 📁 ejemplos/
│   ├── EIR_ejemplo_vivienda.txt
│   ├── EIR_ejemplo_infraestructura.txt
│   └── EIR_ejemplo_hospital.txt
│
├── 📁 docs/
│   ├── MANUAL_COORDINADOR_BIM.md
│   ├── MANUAL_DESARROLLADOR.md
│   └── ARQUITECTURA.md
│
├── docker-compose.yml             ← ollama + api + volumen historial
└── README.md
```

---

## 🔒 Privacidad y seguridad

Todo el procesamiento de IA ocurre **100% localmente** en tu máquina mediante Ollama.  
**Ningún dato** del proyecto, EIR ni información sensible se envía a servicios externos o a la nube.

Los modelos se almacenan localmente en: `C:\Users\{usuario}\.ollama\models\`

---

## 🛠️ Solución de problemas frecuentes

| Error | Causa | Solución |
|---|---|---|
| `connection refused` al llamar a Ollama | Ollama no está corriendo | Ejecutar `ollama serve` en terminal |
| Respuesta tarda +10 min | Poca RAM libre | Cerrar Chrome, Teams, Revit; reducir `num_ctx` a 2048 |
| JSON malformado desde el modelo | phi3.5 añade texto extra | El controlador ya limpia automáticamente entre `{` y `}` |
| Error "out of memory" | Modelo no cabe en VRAM | Reducir `num_gpu` a 10 o a 0 en `appsettings.json` |
| Calidad baja con mistral | System prompt incompleto | Verificar que `base_iso19650.txt` se copia al build con `CopyToOutputDirectory=Always` |
| "model not found" | Modelo no descargado | Ejecutar `ollama pull phi3.5` o `ollama pull mistral` |

---

## 📜 Licencia

MIT License — libre para uso personal y comercial.
