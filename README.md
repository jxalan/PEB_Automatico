<div align="center">

<a id="top"></a>

# 🏗️ PEB_Automatico

### Generador Automático de Plan de Ejecución BIM

<br>

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![Blazor WASM](https://img.shields.io/badge/Blazor-WASM-512BD4?style=for-the-badge&logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![Ollama](https://img.shields.io/badge/Ollama-Local_AI-black?style=for-the-badge&logo=ollama&logoColor=white)](https://ollama.com)
[![ISO 19650](https://img.shields.io/badge/ISO-19650--2-0052CC?style=for-the-badge&logo=iso&logoColor=white)](https://www.iso.org/standard/68078.html)
[![License](https://img.shields.io/badge/Licencia-MIT-green?style=for-the-badge&logo=opensourceinitiative&logoColor=white)](LICENSE)

<br>

**Convierte un EIR (Exchange Information Requirements) en texto libre en un PEB/BEP completo,
estructurado y listo para auditoría — conforme a ISO 19650-2 Anexo A y MEF Formato N°05.**
Usando IA local con Ollama. Sin envío de datos a la nube.**

</div>

<table>
<tr>
<td width="50%">

### 🤖 ¿Qué hace?
Pega el EIR del cliente, selecciona el tipo de proyecto y el modelo IA. En menos de 2 minutos obtienes un **PEB contractual completo** con roles, hitos LOIN, CDE, matriz RACI y reglas de auditoría para Revit.

### 👥 ¿Para quién?
Coordinadores BIM, jefes de proyecto y equipos de diseño que trabajan bajo **ISO 19650-2** o el Plan BIM Perú (MEF D.S. 329-2020-EF).

</td>
<td width="50%">

### ⏱️ ¿Cuánto ahorra?
Reduce la redacción del PEB de **4–8 horas a menos de 10 minutos** por proyecto — un **95% de reducción** en tiempo de preparación documental BIM.

### 🔒 ¿Es seguro?
**100% local.** Ollama corre en tu máquina. Ningún EIR, dato de proyecto ni información confidencial sale de tu equipo.

</td>
</tr>
</table>

<div align="center">

<br>

### 📊 Métricas del Sistema

| ⚡ Tiempo con phi3.5 | 🎯 Tiempo con mistral | 🏗️ Secciones ISO 19650 | 🔌 Versiones Revit |
|:---:|:---:|:---:|:---:|
| **~1 min** | **~4 min** | **12** | **2022–2026** |
| GPU parcial · GTX 1050 | CPU · i7-7700HQ | PEB Formato N°05 MEF | Plugin .NET 4.8 |

<br>

---

### 📋 Índice de Contenidos

![GENERACIÓN & USO](https://img.shields.io/badge/🤖_GENERACIÓN_%26_USO-1a3a6e?style=flat-square)

[![CARACTERÍSTICAS](https://img.shields.io/badge/-CARACTERÍSTICAS-1d4ed8?style=flat-square&logoColor=white)](#sec-caracteristicas)
[![ARQUITECTURA](https://img.shields.io/badge/-ARQUITECTURA-1d4ed8?style=flat-square&logoColor=white)](#sec-arquitectura)
[![INICIO RÁPIDO](https://img.shields.io/badge/-INICIO_RÁPIDO-1d4ed8?style=flat-square&logoColor=white)](#sec-inicio)
[![CÓMO USAR](https://img.shields.io/badge/-CÓMO_USAR-1d4ed8?style=flat-square&logoColor=white)](#sec-uso)
[![MODELOS IA](https://img.shields.io/badge/-MODELOS_IA-1d4ed8?style=flat-square&logoColor=white)](#sec-modelos)
[![EJEMPLOS EIR](https://img.shields.io/badge/-EJEMPLOS_EIR-1d4ed8?style=flat-square&logoColor=white)](#sec-ejemplos)

![TÉCNICO & REFERENCIA](https://img.shields.io/badge/⚙️_TÉCNICO_%26_REFERENCIA-1a1a1a?style=flat-square)

[![PROYECTOS](https://img.shields.io/badge/-PROYECTOS-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-proyectos)
[![ENDPOINTS API](https://img.shields.io/badge/-ENDPOINTS_API-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-endpoints)
[![SIGNALR](https://img.shields.io/badge/-SIGNALR-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-signalr)
[![ESTRUCTURA](https://img.shields.io/badge/-ESTRUCTURA-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-estructura)
[![REQUISITOS](https://img.shields.io/badge/-REQUISITOS-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-requisitos)
[![HARDWARE](https://img.shields.io/badge/-HARDWARE-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-hardware)

![SOPORTE & PROYECTO](https://img.shields.io/badge/🛠️_SOPORTE_%26_PROYECTO-033a27?style=flat-square)

[![TROUBLESHOOTING](https://img.shields.io/badge/-TROUBLESHOOTING-ffffff?style=flat-square&labelColor=065f46)](#sec-troubleshooting)
[![DOCUMENTACIÓN](https://img.shields.io/badge/-DOCUMENTACIÓN-ffffff?style=flat-square&labelColor=065f46)](#sec-documentacion)
[![PRIVACIDAD](https://img.shields.io/badge/-PRIVACIDAD-ffffff?style=flat-square&labelColor=065f46)](#sec-privacidad)
[![CHANGELOG](https://img.shields.io/badge/-CHANGELOG-ffffff?style=flat-square&labelColor=065f46)](#sec-changelog)
[![LICENCIA](https://img.shields.io/badge/-LICENCIA-ffffff?style=flat-square&labelColor=7f1d1d)](#sec-licencia)

</div>

---

<a id="sec-caracteristicas"></a>

## ✨ Características Principales

<table>
<tr>
<td width="50%">

### 🤖 Generación IA Local
Usa `phi3.5` (GPU, ~1 min) o `mistral` (CPU, ~4 min). Sin API keys, sin internet, sin costos recurrentes.

### 🏗️ Plantillas por Tipo de Proyecto
Prompts especializados para Residencial, Infraestructura, Hospital, Data Center y General.

### 🔍 Validación EIR ↔ PEB
Cobertura automática de 10 secciones ISO 19650 con porcentaje y lista de requisitos faltantes.

### 🟢 Indicadores de Confianza
Badge por sección: 🟢 Alta (dato literal del EIR) · 🟡 Media (inferido) · 🔴 Baja (por defecto).

### 📄 Exportación DOCX
Formato N°05 MEF: portada institucional, sección RACI, hitos LOIN, OmniClass, pie ISO 19650-2.

### 💾 Historial de Versiones
Revisiones P01/C01/A01 con estados Preliminar / Coordinación / Aprobado. JSON persistente en servidor.

</td>
<td width="50%">

### ⚡ Streaming SSE
Barra de progreso en tiempo real con etapas visibles: Analizando EIR → Generando → Finalizando.

### 🔄 Cola SignalR
Para EIRs complejos (+800 palabras): encola inmediatamente, retorna `jobId` y notifica al completar.

### 📦 Caché SHA256
Hash del EIR + modelo → respuesta instantánea en repeticiones (TTL 24 horas).

### 🐳 Docker Compose
Servicios `ollama` (con soporte GPU) + `api` con volumen persistente para historial.

### 🔌 Plugin Revit
.NET 4.8 — carga el PEB JSON y ejecuta auditoría QA/QC automática sobre el modelo BIM.

### 📋 Wizard PEB en 5 Pasos
Proyecto → Equipo BIM → Hitos LOIN → CDE / Nomenclatura → Exportar.

</td>
</tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-arquitectura"></a>

## 🏛️ Arquitectura del Sistema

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
│  └──────────────────────────────┘  │  edificacion_resi….txt  │  │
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

> Ver [`docs/ARQUITECTURA.md`](docs/ARQUITECTURA.md) para flujos de datos detallados y decisiones de diseño.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-proyectos"></a>

## 📦 Proyectos de la Solución

| Proyecto | Framework | Descripción |
|---|---|---|
| `PEB_Automatico.Shared` | .NET Standard 2.0 | Modelos compartidos: `PEBContrato`, `ValidacionEIR`, `VersionPEB`, `PEBRequest` |
| `PEB_Automatico.Api` | .NET 8 | API REST · SignalR · Exportación DOCX · Historial · Caché · Prompts IA |
| `PEB_Automatico.Web` | .NET 8 · Blazor WASM | Wizard PEB · Validación EIR · Historial versiones · Badges confianza |
| `PEB_Automatico.RevitAddin` | .NET Framework 4.8 | Plugin Revit: carga PEB JSON y ejecuta auditoría QA/QC automática |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-requisitos"></a>

## ⚙️ Requisitos Previos

| Herramienta | Versión mínima | Notas |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | **8.0** | Requerido para Api y Web |
| [Visual Studio](https://visualstudio.microsoft.com/) | **2022 v17.8+** | Con carga de trabajo ASP.NET y Blazor |
| [Ollama](https://ollama.com/download) | Última disponible | Instalar primero, antes de correr la API |
| Autodesk Revit | **2022** o superior | Solo para el plugin RevitAddin |

<a id="sec-hardware"></a>

### 💻 Hardware Recomendado — Dell Inspiron i5577

| Componente | Valor | Uso en el sistema |
|---|---|---|
| CPU | i7-7700HQ (8 hilos) | `num_thread=8` en Ollama para capas CPU |
| RAM | 16 GB | Mínimo 8 GB libres antes de generar un PEB |
| GPU | GTX 1050 · 4 GB VRAM | `num_gpu=20` capas → phi3.5 usa GPU parcialmente |
| SSD | 512 GB | Modelos Ollama ~6.8 GB en `C:\Users\…\.ollama\models` |

> ⚠️ **Antes de generar un PEB:** cierra Chrome, Teams y Revit para liberar RAM/VRAM.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-inicio"></a>

## 🚀 Inicio Rápido

### 🐳 Opción A — Con Docker Compose

```bash
# Arranca Ollama + API en contenedores
docker compose up -d

# Verificar que los servicios están corriendo
docker compose ps

# Ver logs de la API
docker compose logs -f api
```

- **API** → `http://localhost:7071`
- **Ollama** → `http://localhost:11434`
- **Historial** persistente en volumen Docker `peb_historial`

> ⚠️ Primera vez — descargar modelos dentro del contenedor:
> ```bash
> docker exec -it peb_automatico-ollama-1 ollama pull phi3.5
> docker exec -it peb_automatico-ollama-1 ollama pull mistral
> ```

---

### 💻 Opción B — Desarrollo Local (Visual Studio)

#### Paso 1 — Verificar Ollama
```bash
# Debe mostrar "Ollama is running" en el navegador:
http://localhost:11434

# Si no responde:
ollama serve
```

#### Paso 2 — Descargar los modelos (solo la primera vez)
```bash
ollama pull phi3.5    # ~2.2 GB · 5-15 min
ollama pull mistral   # ~4.1 GB · 10-25 min
ollama list           # Verificar instalación
```

#### Paso 3 — Configurar inicio múltiple en Visual Studio
1. Clic derecho en la solución → **Propiedades**
2. **Proyectos de inicio múltiples** → Establecer en **Iniciar**:
   - `PEB_Automatico.Api`
   - `PEB_Automatico.Web`
3. Aceptar → **F5**

#### Paso 4 — URLs de acceso

| Proyecto | URL | Endpoint |
|---|---|---|
| `PEB_Automatico.Api` | `https://localhost:7071` | `/swagger` para Swagger UI |
| `PEB_Automatico.Web` | `https://localhost:7136` | Página principal |
| Ollama | `http://localhost:11434` | `/v1/chat/completions` |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-uso"></a>

## 📖 Cómo Usar la Aplicación

### 1️⃣ Seleccionar Tipo de Proyecto

Elige el tipo antes de pegar el EIR. Esto carga el prompt especializado correspondiente:

| Tipo | Prompt cargado | Disciplinas típicas |
|---|---|---|
| 🌐 General | `base_iso19650.txt` | Todas las disciplinas |
| 🏠 Edificación Residencial | `edificacion_residencial.txt` | ARQ · EST · MEP |
| 🛣️ Infraestructura | `infraestructura.txt` | CIV · DRE · EST · GIS |
| 🏥 Hospital | `hospital.txt` | ARQ · EST · MEP · GAS · EQP |
| 🖥️ Data Center | `data_center.txt` | MEP-ELE · HVAC · TEC · SEG |

<a id="sec-modelos"></a>

### 2️⃣ Seleccionar Modelo IA

| Modelo | Velocidad | Calidad | Cuándo usarlo |
|---|---|---|---|
| ⚡ `phi3.5` | ~45–90 seg | Buena | Pruebas, demos, EIR cortos (<500 palabras) |
| 🎯 `mistral` | ~3–6 min | Excelente | Entrega final, EIR complejos (+800 palabras) |

### 3️⃣ Pegar el EIR y Generar

- Pega el texto completo del EIR en el área de texto
- O pulsa **📂 Cargar EIR de ejemplo** para cargar uno de los 3 ejemplos incluidos
- Pulsa **🤖 Asistente IA — Generar PEB**
- La barra de progreso SSE muestra el avance en tiempo real

### 4️⃣ Revisar con el Wizard

El PEB generado se organiza en 5 pestañas editables:

| Paso | Contenido | Qué revisar |
|---|---|---|
| **1** | Datos del proyecto | CUI, nombre, cliente, fechas, ubicación |
| **2** | Equipo BIM | Nombres reales, empresas, correos |
| **3** | Hitos de entrega | Fechas, LOD/LOI, disciplinas, formatos |
| **4** | CDE y nomenclatura | URL del CDE, códigos de proyecto y estados |
| **5** | Exportar | DOCX Formato N°05 · JSON · Guardar en historial |

### 5️⃣ Indicadores de Confianza

| Badge | Significado | Acción recomendada |
|---|---|---|
| 🟢 **Alta** | Dato extraído literalmente del EIR | Verificar formato — no requiere cambios |
| 🟡 **Media** | Inferido del contexto con fundamento | Revisar y confirmar con el cliente |
| 🔴 **Baja** | Generado por defecto (no estaba en EIR) | **Completar manualmente** |

### 6️⃣ Validar Cobertura EIR ↔ PEB

- Expande la sección **🔍 Validación EIR ↔ PEB** y pulsa **Ejecutar Validación**
- El sistema analiza 10 secciones ISO 19650 por coincidencia de palabras clave
- La barra muestra el % de cobertura global
- Los requisitos en ❌ rojo son los que debes completar manualmente

| % Cobertura | Interpretación |
|---|---|
| 90–100% | ✅ Excelente — listo para revisión del cliente |
| 70–89% | 🟡 Bueno — completar secciones marcadas en rojo |
| 50–69% | 🟠 Básico — añadir más información al EIR |
| < 50% | 🔴 Insuficiente — el EIR debe ampliarse significativamente |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-ejemplos"></a>

## 📂 EIRs de Ejemplo

En la carpeta [`ejemplos/`](ejemplos/) hay EIRs completos con vocabulario técnico BIM real (Revit, IFC, COBie, Uniclass 2015, NBS Chorus):

| Archivo | Tipo | Descripción | Presupuesto |
|---|---|---|---|
| `EIR_ejemplo_vivienda.txt` | 🏠 Residencial | Edificio 48 viviendas · 2 bloques · Madrid | 6.2M EUR |
| `EIR_ejemplo_infraestructura.txt` | 🛣️ Infraestructura | Ampliación vial 8.6 km · N-320A · Madrid | 48.7M EUR |
| `EIR_ejemplo_hospital.txt` | 🏥 Hospital | Hospital comarcal 320 camas · Vic, Barcelona | 87.4M EUR |

Cada EIR incluye: propósito, usos BIM obligatorios, software, formatos IFC/COBie, LOD/LOI por fase, CDE, responsabilidades, hitos, ISO 19650 y criterios de aceptación.

> Cargables directamente desde la UI con el botón **📂 Cargar EIR de ejemplo**.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-endpoints"></a>

## 🔌 Endpoints API

| Método | Ruta | Descripción | Body |
|---|---|---|---|
| `POST` | `/api/peb/generar` | Genera PEB completo con caché SHA256 | `PEBRequest` |
| `POST` | `/api/peb/stream` | Streaming SSE token a token | `PEBRequest` |
| `POST` | `/api/peb/validar` | Valida cobertura EIR ↔ PEB | `{TextoEIR, Peb}` |
| `POST` | `/api/peb/generar-word` | Exporta DOCX Formato N°05 MEF | `PEBContrato` |
| `POST` | `/api/peb/encolar` | Encola trabajo → retorna `jobId` | `PEBRequest` |
| `GET` | `/api/peb/historial` | Lista todas las versiones | — |
| `POST` | `/api/peb/historial` | Guarda versión con revisión y estado | `VersionPEB` |
| `DELETE` | `/api/peb/historial/{id}` | Elimina versión por ID | `id` (GUID) |

<a id="sec-signalr"></a>

### 📡 SignalR Hub — `/hubs/peb`

| Evento | Payload | Descripción |
|---|---|---|
| `progreso` | `{mensaje, porcentaje}` | Avance durante la generación |
| `completado` | `PEBContrato` (JSON) | PEB listo |
| `error` | `string` | Error durante la generación |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-estructura"></a>

## 🗂️ Estructura del Repositorio

```
PEB_Automatico/
├── 📁 PEB_Automatico.Shared/
│   └── Models/
│       ├── PEBContrato.cs         ← Modelo principal ISO 19650-2 / MEF N°05
│       ├── PEBRequest.cs          ← Request: TipoProyecto + ModeloIA
│       ├── ValidacionEIR.cs       ← ValidacionEIR, SeccionValidada, NivelConfianza
│       └── VersionPEB.cs          ← Versionado P01/C01/A01
│
├── 📁 PEB_Automatico.Api/
│   ├── Controllers/
│   │   └── PEBController.cs       ← Todos los endpoints REST
│   ├── Services/
│   │   ├── ValidadorEIRService.cs ← String matching ISO 19650
│   │   ├── HistorialPEBService.cs ← CRUD historial/*.json
│   │   ├── ColaPEBService.cs      ← BackgroundService + Channel<T> + SignalR
│   │   └── WordDocumentService.cs ← DOCX con DocumentFormat.OpenXml
│   ├── Hubs/
│   │   └── PEBHub.cs              ← SignalR Hub /hubs/peb
│   ├── Prompts/
│   │   ├── base_iso19650.txt      ← System prompt + few-shot examples
│   │   ├── edificacion_residencial.txt
│   │   ├── infraestructura.txt
│   │   ├── hospital.txt
│   │   └── data_center.txt
│   ├── Program.cs                 ← CORS + SignalR + Caché + Cola
│   ├── appsettings.json           ← Ollama URL, num_gpu=20, num_thread=8
│   └── Dockerfile                 ← Multi-stage build .NET 8
│
├── 📁 PEB_Automatico.Web/
│   ├── Pages/
│   │   ├── Home.razor             ← Wizard, validación, badges confianza
│   │   ├── Historial.razor        ← Versiones + descarga + eliminar
│   │   └── Instrucciones.razor    ← Manual de uso en la UI
│   ├── Layout/
│   │   └── NavMenu.razor          ← Navegación: Inicio · Historial · Instrucciones
│   └── wwwroot/index.html         ← JSInterop: descargarArchivo()
│
├── 📁 PEB_Automatico.RevitAddin/  ← Plugin .NET 4.8 · panel WPF · auditoría
│
├── 📁 ejemplos/
│   ├── EIR_ejemplo_vivienda.txt
│   ├── EIR_ejemplo_infraestructura.txt
│   └── EIR_ejemplo_hospital.txt
│
├── 📁 docs/
│   ├── MANUAL_COORDINADOR_BIM.md  ← Guía de uso para Coordinadores BIM
│   ├── MANUAL_DESARROLLADOR.md    ← Guía técnica para desarrolladores
│   └── ARQUITECTURA.md            ← Diagramas y decisiones de diseño
│
├── docker-compose.yml             ← ollama (GPU) + api + volumen historial
├── LICENSE                        ← MIT License
└── README.md
```

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-documentacion"></a>

## 📚 Documentación

| Documento | Audiencia | Contenido |
|---|---|---|
| [📘 MANUAL_COORDINADOR_BIM.md](docs/MANUAL_COORDINADOR_BIM.md) | Coordinadores BIM | Cómo redactar el EIR, usar la app, badges de confianza, exportar DOCX, historial, glosario |
| [🔧 MANUAL_DESARROLLADOR.md](docs/MANUAL_DESARROLLADOR.md) | Desarrolladores | Añadir tipos de proyecto, editar prompts, Docker, tests, extender el plugin Revit |
| [🏛️ ARQUITECTURA.md](docs/ARQUITECTURA.md) | Técnicos | Diagrama ASCII completo, flujos de datos, decisiones de diseño |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-troubleshooting"></a>

## 🛠️ Solución de Problemas

| Error | Causa | Solución |
|---|---|---|
| `connection refused` al llamar a Ollama | Ollama no está corriendo | Ejecutar `ollama serve` en terminal |
| Respuesta tarda +10 min | Poca RAM libre | Cerrar Chrome, Teams y Revit; reducir `num_ctx` a 2048 en `appsettings.json` |
| JSON malformado del modelo | phi3.5 añade texto extra | El controlador limpia automáticamente entre `{` y `}` |
| Error `out of memory` | Modelo no cabe en VRAM | Reducir `num_gpu` a 10 o a 0 en `appsettings.json` |
| Calidad baja con mistral | System prompt incompleto | Verificar que `base_iso19650.txt` se copia al build (`CopyToOutputDirectory=Always`) |
| `model not found` | Modelo no descargado | Ejecutar `ollama pull phi3.5` o `ollama pull mistral` |
| Emojis o caracteres corruptos `???` | Archivo sin UTF-8 BOM | En VS: Archivo → Guardar como → Opciones avanzadas → Unicode (UTF-8 con firma) |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-privacidad"></a>

## 🔒 Privacidad y Seguridad

Todo el procesamiento de IA ocurre **100% localmente** en tu máquina mediante Ollama.
**Ningún dato** del proyecto, EIR ni información confidencial se envía a servicios externos.

Los modelos se almacenan en: `C:\Users\{usuario}\.ollama\models\`

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-changelog"></a>

## 📋 Changelog

Ver el historial completo de cambios en [`CHANGELOG.md`](CHANGELOG.md).

| Versión | Fecha | Resumen |
|---|---|---|
| **v2.1.0** | 2025-07 | `num_ctx` 32768 · validación `tieneContenido` robusta · log diagnóstico RAW |
| **v2.0.0** | 2025-06 | Wizard 5 pasos · badges confianza · historial versiones · DOCX Formato N°05 |
| **v1.1.0** | 2025-05 | Streaming SSE · cola SignalR · caché SHA256 · plugin RevitAddin |
| **v1.0.0** | 2025-04 | Generación PEB con Ollama · phi3.5 · mistral · validación EIR ↔ PEB |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-licencia"></a>

## 📜 Licencia

Este proyecto está bajo la licencia **MIT**. Ver el archivo [LICENSE](LICENSE) para más detalles.

```
MIT License — Copyright (c) 2025 PEB_Automatico Contributors
Libre para uso personal y comercial con atribución.
```

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>
