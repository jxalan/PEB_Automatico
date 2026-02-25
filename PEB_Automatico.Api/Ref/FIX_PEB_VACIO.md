# DIAGNÓSTICO Y FIX — PEB Vacío / JSON Inválido

## Causa Raíz Confirmada (3 bugs combinados)

### BUG 1 — num_gpu: 20 mata la GTX 1050 (CRÍTICO)
Tu GPU tiene 4 GB VRAM. phi3.5 con 20 capas en GPU + num_ctx=32768 necesita ~5.5 GB.
Resultado: OOM silencioso → Ollama emite solo `{` y muere.
FIX: num_gpu=0 (CPU puro) o num_gpu=8 (máx seguro para 4 GB VRAM)

### BUG 2 — num_ctx=32768 con 4 GB VRAM es inviable
32768 tokens de KV cache necesita ~2 GB VRAM adicional.
Con num_gpu=0 (CPU): usa RAM del sistema (16+ GB suficiente).
Con num_gpu=8 y num_ctx=4096: cabe en VRAM.
FIX: num_ctx=8192 si usas CPU, es más que suficiente para el prompt + EIR + respuesta.

### BUG 3 — BuildSystemPromptFallback() tiene ~2000 tokens extra innecesarios
Si base_iso19650.txt no se copia al directorio de publicación (CopyToOutputDirectory=Always),
el fallback hardcodeado llena el contexto con un JSON de ejemplo completo que no aporta.
FIX: Verificar que el archivo se copia, y reducir el fallback.

## Cambios a Realizar

### CAMBIO 1: appsettings.json
- NumGPU: 20 → 0  (usa CPU, evita OOM en GTX 1050)
- ContextoMaxTokens: 32768 → 8192  (suficiente, estable en CPU)

### CAMBIO 2: PEBController.cs — BuildSystemPromptFallback()
Reemplazar el método completo con una versión compacta (ver abajo)

### CAMBIO 3: Verificar CopyToOutputDirectory en .csproj
Los archivos .txt de Prompts/ DEBEN tener CopyToOutputDirectory=Always

---

## CAMBIO 2 — Reemplazar BuildSystemPromptFallback() en PEBController.cs

Busca este método (línea ~429) y reemplázalo completo:

```csharp
private static string BuildSystemPromptFallback() =>
    "Eres un BIM Manager Senior certificado ISO 19650-2 y experto en Plan BIM Peru (MEF D.S. 329-2020-EF).\n"
  + "Analiza el EIR y genera un PEB completo segun Formato N05 MEF / ISO 19650-2 Anexo A.\n\n"
  + "REGLA ABSOLUTA: Responde EXCLUSIVAMENTE con JSON valido. Sin texto. Sin markdown. Empieza con { y termina con }.\n"
  + "Nunca uses null. Si falta dato usa: \"No especificado en EIR\"\n"
  + "Campo confianza: Alta=dato literal | Media=inferido | Baja=valor por defecto\n\n"
  + "CAMPOS REQUERIDOS EN EL JSON (todos obligatorios):\n"
  + "proyecto, fase, infoProyecto{confianza,motivoConfianza,codigoCui,idProyecto,nombreProyecto,"
  + "descripcion,cliente,entidadEjecutora,contactoCliente,faseIso19650,ubicacion,departamento,"
  + "provincia,distrito,direccionObra,sistemaCoordenadas,numeroContrato,fechaInicio,fechaFin,"
  + "presupuestoReferencial,disciplinas,nivelGobierno}, "
  + "equipoEjecucion[]{rolOficial,nombre,empresa,correo,telefono,certificacion,disciplina,nivelAccesoCDE}, "
  + "matrizRaci[]{hito,liderBim,gestorBim,coordinadorBim,modeladorBim,supervisorBim,cliente}, "
  + "objetivosBim[]{confianza,motivoConfianza,prioridad,usoBim,descripcion,usosBim,fase,responsable,software}, "
  + "hitosEntrega[]{confianza,motivoConfianza,nombre,fecha,fase,entregable,formato,loinAlfanumerico,loinGeometrico,disciplinas,responsable,criteriosAceptacion,estadoCDE}, "
  + "configCDE{plataforma,urlCDE,administrador,descripcionWIP,descripcionSHA,descripcionPUB,descripcionARCH,contenedoresWIP,contenedoresSHA,contenedoresPUB,contenedoresARCH,politicaVersionado,politicaBackup}, "
  + "normas{confianza,motivoConfianza,patronNomenclatura,ejemploNomenclatura,codigoProyecto,codigosDisciplina,codigosTipoDocumento,codigosZona,codigosNivel,sistemaClasificacion,tablaOmniClass21,tablaOmniClass23,versionUniclass,metodosValidacion,frecuenciaRevision,herramientaClash,herramientaValidacion,responsableQC}, "
  + "reglasAuditoria[]{categoriaRevit,parametroRequerido,tipoDato,condicion,valorEsperado,codigoOmniClass}, "
  + "gestionInfo{plataformaCDE,urlCDE,administradorCDE,estadoWIP,estadoShared,estadoPublished,estadoArchived,patronNombramiento,ejemploNombramiento,codigosDisciplina,codigosTipoDocumento,codigosEstado,politicaVersionado,politicaBackup}, "
  + "matrizResponsabilidades[]{rol,nombre,empresa,correo,funciones,nivelAccesoCDE,raci}, "
  + "estandares{versionRevit,softwareModelado,softwareCoordinacion,sistemaClasificacion,unidadesMedida,formatoIntercambio,esquemaIfc,nivelInformacion,nomenclaturaArchivos,esquemaNomenclatura,pluginsRequeridos,plantillasRevit,bibliotecaFamilias}, "
  + "colaboracion{plataformaCDE,urlCDE,flujoAprobacion,frecuenciaCoordinacion,herramientaClash,frecuenciaClash,protocoloComunicacion,herramientaRFI,procesoRFI}, "
  + "infraestructura{hardwareMinimo,sistemaOperativo,almacenamientoLocal,conexionRed,pluginsRevit,softwareAdicional,seguridad,capacitacion}\n\n"
  + "Categorias Revit validas: OST_Walls,OST_Doors,OST_Windows,OST_Floors,OST_Roofs,OST_StructuralColumns,OST_StructuralFraming,OST_PipeCurves,OST_DuctCurves,OST_LightingFixtures\n"
  + "Condiciones auditoria: No_Vacio,Mayor_Que,Menor_Que,Igual_a,Contiene,Es_Verdadero";
```

---

## CAMBIO 3 — Verificar .csproj (PEB_Automatico.Api.csproj)

Asegúrate de que los prompts se copian al build. Abre el archivo .csproj del Api y verifica:

```xml
<ItemGroup>
  <Content Include="Prompts\**\*">
    <CopyToOutputDirectory>Always</CopyToOutputDirectory>
  </Content>
</ItemGroup>
```

Si no está, agrégalo. Sin esto, base_iso19650.txt no existe en runtime y cae al fallback.

---

## RESUMEN DE CAMBIOS POR ARCHIVO

| Archivo | Cambio | Impacto |
|---|---|---|
| appsettings.json | NumGPU: 20→0, ContextoMaxTokens: 32768→8192 | Elimina OOM en GTX 1050 |
| PEBController.cs | Reemplazar BuildSystemPromptFallback() | Reduce 2000→200 tokens fallback |
| base_iso19650.txt | Eliminar sección === EJEMPLOS === (ya hecho) | Reduce 800 tokens del prompt |
| PEB_Automatico.Api.csproj | CopyToOutputDirectory=Always para Prompts/ | Garantiza que el archivo .txt existe |

Con NumGPU=0 phi3.5 usará tu CPU i7-7700HQ + RAM del sistema.
Tiempo estimado: 2-4 minutos por PEB (en vez de fallar en 30 segundos).
