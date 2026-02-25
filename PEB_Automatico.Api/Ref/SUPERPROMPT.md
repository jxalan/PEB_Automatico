# PROMPT PARA GITHUB COPILOT — PEB_Automatico Mejoras Completas

## CONTEXTO DEL PROYECTO

Estás trabajando en `PEB_Automatico`, una solución .NET 8 que genera Planes de Ejecución BIM (PEB/BEP) conformes a ISO 19650-2 Anexo A. La arquitectura tiene 4 proyectos:

- `PEB_Automatico.Shared` — .NET Standard 2.0 — Modelos compartidos
- `PEB_Automatico.Api` — .NET 8 — API REST que orquesta Ollama
- `PEB_Automatico.Web` — .NET 8 Blazor WASM — Interfaz de usuario
- `PEB_Automatico.RevitAddin` — .NET 4.8 — Plugin de Revit

El sistema usa **Ollama** con IA local. El hardware objetivo es una laptop con **GTX 1050 4GB VRAM / i7-7700HQ / 16GB RAM**, por lo que los modelos disponibles son:

- **Modelo primario**: `phi3.5` (3.8B — cabe en GPU, respuestas rápidas ~45-90s)
- **Modelo secundario**: `mistral` (7B — mayor calidad, corre en CPU ~3-6 min)

---

## INSTRUCCIONES PARA COPILOT

Aplica **todas** las siguientes mejoras en un solo PR. Cada mejora tiene su número de referencia. No omitas ninguna. Crea archivos nuevos donde se indique y modifica los existentes según corresponda.

---

## MEJORA 1 — Validación bidireccional EIR ↔ PEB

**Archivos a crear/modificar:**
- Crear: `PEB_Automatico.Shared/Models/ValidacionEIR.cs`
- Crear: `PEB_Automatico.Api/Services/ValidadorEIRService.cs`
- Modificar: `PEB_Automatico.Api/Controllers/PEBController.cs`
- Modificar: `PEB_Automatico.Web/Pages/Home.razor`

**Implementación:**

En `ValidacionEIR.cs`:
```csharp
public class ValidacionEIR
{
    public List<SeccionValidada> Secciones { get; set; } = new();
    public int PorcentajeCumplimiento { get; set; }
    public List<string> RequisitosFaltantes { get; set; } = new();
}

public class SeccionValidada
{
    public string Nombre { get; set; }
    public bool Cubierta { get; set; }
    public string Evidencia { get; set; }
    public NivelConfianza Confianza { get; set; }
}

public enum NivelConfianza { Alta, Media, Baja }
```

En `ValidadorEIRService.cs` implementa un método `ValidarCobertura(string textoEIR, PEBContrato peb)` que compare usando string matching y palabras clave ISO 19650 para determinar qué secciones del PEB tienen respaldo en el EIR original.

En `PEBController.cs` añade endpoint `POST /api/peb/validar` que recibe el EIR y el PEB generado y devuelve un `ValidacionEIR`.

En `Home.razor` añade sección colapsable "Validación EIR ↔ PEB" con barra de progreso de cobertura y lista de requisitos faltantes en rojo.

---

## MEJORA 2 — Plantillas por tipo de proyecto

**Archivos a crear/modificar:**
- Crear: `PEB_Automatico.Api/Prompts/` (directorio)
- Crear: `PEB_Automatico.Api/Prompts/edificacion_residencial.txt`
- Crear: `PEB_Automatico.Api/Prompts/infraestructura.txt`
- Crear: `PEB_Automatico.Api/Prompts/hospital.txt`
- Crear: `PEB_Automatico.Api/Prompts/data_center.txt`
- Crear: `PEB_Automatico.Api/Prompts/base_iso19650.txt`
- Modificar: `PEB_Automatico.Shared/Models/PEBRequest.cs`
- Modificar: `PEB_Automatico.Api/Controllers/PEBController.cs`
- Modificar: `PEB_Automatico.Web/Pages/Home.razor`

**Implementación:**

Añade al modelo de request:
```csharp
public enum TipoProyecto
{
    EdificacionResidencial,
    Infraestructura,
    Hospital,
    DataCenter,
    General
}

public class PEBRequest
{
    public string TextoEIR { get; set; }
    public TipoProyecto TipoProyecto { get; set; } = TipoProyecto.General;
    public string ModeloIA { get; set; } = "phi3.5";
}
```

El controlador debe cargar el prompt base de `base_iso19650.txt` y concatenar el prompt específico del tipo de proyecto antes de enviarlo a Ollama.

En `Home.razor` añade un `<select>` con los tipos de proyecto antes del área de texto del EIR.

---

## MEJORA 3 — Historial y versionado de PEBs

**Archivos a crear/modificar:**
- Crear: `PEB_Automatico.Api/Services/HistorialPEBService.cs`
- Crear: `PEB_Automatico.Shared/Models/VersionPEB.cs`
- Crear: `PEB_Automatico.Web/Pages/Historial.razor`
- Modificar: `PEB_Automatico.Web/Layout/NavMenu.razor`

**Implementación:**

```csharp
public class VersionPEB
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime FechaGeneracion { get; set; } = DateTime.Now;
    public string CodigoRevision { get; set; } // P01, C01, A01
    public string Estado { get; set; } // Preliminar, Coordinacion, Aprobado
    public string Autor { get; set; }
    public string ModeloUsado { get; set; }
    public PEBContrato Contenido { get; set; }
    public string HashEIR { get; set; }
}
```

`HistorialPEBService` debe guardar versiones como archivos JSON en una carpeta `historial/` local, nombrados como `PEB_{timestamp}_{revision}.json`. Implementa `ObtenerTodos()`, `Guardar(VersionPEB)`, `EliminarPorId(string id)`.

La página `Historial.razor` muestra una tabla con todas las versiones, permite descargar cada una en JSON y eliminarlas.

---

## MEJORA 4 — Exportación a DOCX

**Archivos a crear/modificar:**
- Modificar: `PEB_Automatico.Api/PEB_Automatico.Api.csproj` — añadir `DocumentFormat.OpenXml`
- Crear: `PEB_Automatico.Api/Services/ExportadorDocxService.cs`
- Modificar: `PEB_Automatico.Api/Controllers/PEBController.cs`
- Modificar: `PEB_Automatico.Web/Pages/Home.razor`

**Implementación:**

Añadir al .csproj:
```xml
<PackageReference Include="DocumentFormat.OpenXml" Version="3.0.2" />
```

`ExportadorDocxService` debe generar un DOCX con:
- Portada con nombre del proyecto, cliente, fecha y código de revisión
- Tabla de contenidos automática
- Una sección por cada campo del `PEBContrato` con formato profesional
- Tabla de matriz de responsabilidades
- Tabla de hitos de entrega
- Pie de página con número de página y código ISO 19650-2

Añadir endpoint `GET /api/peb/exportar-docx/{id}` que devuelve el archivo como `application/vnd.openxmlformats-officedocument.wordprocessingml.document`.

En `Home.razor` añadir botón "Exportar DOCX" junto al botón "Exportar JSON".

---

## MEJORA 5 — Selector de modelo en la UI

**Archivos a modificar:**
- `PEB_Automatico.Web/Pages/Home.razor`
- `PEB_Automatico.Api/Controllers/PEBController.cs`

**Implementación:**

En `Home.razor` añadir un `<select>` con las opciones:

```
phi3.5     — Rápido (~1 min) · Recomendado para uso diario
mistral    — Alta calidad (~4 min) · Recomendado para entrega final
```

El modelo seleccionado se incluye en el body del request a la API. La API pasa el modelo seleccionado a Ollama en el campo `model` del payload.

---

## MEJORA 6 — Cola con SignalR para EIRs largos

**Archivos a crear/modificar:**
- Añadir paquete `Microsoft.AspNetCore.SignalR` a `PEB_Automatico.Api`
- Crear: `PEB_Automatico.Api/Hubs/PEBHub.cs`
- Crear: `PEB_Automatico.Api/Services/ColaPEBService.cs`
- Modificar: `PEB_Automatico.Api/Program.cs`
- Modificar: `PEB_Automatico.Web/Pages/Home.razor`
- Modificar: `PEB_Automatico.Web/Program.cs`

**Implementación:**

`PEBHub.cs`:
```csharp
public class PEBHub : Hub
{
    public async Task UnirseAJob(string jobId)
        => await Groups.AddToGroupAsync(Context.ConnectionId, jobId);
}
```

`ColaPEBService` recibe el request, genera un `jobId` (GUID), encola el trabajo en un `Channel<T>` y retorna el `jobId` inmediatamente. Un `BackgroundService` procesa la cola y notifica al cliente vía `IHubContext<PEBHub>` con eventos: `progreso`, `completado`, `error`.

En `Home.razor` usar `Microsoft.AspNetCore.SignalR.Client` para conectarse al hub. Mostrar barra de progreso con mensajes de estado mientras el PEB se genera. Al recibir `completado`, mostrar el resultado.

En `Program.cs` de la API:
```csharp
builder.Services.AddSignalR();
app.MapHub<PEBHub>("/hubs/peb");
```

---

## MEJORA 7 — System Prompt en archivo externo

**Archivos a crear/modificar:**
- Crear: `PEB_Automatico.Api/Prompts/base_iso19650.txt` (mover el contenido del system prompt hardcodeado)
- Modificar: `PEB_Automatico.Api/Controllers/PEBController.cs`
- Modificar: `PEB_Automatico.Api/PEB_Automatico.Api.csproj`

**Implementación:**

Marcar todos los archivos `.txt` de `Prompts/` como `Content` con `CopyToOutputDirectory = Always` en el .csproj.

En el controlador, cargar el prompt así:
```csharp
var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", $"{tipoProyecto}.txt");
var promptBase = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Prompts", "base_iso19650.txt"));
var promptEspecifico = File.Exists(promptPath) ? await File.ReadAllTextAsync(promptPath) : string.Empty;
var systemPrompt = $"{promptBase}\n\n{promptEspecifico}";
```

---

## MEJORA 8 — Caché por hash del EIR

**Archivos a modificar:**
- `PEB_Automatico.Api/Controllers/PEBController.cs`
- `PEB_Automatico.Api/Program.cs`

**Implementación:**

En `Program.cs`:
```csharp
builder.Services.AddMemoryCache();
```

En el controlador, antes de llamar a Ollama:
```csharp
var hashEIR = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.TextoEIR + request.ModeloIA)));
if (_cache.TryGetValue(hashEIR, out PEBContrato pebCacheado))
    return Ok(pebCacheado);
// ... llamada a Ollama ...
_cache.Set(hashEIR, pebGenerado, TimeSpan.FromHours(24));
```

---

## MEJORA 9 — Docker Compose

**Archivos a crear:**
- `docker-compose.yml`
- `PEB_Automatico.Api/Dockerfile`

**Implementación:**

`docker-compose.yml`:
```yaml
version: '3.8'
services:
  ollama:
    image: ollama/ollama
    ports:
      - "11434:11434"
    volumes:
      - ollama_data:/root/.ollama
    deploy:
      resources:
        reservations:
          devices:
            - capabilities: [gpu]

  api:
    build:
      context: .
      dockerfile: PEB_Automatico.Api/Dockerfile
    ports:
      - "7071:8080"
    environment:
      - OllamaUrl=http://ollama:11434
    depends_on:
      - ollama

volumes:
  ollama_data:
```

---

## MEJORA 10 — EIRs de ejemplo

**Archivos a crear:**
- `ejemplos/EIR_ejemplo_vivienda.txt`
- `ejemplos/EIR_ejemplo_infraestructura.txt`
- `ejemplos/EIR_ejemplo_hospital.txt`

**Implementación:**

Cada archivo debe contener un EIR realista de ~500 palabras con las secciones típicas de ISO 19650-2: propósito, usos BIM requeridos, entregables, software, formatos de intercambio (IFC 2x3/4), niveles de información (LOD/LOI), requisitos de CDE, hitos, responsables, criterios de aceptación y requisitos de seguridad de datos.

Los EIRs de ejemplo deben incluir vocabulario técnico BIM real (Revit, Navisworks, BIM 360, IFC, COBie, Uniclass 2015, NBS Chorus) para que sirvan como prueba de calidad del modelo.

En `Home.razor` añadir un botón "Cargar EIR de ejemplo" con un dropdown que permita cargar cualquiera de los ejemplos directamente en el textarea.

---

## MEJORA 11 — Indicador de confianza por sección

**Archivos a modificar:**
- `PEB_Automatico.Shared/Models/PEBContrato.cs`
- `PEB_Automatico.Api/Controllers/PEBController.cs` (ajustar system prompt)
- `PEB_Automatico.Web/Pages/Home.razor`

**Implementación:**

Añadir a cada sección del PEBContrato un campo:
```csharp
public NivelConfianza Confianza { get; set; }
public string MotivoConfianza { get; set; }
```

El system prompt debe instruir al modelo para que incluya `"confianza": "Alta|Media|Baja"` y `"motivoConfianza": "..."` en cada sección del JSON, indicando si el dato fue extraído directamente del EIR (Alta), inferido del contexto (Media) o generado por defecto ante falta de información (Baja).

En `Home.razor`, cada sección del acordeón debe mostrar un badge de color: verde (Alta), amarillo (Media), rojo (Baja).

---

## MEJORA 12 — Separar documentación por audiencia

**Archivos a crear/modificar:**
- Renombrar `INSTRUCCIONES.md` a `docs/MANUAL_COORDINADOR_BIM.md`
- Crear: `docs/MANUAL_DESARROLLADOR.md`
- Crear: `docs/ARQUITECTURA.md`
- Modificar: `README.md` — apuntar a los tres documentos

**Contenido de cada documento:**

`MANUAL_COORDINADOR_BIM.md` — Cómo pegar el EIR, qué revisar en el PEB generado, qué significan los indicadores de confianza, cómo exportar a DOCX, cómo usar el historial de versiones, glosario BIM.

`MANUAL_DESARROLLADOR.md` — Cómo añadir nuevos tipos de proyecto, cómo editar los prompts en `Prompts/`, cómo cambiar de modelo IA, cómo configurar Docker Compose, cómo extender el plugin de Revit.

`ARQUITECTURA.md` — Diagrama ASCII actualizado con todos los componentes nuevos (SignalR Hub, Cola, Caché, Servicio DOCX), descripción de flujos de datos, decisiones de diseño.

---

## INSTRUCCIONES PARA EL PR

1. Crea una rama llamada `feature/mejoras-completas-v2`
2. Aplica todas las mejoras del 1 al 12 en commits separados, uno por mejora, con el mensaje: `feat(mejora-N): descripcion breve`
3. Los tests existentes no deben romperse
4. Añade al menos un test unitario por cada servicio nuevo creado
5. El PR debe compilar correctamente con `dotnet build` antes de enviarse
6. Actualiza `README.md` con la nueva arquitectura y los nuevos requisitos

---

## FEW-SHOT EXAMPLES PARA LOS PROMPTS DE IA

Incluye estos ejemplos en el archivo `Prompts/base_iso19650.txt` para mejorar la calidad de salida:

### Ejemplo de entrada (EIR fragmento):
```
Project: Residential Tower Block A - 24 units
Client: Constructora Mediterraneo S.A.
BIM Uses Required: Design Coordination, Clash Detection, Quantity Takeoff
Software: Revit 2024, Navisworks Manage, BIM 360
Information Level: LOD 350 at tender, LOD 400 at construction
CDE: BIM 360 Docs - project code MED-2024-001
Deliverables: IFC 2x3 coordination model monthly, COBie data at practical completion
```

### Ejemplo de salida JSON esperada:
```json
{
  "informacionProyecto": {
    "nombre": "Residential Tower Block A",
    "cliente": "Constructora Mediterraneo S.A.",
    "descripcion": "Bloque residencial de 24 unidades",
    "confianza": "Alta",
    "motivoConfianza": "Datos extraídos directamente del EIR"
  },
  "usoBIM": {
    "usos": ["Coordinación de Diseño", "Detección de Interferencias", "Mediciones"],
    "confianza": "Alta",
    "motivoConfianza": "BIM Uses listados explícitamente en EIR"
  },
  "software": {
    "modelado": "Autodesk Revit 2024",
    "coordinacion": "Navisworks Manage",
    "cde": "BIM 360 Docs",
    "formatoIntercambio": "IFC 2x3",
    "confianza": "Alta",
    "motivoConfianza": "Software stack especificado en EIR"
  },
  "nivelInformacion": {
    "lod": "LOD 350 licitación / LOD 400 construcción",
    "confianza": "Alta",
    "motivoConfianza": "LOD especificado con hitos en EIR"
  }
}
```




========================================================================================================
ACTUALMENTE YA TENGO INSTALADO LOS DOS MODELOS MENCIONADOS LINEAS ABAJO, ES SOLO PARA MOSTRAR EL CONTEXTO GENERAL PERO SOLO ESTAN INSTALADOS.
========================================================================================================


# INSTRUCTIVO — Instalar y Usar Phi-3.5 y Mistral en tu Laptop
## Dell Inspiron i5577 · GTX 1050 4GB · i7-7700HQ · 16GB RAM · 512GB SSD

---

## ¿Qué vas a tener al final?

Dos modelos de IA corriendo 100% local en tu laptop:

| Modelo | Uso | Tiempo por PEB | GPU usada |
|--------|-----|---------------|-----------|
| `phi3.5` | Uso diario, demos, pruebas | 45 – 90 segundos | ✅ Parcial (GTX 1050) |
| `mistral` | Entrega final, mayor calidad | 3 – 6 minutos | ⚠️ CPU (muy poca VRAM) |

---

## PASO 1 — Instalar Ollama

1. Ve a https://ollama.com/download
2. Descarga el instalador para **Windows**
3. Ejecuta el instalador, acepta todo por defecto
4. Al terminar, Ollama se ejecuta en segundo plano automáticamente
5. Verifica que funciona abriendo tu navegador en: http://localhost:11434

   Debes ver el texto: `Ollama is running`

Si no aparece, abre una terminal y escribe:
```
ollama serve
```
Déjala abierta en segundo plano.

---

## PASO 2 — Descargar los modelos

Abre una terminal (CMD o PowerShell) y ejecuta estos comandos **uno a la vez**.

### Modelo 1: Phi-3.5 Mini (tu modelo principal)
```
ollama pull phi3.5
```
- Tamaño de descarga: ~2.2 GB
- Tiempo estimado: 5-15 min según conexión
- Espera a que diga `success`

### Modelo 2: Mistral 7B (tu modelo de calidad)
```
ollama pull mistral
```
- Tamaño de descarga: ~4.1 GB
- Tiempo estimado: 10-25 min según conexión
- Espera a que diga `success`

---

## PASO 3 — Verificar que los modelos están instalados

```
ollama list
```

Debes ver algo así:
```
NAME            ID              SIZE    MODIFIED
phi3.5:latest   ...             2.2 GB  hace 1 minuto
mistral:latest  ...             4.1 GB  hace 2 minutos
```

Si aparecen los dos, todo está listo.

---

## PASO 4 — Prueba rápida de cada modelo

### Probar Phi-3.5 (debe responder en menos de 2 minutos):
```
ollama run phi3.5 "Explica en una frase qué es un BEP según ISO 19650"
```

### Probar Mistral (puede tardar hasta 5 minutos la primera vez):
```
ollama run mistral "Explica en una frase qué es un BEP según ISO 19650"
```

Si ambos responden, los modelos funcionan correctamente.

---

## PASO 5 — Configurar el proyecto PEB_Automatico

### Actualizar appsettings.json de la API

Abre `PEB_Automatico.Api/appsettings.json` y añade:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "ModeloPrimario": "phi3.5",
    "ModeloSecundario": "mistral",
    "NumGPU": 20,
    "NumThread": 8,
    "ContextoMaxTokens": 4096
  }
}
```

### Explicación de los parámetros:

- `NumGPU: 20` — Le dice a Ollama que intente poner 20 capas del modelo en tu GTX 1050. Esto acelera Phi-3.5 significativamente. Para Mistral (7B), la mayoría igualmente irá a CPU dado tu límite de VRAM.
- `NumThread: 8` — Usa los 8 hilos de tu i7-7700HQ para procesar las capas en CPU
- `ContextoMaxTokens: 4096` — Limita el contexto para no agotar la RAM con EIRs muy largos

---

## PASO 6 — Ajustar la llamada a Ollama en el código

En `PEB_Automatico.Api/Controllers/PEBController.cs`, la llamada a Ollama debe verse así:

```csharp
var ollamaRequest = new
{
    model = request.ModeloIA, // "phi3.5" o "mistral"
    prompt = $"{systemPrompt}\n\nEIR:\n{request.TextoEIR}",
    stream = false,
    options = new
    {
        num_gpu = 20,        // capas en GTX 1050
        num_thread = 8,      // hilos CPU i7-7700HQ
        num_ctx = 4096,      // ventana de contexto
        temperature = 0.2,   // bajo para más consistencia en JSON
        top_p = 0.9
    }
};
```

> **Importante:** `temperature = 0.2` es clave. Un valor bajo hace que el modelo
> sea más determinista y produzca JSON más limpio y consistente.
> No lo subas por encima de 0.4 para esta tarea.

---

## PASO 7 — Preparar tu laptop antes de generar un PEB

Cada vez que vayas a usar la aplicación, haz esto primero para maximizar el rendimiento:

### Liberar memoria y VRAM (30 segundos de preparación)

1. Cierra **Google Chrome** o Edge completamente
2. Cierra **Autodesk Revit** si está abierto
3. Cierra **Microsoft Teams** y **OneDrive** si están en la barra del sistema
4. Si tienes el **Administrador de tareas** abierto, verifica que la RAM disponible sea al menos 8 GB

### Verificar que Ollama sigue corriendo:
Abre http://localhost:11434 — debe decir `Ollama is running`

Si no está corriendo, abre una terminal y ejecuta:
```
ollama serve
```

---

## PASO 8 — Cómo elegir el modelo correcto según la situación

### Usa `phi3.5` cuando:
- Estás probando o desarrollando
- Quieres resultados en menos de 2 minutos
- El EIR es corto (menos de 500 palabras)
- Estás haciendo una demo a un cliente
- Es la primera pasada para revisar la estructura

### Usa `mistral` cuando:
- El PEB es para entregar al cliente
- El EIR es complejo o largo (más de 800 palabras)
- Necesitas mayor precisión en la matriz de responsabilidades
- Tienes tiempo (genera el PEB antes de una reunión, no durante)
- Quieres comparar la salida de ambos modelos

---

## PASO 9 — Gestionar los modelos (comandos útiles)

### Ver modelos instalados:
```
ollama list
```

### Eliminar un modelo (liberar espacio en SSD):
```
ollama rm phi3.5
ollama rm mistral
```

### Actualizar un modelo a la versión más reciente:
```
ollama pull phi3.5
ollama pull mistral
```
(Si ya lo tienes, solo descarga los cambios nuevos)

### Ver cuántos recursos usa Ollama ahora mismo:
```
ollama ps
```

### Detener todos los modelos cargados en memoria:
```
ollama stop phi3.5
ollama stop mistral
```
Útil si necesitas liberar RAM/VRAM para otra tarea.

---

## PASO 10 — Solución de problemas comunes

### ❌ "connection refused" al llamar a Ollama desde la API
**Solución:** Ollama no está corriendo. Abre terminal y ejecuta `ollama serve`

### ❌ La respuesta tarda más de 10 minutos
**Solución:** Cierra Chrome y Teams para liberar RAM. Si el problema persiste, reduce `num_ctx` a 2048.

### ❌ El JSON que devuelve el modelo está malformado
**Solución:** Phi-3.5 a veces incluye texto antes o después del JSON. El controlador ya debe limpiar esto. Si no lo hace, asegúrate de tener en el PEBController la lógica de extracción de JSON entre llaves `{...}`.

### ❌ Error "out of memory" o la laptop se congela
**Solución:** El modelo no cabe en memoria. Reduce `num_gpu` a 10 o a 0 para forzar solo CPU. También cierra todas las aplicaciones no esenciales antes de generar el PEB.

### ❌ Mistral responde pero la calidad es mala
**Solución:** El system prompt con few-shot examples es clave. Asegúrate de que el archivo `Prompts/base_iso19650.txt` esté incluido en el build y se cargue correctamente.

### ❌ "model not found"
**Solución:** El modelo no está descargado. Ejecuta `ollama pull phi3.5` o `ollama pull mistral` según corresponda.

---

## Resumen de espacio en SSD utilizado

| Elemento | Espacio |
|----------|---------|
| Ollama (instalación) | ~500 MB |
| Modelo phi3.5 | ~2.2 GB |
| Modelo mistral | ~4.1 GB |
| **Total** | **~6.8 GB** |

Tu SSD de 512 GB tiene espacio de sobra. Los modelos se guardan en `C:\Users\TuUsuario\.ollama\models\`

---

## Estado final esperado

Cuando todo esté configurado correctamente, al abrir la aplicación PEB_Automatico deberías ver en la UI un selector de modelo con dos opciones:

```
⚡ Phi-3.5 Mini   — Rápido · Uso diario     (≈1 min)
🎯 Mistral 7B     — Alta calidad · Entrega   (≈4 min)
```

Ambos generando PEBs conformes a ISO 19650-2 directamente en tu laptop,
sin enviar ningún dato a internet.



========================================================================================================================
========================================================================================================================
EIR_ejemplo_vivienda
========================================================================================================================

================================================================================
EXCHANGE INFORMATION REQUIREMENTS (EIR)
PROYECTO: EDIFICIO RESIDENCIAL LAS COLINAS — BLOQUE A y B
REFERENCIA: EIR-RES-2024-001 | REVISIÓN: P02 | FECHA: 15/03/2024
CLIENTE: PROMOTORA MEDITERRÁNEO S.A.
================================================================================

1. INFORMACIÓN GENERAL DEL PROYECTO
------------------------------------
Nombre del proyecto   : Edificio Residencial Las Colinas — Bloques A y B
Promotor / Cliente    : Promotora Mediterráneo S.A.
Dirección obra        : Calle Sierra Nevada 45, 28034 Madrid, España
Tipología             : Edificación residencial plurifamiliar
Superficie total      : 8.400 m² construidos (4.200 m² por bloque)
Número de viviendas   : 48 unidades (24 por bloque), 2 plantas de sótano
Presupuesto estimado  : 6.200.000 EUR
Fecha inicio obra     : 01/09/2024
Fecha entrega prevista: 30/06/2026
Código CDE del proyecto: MED-RES-2024-LCO

--------------------------------------------------------------------------------

2. PROPÓSITO Y USOS BIM REQUERIDOS
------------------------------------
El cliente requiere la implementación de BIM con los siguientes usos obligatorios:

2.1 USOS OBLIGATORIOS
  - Coordinación de diseño multidisciplinar (arquitectura, estructura, MEP)
  - Detección y resolución de interferencias (clash detection)
  - Mediciones y presupuesto (quantity takeoff) para control de costes
  - Planificación 4D vinculada al programa de obra
  - Gestión de activos para comunidad de propietarios (Asset Management)

2.2 USOS DESEABLES (si los recursos lo permiten)
  - Simulación energética basada en modelo BIM (IDA ICE o EnergyPlus)
  - Visualización y renders para marketing y ventas
  - Fabricación digital de elementos prefabricados de fachada

--------------------------------------------------------------------------------

3. ENTREGABLES BIM Y FORMATOS DE INTERCAMBIO
---------------------------------------------
3.1 MODELOS REQUERIDOS
  - Modelo arquitectónico (ARQ): Autodesk Revit 2024 (.rvt)
  - Modelo estructural (EST): Autodesk Revit 2024 (.rvt) o Tekla Structures
  - Modelo MEP instalaciones (MEP): Autodesk Revit 2024 (.rvt)
  - Modelo federado de coordinación: Autodesk Navisworks Manage (.nwf)

3.2 FORMATOS DE INTERCAMBIO OBLIGATORIOS
  - IFC 2x3 para coordinación entre disciplinas
  - IFC 4 para entrega final al cliente y gestión de activos
  - COBie (UK formato .xlsx) en entrega final para O&M
  - PDF para documentación contractual y aprobaciones

3.3 NOMENCLATURA DE ARCHIVOS
  Formato obligatorio: [Cliente]-[Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Rev]
  Ejemplo: MED-LCO-ARQ-MOD-BLOQ_A-C01.rvt

--------------------------------------------------------------------------------

4. NIVELES DE INFORMACIÓN REQUERIDOS (LOD / LOI)
-------------------------------------------------
  Fase diseño básico      : LOD 200 — Elementos con geometría aproximada
  Fase licitación         : LOD 350 — Elementos con conexiones e interfaces
  Fase construcción       : LOD 400 — Elementos con geometría de fabricación
  Entrega final (as-built): LOD 500 — Elementos verificados en obra con datos O&M

Parámetros LOI mínimos requeridos en entrega final:
  - Fabricante, modelo comercial, número de serie (equipos MEP)
  - Fecha de instalación y garantía
  - Programa de mantenimiento preventivo
  - Clasificación Uniclass 2015 obligatoria en todos los elementos

--------------------------------------------------------------------------------

5. COMMON DATA ENVIRONMENT (CDE)
----------------------------------
Plataforma CDE        : Autodesk BIM 360 Docs
Código de proyecto    : MED-RES-2024-LCO
Administrador CDE     : BIM Manager designado por contratista principal
Acceso cliente        : Solo lectura en carpetas de entregables aprobados

Estados de publicación obligatorios (según ISO 19650-2):
  - Work In Progress (WIP): Solo acceso del autor
  - Shared: Disponible para revisión interna del equipo
  - Published: Aprobado para uso por otras disciplinas
  - Archived: Versión supersedida, solo consulta

Ciclo de publicación de modelos coordinados: mensual (día 1 de cada mes)

--------------------------------------------------------------------------------

6. RESPONSABILIDADES BIM
--------------------------
El contratista principal deberá designar y documentar en el PEB los siguientes roles:

  - BIM Manager (BM): Responsable global de la estrategia BIM del proyecto.
    Punto de contacto con el cliente para todo lo relativo a BIM.
  - BIM Coordinator (BC): Coordinación técnica entre disciplinas. Gestión
    del CDE. Ejecución de clash detection mensual.
  - BIM Modeler ARQ: Modelado y mantenimiento del modelo arquitectónico.
  - BIM Modeler EST: Modelado y mantenimiento del modelo estructural.
  - BIM Modeler MEP: Modelado y mantenimiento del modelo de instalaciones.

El cliente (Promotora Mediterráneo) designará un BIM Information Manager
como punto de recepción y validación de entregables.

--------------------------------------------------------------------------------

7. HITOS DE ENTREGA BIM
-------------------------
  Hito 1 | 30/09/2024 | Modelos LOD 200 disciplinas ARQ y EST para revisión cliente
  Hito 2 | 15/12/2024 | Modelos LOD 300 federados + primer informe clash detection
  Hito 3 | 28/02/2025 | Modelos LOD 350 para licitación + planificación 4D
  Hito 4 | 30/06/2025 | Modelos LOD 400 disciplinas para inicio de obra
  Hito 5 | 15/05/2026 | Modelos as-built LOD 500 + COBie para entrega a comunidad

--------------------------------------------------------------------------------

8. ESTÁNDARES Y CLASIFICACIÓN
------------------------------
  - ISO 19650-1 e ISO 19650-2: Obligatorio en todos los procesos
  - UNE-EN ISO 19650-2: Adaptación española aplicable
  - Uniclass 2015: Clasificación de todos los elementos del modelo
  - NBS Chorus: Especificaciones técnicas vinculadas al modelo
  - buildingSMART IFC: Implementación certificada requerida

--------------------------------------------------------------------------------

9. CRITERIOS DE ACEPTACIÓN
----------------------------
El cliente rechazará entregables que incumplan alguno de los siguientes criterios:

  - Modelos con más de 50 interferencias duras (hard clashes) no resueltas
  - Archivos IFC que no superen validación en Solibri Model Checker
  - Elementos sin clasificación Uniclass 2015
  - Nomenclatura de archivos que no siga el estándar definido en sección 3.3
  - Modelos publicados fuera de los plazos indicados sin justificación escrita

--------------------------------------------------------------------------------

10. SEGURIDAD Y PRIVACIDAD DE LA INFORMACIÓN
----------------------------------------------
  - Toda la información del proyecto es CONFIDENCIAL
  - Prohibida la publicación o compartición externa sin autorización escrita
  - Los modelos no deben contener datos personales de compradores de viviendas
  - Retención de datos: 10 años tras entrega de obra según normativa española

================================================================================
FIN DEL DOCUMENTO — EIR-RES-2024-001 — Rev P02
================================================================================




========================================================================================================================
EIR_ejemplo_infraestructura
========================================================================================================================

================================================================================
EXCHANGE INFORMATION REQUIREMENTS (EIR)
PROYECTO: AMPLIACIÓN VIAL CORREDOR NORTE — TRAMO 3 (KM 14+200 A KM 22+800)
REFERENCIA: EIR-INF-2024-003 | REVISIÓN: C01 | FECHA: 10/04/2024
CLIENTE: MINISTERIO DE TRANSPORTES — DIRECCIÓN GENERAL DE CARRETERAS
================================================================================

1. INFORMACIÓN GENERAL DEL PROYECTO
------------------------------------
Nombre del proyecto   : Ampliación Vial Corredor Norte — Tramo 3
Organismo contratante : Ministerio de Transportes, Movilidad y Agenda Urbana
Unidad gestora        : Dirección General de Carreteras — Demarcación Centro
Ubicación             : Comunidad de Madrid — KM 14+200 a KM 22+800 (N-320A)
Longitud del tramo    : 8,6 km
Tipología de obra     : Infraestructura vial — ampliación a doble calzada
Presupuesto base lic. : 48.700.000 EUR (IVA incluido)
Plazo de ejecución    : 36 meses desde acta de replanteo
Código expediente     : MITT-DGC-CN-T3-2024

--------------------------------------------------------------------------------

2. PROPÓSITO Y CONTEXTO BIM
-----------------------------
El Ministerio exige el uso de metodología BIM conforme a lo establecido en
la Orden Circular 40/2019 del Ministerio de Fomento y a la ISO 19650-2.
Este EIR define los requisitos mínimos de información que el contratista
adjudicatario deberá satisfacer en su BEP/PEB durante toda la vida del contrato.

Objetivo principal del BIM en este proyecto:
  - Mejorar la coordinación entre los modelos de carretera, drenaje,
    estructuras, señalización y servicios afectados
  - Generar información digital reutilizable para mantenimiento futuro
  - Reducir incidencias en obra mediante detección temprana de interferencias
    con servicios existentes (gas, fibra óptica, red eléctrica)

--------------------------------------------------------------------------------

3. USOS BIM REQUERIDOS
------------------------
OBLIGATORIOS:
  [U01] Topografía y replanteo digital — modelo de terreno existente (DTM)
  [U02] Diseño geométrico 3D de trazado (alineaciones, perfiles, secciones)
  [U03] Coordinación de diseño multidisciplinar (carretera, drenaje, estructuras)
  [U04] Detección de interferencias con servicios existentes enterrados
  [U05] Mediciones automatizadas desde modelo (movimiento de tierras, firmes)
  [U06] Planificación 4D de fases constructivas y desviaciones de tráfico
  [U07] Modelo as-built para transferencia a sistema de gestión de carreteras

DESEABLES:
  [U08] Simulación de tráfico basada en geometría 3D del corredor
  [U09] Análisis de visibilidad y seguridad vial
  [U10] Generación automática de planos de replanteo desde modelo

--------------------------------------------------------------------------------

4. SOFTWARE Y FORMATOS
------------------------
4.1 SOFTWARE AUTORIZADO PARA MODELADO
  - Autodesk Civil 3D 2024 (trazado, plataforma, drenaje)
  - Autodesk Revit 2024 (estructuras: pasos inferiores, muros)
  - Bentley OpenRoads Designer (alternativa aceptada para trazado)
  - Autodesk Navisworks Manage (federación y clash detection)
  - InfraWorks 2024 (visualización y planificación 4D)

4.2 FORMATOS DE INTERCAMBIO
  - LandXML 1.2: Intercambio de geometría de trazado y DTM
  - IFC 4x1 (IFC Alignment): Modelos de infraestructura lineal
  - IFC 2x3: Modelos de estructuras para coordinación
  - Shapefile / GeoJSON: Capas GIS de interferencias y servicios
  - PDF/A: Documentación técnica de entrega oficial

4.3 SISTEMA DE REFERENCIA
  - Proyección: ETRS89 UTM Zona 30N (EPSG:25830)
  - Altimetría: Nivel medio del mar Alicante (NMMA)
  - Precisión mínima DTM: Malla 0,5m x 0,5m con tolerancia ±5cm

--------------------------------------------------------------------------------

5. NIVELES DE INFORMACIÓN (LOD/LOI)
-------------------------------------
  Proyecto básico        : LOD 300 — Geometría definida, sin detalles constructivos
  Proyecto de construcción: LOD 350 — Todos los elementos con dimensiones reales
  Fase ejecución obra    : LOD 400 — Elementos con datos de fabricación/instalación
  Recepción provisional  : LOD 500 — As-built verificado topográficamente

Parámetros LOI específicos requeridos:
  Firmes y pavimentos  : Tipo de mezcla, espesor, CBR base, fecha ejecución
  Obras de drenaje     : Diámetro, material, pendiente, coordenadas de pozos
  Estructuras (OD/OP)  : Número de vigas, luz, canto, fecha hormigonado, resistencia
  Señalización vertical: Código señal, reflectancia, fecha instalación, proveedor
  Servicios afectados  : Tipo, titular, coordenadas trazado, profundidad

--------------------------------------------------------------------------------

6. COMMON DATA ENVIRONMENT (CDE)
----------------------------------
Plataforma CDE         : Autodesk BIM 360 Docs (contratada por el Ministerio)
Código de acceso       : Será facilitado en acta de inicio de obra
Estructura de carpetas : Según Manual de Gestión Documental DGC (adjunto al pliego)

Estados de revisión obligatorios:
  S0 — Work In Progress (WIP): Trabajo en curso del equipo redactor
  S1 — Shared for Coordination: Compartido para coordinación interna
  S2 — Shared for Information: Compartido para información al cliente
  S3 — Shared for Approval: Enviado para aprobación formal
  S4 — Published: Aprobado y publicado
  S5 — Archived: Versión superada

Frecuencia de publicación de modelos:
  - Durante diseño: cada 30 días naturales
  - Durante obra: cada 15 días naturales (coincidiendo con certificaciones)

--------------------------------------------------------------------------------

7. RESPONSABILIDADES Y ORGANIZACIÓN BIM
-----------------------------------------
El contratista designará en el PEB los siguientes roles con nombre y contacto:

  BIM Manager (contratista)    : Interlocutor único con la DGC para BIM
  BIM Coordinator (carretera)  : Coordinación modelo vial y topografía
  BIM Coordinator (estructuras): Coordinación modelos de OD/OP y muros
  BIM Modeler Civil 3D         : Modelado de trazado, plataforma y drenaje
  BIM Modeler Revit            : Modelado de estructuras

La DGC designará un BIM Information Manager como receptor y validador
de todos los entregables BIM del contrato.

--------------------------------------------------------------------------------

8. HITOS DE ENTREGA BIM
-------------------------
  Hito M0 | +30 días  | BEP/PEB preliminar para aprobación DGC
  Hito M1 | +90 días  | DTM levantamiento topo + modelo carretera LOD 200
  Hito M2 | +180 días | Modelos LOD 300 todas las disciplinas + informe clash
  Hito M3 | +270 días | Modelos LOD 350 proyecto construcción completo
  Hito M4 | mensual   | Actualización modelos as-built durante fase obra
  Hito M5 | Recepción | Modelo LOD 500 as-built + entrega GIS actualizado

--------------------------------------------------------------------------------

9. REQUISITOS DE COORDINACIÓN CON SERVICIOS EXISTENTES
--------------------------------------------------------
El contratista debe obtener y modelar en BIM la información de las siguientes
compañías de servicios para detección de interferencias:

  - Red Gas Natural (Naturgy): trazado de gasoducto DN500 alta presión
  - Red eléctrica alta tensión (REE): línea 220kV soterrada
  - Infraestructura fibra óptica (Telefónica): ductos existentes
  - Red de abastecimiento EMTMESA: colector Ø800mm paralelo al trazado

Tolerancia mínima aceptada en modelos de servicios existentes: ±25cm.
Interferencias con separación libre menor de 1,0m deben reportarse
como hard clashes en informe mensual a la DGC.

--------------------------------------------------------------------------------

10. CRITERIOS DE ACEPTACIÓN Y PENALIZACIONES
---------------------------------------------
El incumplimiento de los siguientes criterios podrá dar lugar a penalización
económica según lo establecido en el Pliego de Cláusulas Administrativas:

  - Retraso en publicación del BEP inicial (>15 días): 0,05% del presupuesto/día
  - Modelos que no superen validación IFC en Solibri: rechazo hasta corrección
  - Ausencia de actualización mensual de modelos as-built: retención certificación
  - DTM con precisión inferior a la especificada: repetición del levantamiento

================================================================================
FIN DEL DOCUMENTO — EIR-INF-2024-003 — Rev C01
================================================================================





========================================================================================================================
EIR_ejemplo_hospital
========================================================================================================================

================================================================================
EXCHANGE INFORMATION REQUIREMENTS (EIR)
PROYECTO: NUEVO HOSPITAL COMARCAL VALL VERDA — FASE 1 (BLOQUE ASISTENCIAL)
REFERENCIA: EIR-HSP-2024-007 | REVISIÓN: C02 | FECHA: 22/05/2024
CLIENTE: SERVEI CATALÀ DE LA SALUT (CATSALUT) — GENERALITAT DE CATALUNYA
================================================================================

1. INFORMACIÓN GENERAL DEL PROYECTO
------------------------------------
Nombre del proyecto   : Nou Hospital Comarcal Vall Verda — Fase 1
Organismo promotor    : Servei Català de la Salut (CatSalut)
Entidad gestora       : Institut Català de la Salut (ICS)
Ubicación             : Avinguda de la Salut s/n, 08500 Vic, Barcelona
Tipología             : Hospital de tercer nivel — 320 camas
Superficie construida : 42.000 m² (Fase 1 bloque asistencial + urgencias)
Presupuesto Fase 1    : 87.400.000 EUR
Plazo de ejecución    : 48 meses
Inicio estimado obras : 01/02/2025
Apertura prevista     : 01/02/2029
Código de proyecto    : ICS-HSP-VALLV-F1-2024

--------------------------------------------------------------------------------

2. ALCANCE Y CONTEXTO BIM
---------------------------
Este EIR establece los requisitos de información para la metodología BIM
aplicable a la Fase 1 del Hospital Comarcal Vall Verda. La complejidad de
las instalaciones hospitalarias (gases medicinales, HVAC de sala limpia,
sistemas de automatización BMS, red de datos clínicos) hace obligatorio
el uso de BIM para garantizar la coordinación y la operación futura.

El modelo BIM será la fuente de verdad para:
  a) Coordinación de diseño durante proyecto y obra
  b) Commissioning de instalaciones críticas
  c) Alimentación del sistema GMAO (Gestión de Mantenimiento Asistido por Ordenador)
     de ICS para toda la vida útil del edificio (50 años estimados)

--------------------------------------------------------------------------------

3. USOS BIM REQUERIDOS
------------------------
CRÍTICOS (incumplimiento = rechazo del contrato de obra):
  [C01] Coordinación multidisciplinar ARQ + EST + MEP + instalaciones especiales
  [C02] Clash detection semanal durante fase de diseño y quincenal en obra
  [C03] Quantity takeoff para control económico mensual
  [C04] Planificación 4D fases constructivas (obra viva + áreas operativas)
  [C05] Modelo as-built completo para transferencia a GMAO del ICS
  [C06] Simulación de flujos de trabajo clínico (patient flow) en áreas críticas

IMPORTANTES (incumplimiento = penalización económica):
  [I01] Modelado LOI completo para inventario de activos hospitalarios
  [I02] Integración con sistema BMS (Johnson Controls Metasys)
  [I03] Modelo de evacuación y seguridad contra incendios

DESEABLES:
  [D01] Simulación CFD de HVAC en quirófanos y UCI
  [D02] Realidad aumentada para formación del personal técnico de mantenimiento
  [D03] Digital Twin conectado a sensores IoT del edificio en fase operativa

--------------------------------------------------------------------------------

4. DISCIPLINAS Y SOFTWARE REQUERIDO
-------------------------------------
4.1 MODELOS POR DISCIPLINA
  Arquitectura (ARQ)        : Autodesk Revit 2024 — obligatorio
  Estructura (EST)          : Autodesk Revit 2024 o Tekla Structures 2024
  Mecánica HVAC (MEC)       : Autodesk Revit MEP 2024 — obligatorio
  Electricidad BT/MT (ELE)  : Autodesk Revit MEP 2024 — obligatorio
  Fontanería y saneamiento   : Autodesk Revit MEP 2024 — obligatorio
  Gases medicinales (GAS)   : Autodesk Revit MEP 2024 — obligatorio
  Voz y datos / BMS (TEC)   : Autodesk Revit MEP 2024 recomendado
  Equipamiento médico (EQP) : Autodesk Revit 2024 — obligatorio desde LOD 300

4.2 HERRAMIENTAS DE COORDINACIÓN
  Federación y clash detection : Autodesk Navisworks Manage 2024
  Revisión y validación        : Solibri Model Checker (licencia ICS)
  Visualización 4D             : Autodesk InfraWorks o Synchro Pro
  Gestión documental CDE       : Autodesk BIM 360 Docs (licencia CatSalut)

4.3 FORMATOS DE INTERCAMBIO
  IFC 2x3 : Coordinación entre disciplinas durante diseño y obra
  IFC 4   : Entrega final as-built para integración con GMAO
  COBie 2.4 (formato .xlsx): Datos de activos para GMAO — OBLIGATORIO entrega final
  BCF 2.1 : Gestión de incidencias y comentarios entre disciplinas
  PDF/A-3 : Documentación contractual y certificados

--------------------------------------------------------------------------------

5. NIVELES DE INFORMACIÓN (LOD / LOI)
---------------------------------------
El hospital exige niveles de información más detallados que proyectos
convencionales debido a los requerimientos del GMAO:

  Anteproyecto           : LOD 200
  Proyecto básico        : LOD 300
  Proyecto ejecución     : LOD 350
  Para fabricación       : LOD 400 (instalaciones críticas)
  As-built / O&M         : LOD 500 — TODOS los sistemas

Parámetros LOI mínimos para COBie (entrega final obligatoria):
  Equipos HVAC           : Fabricante, modelo, nº serie, potencia, caudal,
                           filtros requeridos, acceso mantenimiento, garantía
  Gases medicinales      : Tipo de gas, presión nominal, trazado completo,
                           válvulas de sectorización con coordenadas exactas
  Grupos electrógenos    : Potencia, combustible, autonomía, banco de baterías
  Ascensores/montacamillas: Fabricante, capacidad, nº inspección, empresa mant.
  Equipamiento médico fijo: Código CMDB ICS, tipo de anclaje, conexiones MEP

Clasificación obligatoria: Uniclass 2015 — todos los elementos sin excepción
Codificación de espacios  : Código de zona clínica ICS (facilitado por ICS)

--------------------------------------------------------------------------------

6. COMMON DATA ENVIRONMENT (CDE)
----------------------------------
Plataforma              : Autodesk BIM 360 Docs
Administrador CDE       : ICS Tecnologia — contacto: bim@ics.gencat.cat
Código proyecto BIM 360 : ICS-VALLV-F1-2024
Estructura de carpetas  : Según Manual CDE ICS versión 3.1 (adjunto al pliego)

Estados de publicación (nomenclatura ICS):
  WIP  — Work In Progress: Trabajo en curso, sin acceso externo
  SHR  — Shared: Para revisión interna del equipo BIM
  REV  — For Review: Enviado a ICS/CatSalut para revisión formal
  APP  — Approved: Aprobado por ICS, disponible para todas las disciplinas
  ARC  — Archived: Versión supersedida

Ciclo de publicación:
  Fase diseño     : Modelos completos por disciplina cada 21 días naturales
  Fase obra       : Modelo federado actualizado cada 14 días naturales
  Modelo as-built : Actualización continua, entrega final 30 días post-recepción

--------------------------------------------------------------------------------

7. ORGANIZACIÓN BIM Y RESPONSABILIDADES
-----------------------------------------
7.1 ROLES OBLIGATORIOS (contratista principal)
  BIM Manager            : Director de la estrategia BIM. Firma el BEP.
                           Mínimo 5 años experiencia en proyectos sanitarios.
  BIM Coordinator MEP    : Especialista en coordinación de instalaciones.
                           Experiencia demostrable en hospitales.
  BIM Coordinator ARQ/EST: Coordinación entre arquitectura y estructura.
  BIM Modeler ARQ (x2)   : Modelado arquitectónico por plantas/zonas.
  BIM Modeler MEP (x3)   : Uno por especialidad: HVAC, ELE, GAS/FON.
  BIM Modeler EQP        : Especializado en equipamiento médico.

7.2 ROLES CLIENTE (ICS / CatSalut)
  BIM Information Manager (ICS)     : Validación final de entregables.
  Referente Técnico Clínico (ICS)   : Validación de espacios y flujos clínicos.
  Responsable GMAO (ICS)            : Validación de datos COBie para GMAO.

7.3 ACREDITACIÓN REQUERIDA
  El BIM Manager y los BIM Coordinators deben acreditar:
  - Certificación BIM Level 2 (BSI/BRE) o equivalente reconocida
  - O mínimo 3 proyectos hospitalarios BIM finalizados como referencia

--------------------------------------------------------------------------------

8. HITOS DE ENTREGA BIM
-------------------------
  Hito H0 | +21 días tras firma | BEP definitivo aprobado por ICS
  Hito H1 | +60 días            | Plan de ejecución BIM fase diseño aprobado
  Hito H2 | +120 días           | Modelos LOD 200 todas las disciplinas
  Hito H3 | +240 días           | Modelos LOD 300 + 1er clash report crítico
  Hito H4 | +365 días           | Modelos LOD 350 para licitación especialidades
  Hito H5 | Inicio obra         | Modelos LOD 400 instalaciones críticas
  Hito H6 | Quincenal en obra   | Actualización modelos + informe clash quincenal
  Hito H7 | Recepción provisional| Modelos as-built LOD 500 + COBie completo
  Hito H8 | +30 días recepción  | Formación equipo GMAO ICS sobre modelo

--------------------------------------------------------------------------------

9. REQUISITOS ESPECIALES — ÁREAS CRÍTICAS
-------------------------------------------
Las siguientes áreas requieren modelado LOD 400 desde fase de proyecto
y validación clínica presencial con el equipo médico del ICS:

  Bloque quirúrgico (6 quirófanos + 2 híbridos)
    - Flujos de gases medicinales: O2, N2O, aire medicinal, vacío, CO2
    - HVAC: Flujo laminar unidireccional, diferencial de presión positivo
    - Iluminación quirúrgica: Coordenadas exactas de anclajes en techo
    - UPS: Alimentación garantizada <0,5s para cada quirófano

  UCI Polivalente (30 camas)
    - Cabeceras de paciente: tomas gas, electricidad, datos — modeladas individualmente
    - Sistema de llamada de enfermería integrado con modelo de espacios

  Urgencias (zona crítica + boxes)
    - Circuito sucio/limpio modelado y validado con dirección de enfermería
    - Acceso ambulancias: gálibo 4,5m altura libre verificado en modelo

--------------------------------------------------------------------------------

10. SEGURIDAD DE LA INFORMACIÓN
---------------------------------
  - Clasificación: CONFIDENCIAL — Datos de infraestructura crítica sanitaria
  - El modelo BIM no debe contener datos clínicos de pacientes en ningún caso
  - Acceso restringido a personal acreditado por ICS
  - Obligatorio uso de VPN para acceso remoto al CDE
  - Retención de datos: mínimo 25 años por normativa de infraestructuras sanitarias
  - Plan de contingencia BIM obligatorio (copia de seguridad diaria del CDE)

================================================================================
FIN DEL DOCUMENTO — EIR-HSP-2024-007 — Rev C02
DOCUMENTO CONFIDENCIAL — CATSALUT / ICS — USO RESTRINGIDO
================================================================================




========================================================================================================================
fewshot_base_iso19650
========================================================================================================================

================================================================================
FEW-SHOT EXAMPLES — BASE ISO 19650
Incluir en: PEB_Automatico.Api/Prompts/base_iso19650.txt
Sección: EXAMPLES (al final del system prompt, antes del EIR del usuario)
================================================================================

A continuación se muestran ejemplos de entrada (EIR) y su salida JSON esperada.
Úsalos como referencia para calibrar el formato y nivel de detalle requerido.

================================================================================
EXAMPLE 1 — PROYECTO RESIDENCIAL (entrada corta, salida completa)
================================================================================

--- ENTRADA EIR ---
Project: Residential Tower Block A - 24 units
Client: Constructora Mediterraneo S.A.
BIM Uses Required: Design Coordination, Clash Detection, Quantity Takeoff
Software: Revit 2024, Navisworks Manage, BIM 360
Information Level: LOD 350 at tender, LOD 400 at construction
CDE: BIM 360 Docs - project code MED-2024-001
Deliverables: IFC 2x3 coordination model monthly, COBie data at practical completion
Milestones: LOD 200 by March 2025, LOD 350 by June 2025, As-built by December 2026
BIM Manager: To be nominated by main contractor
Clash tolerance: Hard clashes must be resolved before model publication

--- SALIDA JSON ESPERADA ---
{
  "informacionProyecto": {
    "nombre": "Residential Tower Block A",
    "cliente": "Constructora Mediterraneo S.A.",
    "descripcion": "Torre residencial de 24 unidades. Proyecto de edificación plurifamiliar.",
    "ubicacion": "No especificada en EIR",
    "fechaInicio": "No especificada en EIR",
    "fechaEntrega": "Diciembre 2026 (as-built)",
    "codigoProyecto": "MED-2024-001",
    "confianza": "Alta",
    "motivoConfianza": "Datos principales extraídos directamente del EIR"
  },
  "usosBIM": {
    "usos": [
      "Coordinación de Diseño Multidisciplinar",
      "Detección de Interferencias (Clash Detection)",
      "Mediciones y Presupuesto (Quantity Takeoff)"
    ],
    "confianza": "Alta",
    "motivoConfianza": "Usos listados explícitamente en el EIR"
  },
  "software": {
    "modelado": "Autodesk Revit 2024",
    "coordinacion": "Autodesk Navisworks Manage",
    "cde": "Autodesk BIM 360 Docs",
    "formatoIntercambio": "IFC 2x3 (coordinación mensual), COBie (entrega final)",
    "confianza": "Alta",
    "motivoConfianza": "Stack de software especificado con versiones en el EIR"
  },
  "nivelInformacion": {
    "lod": "LOD 350 en licitación / LOD 400 en construcción / LOD 500 as-built inferido",
    "loi": "COBie requerido en entrega final — parámetros específicos no detallados en EIR",
    "clasificacion": "No especificada — se recomienda Uniclass 2015",
    "confianza": "Media",
    "motivoConfianza": "LOD especificado por hito pero LOI y clasificación no detallados en EIR"
  },
  "cde": {
    "plataforma": "Autodesk BIM 360 Docs",
    "codigoProyecto": "MED-2024-001",
    "estadosPublicacion": [
      "Work In Progress (WIP)",
      "Shared",
      "Published",
      "Archived"
    ],
    "frecuenciaPublicacion": "Modelos IFC de coordinación con frecuencia mensual",
    "confianza": "Alta",
    "motivoConfianza": "CDE y ciclo de publicación especificados en EIR"
  },
  "matrizResponsabilidades": {
    "roles": [
      {
        "rol": "BIM Manager",
        "responsabilidad": "Estrategia BIM global del proyecto. Punto de contacto con el cliente.",
        "asignadoA": "Por nominar — contratista principal",
        "confianza": "Media",
        "motivoConfianza": "Rol requerido indicado pero persona no designada aún en EIR"
      },
      {
        "rol": "BIM Coordinator",
        "responsabilidad": "Coordinación técnica entre disciplinas. Gestión CDE. Clash detection.",
        "asignadoA": "Por definir en PEB definitivo",
        "confianza": "Baja",
        "motivoConfianza": "Rol inferido como necesario pero no mencionado explícitamente en EIR"
      }
    ],
    "confianza": "Media",
    "motivoConfianza": "Solo BIM Manager mencionado; otros roles inferidos de la práctica estándar ISO 19650"
  },
  "hitosEntrega": [
    {
      "numero": 1,
      "fecha": "Marzo 2025",
      "descripcion": "Modelos LOD 200 para revisión cliente",
      "confianza": "Alta"
    },
    {
      "numero": 2,
      "fecha": "Junio 2025",
      "descripcion": "Modelos LOD 350 para licitación",
      "confianza": "Alta"
    },
    {
      "numero": 3,
      "fecha": "Diciembre 2026",
      "descripcion": "Modelos as-built LOD 500 + COBie — entrega final",
      "confianza": "Alta"
    }
  ],
  "estandares": {
    "normas": ["ISO 19650-1", "ISO 19650-2"],
    "clasificacion": "No especificada en EIR — se recomienda Uniclass 2015",
    "confianza": "Baja",
    "motivoConfianza": "Norma ISO 19650 asumida por contexto del EIR; clasificación no indicada"
  },
  "criteriosAceptacion": [
    "Hard clashes deben estar resueltos antes de cada publicación de modelo",
    "Entrega COBie requerida en finalización de obra",
    "Publicación IFC 2x3 con frecuencia mensual"
  ],
  "reglasAuditoria": [
    {
      "id": "AUD-001",
      "descripcion": "Todos los elementos deben tener parámetro LOD informado",
      "severidad": "Error"
    },
    {
      "id": "AUD-002",
      "descripcion": "Modelos no deben contener interferencias duras (hard clashes) sin resolver",
      "severidad": "Error"
    },
    {
      "id": "AUD-003",
      "descripcion": "Archivos IFC deben exportarse en versión 2x3 para coordinación",
      "severidad": "Advertencia"
    }
  ]
}

================================================================================
EXAMPLE 2 — PROYECTO INFRAESTRUCTURA (entrada técnica compleja)
================================================================================

--- ENTRADA EIR (fragmento) ---
Project: Highway Expansion N-320A km 14 to km 22
Client: Ministry of Transport - Road Directorate
BIM Uses: Topographic survey 3D, Road geometric design, Clash detection with
existing buried services (gas pipeline DN500, HV cable 220kV), 4D phasing,
Quantity takeoff (earthworks, pavement), As-built for road management system
Software: Autodesk Civil 3D 2024, Navisworks, Bentley OpenRoads (alternative)
CRS: ETRS89 UTM Zone 30N, DTM precision 0.5m grid ±5cm tolerance
LOD: 300 basic design, 350 construction project, 500 as-built
Milestones: BEP in 30 days, DTM+LOD200 in 90 days, LOD350 in 270 days
Penalty: BEP delay >15 days = 0.05% budget/day

--- SALIDA JSON ESPERADA ---
{
  "informacionProyecto": {
    "nombre": "Ampliación Vial N-320A — KM 14 a KM 22",
    "cliente": "Ministerio de Transportes — Dirección General de Carreteras",
    "descripcion": "Ampliación a doble calzada de tramo de 8km en carretera nacional N-320A",
    "ubicacion": "N-320A KM 14+000 a KM 22+000",
    "confianza": "Alta",
    "motivoConfianza": "Datos del proyecto extraídos directamente del EIR"
  },
  "usosBIM": {
    "usos": [
      "Levantamiento topográfico y DTM 3D",
      "Diseño geométrico de trazado vial",
      "Detección de interferencias con servicios enterrados",
      "Planificación 4D de fases constructivas",
      "Mediciones de movimiento de tierras y firmes",
      "Modelo as-built para sistema de gestión de carreteras"
    ],
    "confianza": "Alta",
    "motivoConfianza": "Todos los usos listados explícitamente en el EIR"
  },
  "software": {
    "modelado": "Autodesk Civil 3D 2024 (principal) / Bentley OpenRoads (alternativa aceptada)",
    "coordinacion": "Autodesk Navisworks Manage",
    "sistemaReferencia": "ETRS89 UTM Zona 30N (EPSG:25830) — DTM malla 0,5m ±5cm",
    "confianza": "Alta",
    "motivoConfianza": "Software y sistema de referencia especificados con precisión en EIR"
  },
  "criteriosAceptacion": [
    "DTM con precisión mínima malla 0,5m x 0,5m con tolerancia ±5cm",
    "Interferencias con separación libre <1,0m reportadas como hard clashes",
    "BEP aprobado en máximo 30 días — penalización 0,05% presupuesto/día de retraso"
  ],
  "confianza": "Alta",
  "motivoConfianza": "EIR técnico completo con criterios cuantitativos específicos"
}

================================================================================
REGLAS GENERALES PARA LA IA (incluir en system prompt)
================================================================================

REGLA 1 — SIEMPRE devuelve JSON válido y nada más. Sin texto antes ni después.
REGLA 2 — Si un campo no está en el EIR, usa el valor: "No especificado en EIR"
           NUNCA inventes datos que no estén en el documento de entrada.
REGLA 3 — El campo "confianza" debe ser uno de: "Alta", "Media", "Baja"
           Alta   = dato extraído literalmente del EIR
           Media  = dato inferido del contexto del EIR con fundamento
           Baja   = dato generado por defecto al no estar en el EIR
REGLA 4 — El campo "motivoConfianza" debe explicar en una frase por qué
           se asignó ese nivel de confianza.
REGLA 5 — Las "reglasAuditoria" deben ser accionables en Revit. Usa severidad
           "Error" para incumplimientos bloqueantes y "Advertencia" para revisables.
REGLA 6 — temperature debe ser baja (0.1-0.2) para garantizar JSON consistente.
REGLA 7 — Si el EIR está en español, responde en español.
           Si el EIR está en inglés, responde en inglés.
           Si mezcla idiomas, usa español como idioma principal de respuesta.

================================================================================
FIN DEL ARCHIVO FEW-SHOT EXAMPLES
================================================================================
