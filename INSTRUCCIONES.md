# ?? Manual de Uso — Coordinador BIM
## PEB_Automatico · Guía para obtener el mejor resultado de la IA

---

## ¿Qué hace esta herramienta?

PEB_Automatico lee el texto de tu **EIR (Exchange Information Requirements)** y genera automáticamente un **Plan de Ejecución BIM (PEB / BEP)** completo, siguiendo la estructura del **Anexo A de la ISO 19650-2**. El resultado es un archivo `.json` que puedes:

- Revisar en el dashboard web (organizado por secciones).
- Descargar y archivar como documento oficial en tu CDE.
- Cargar en el plugin de Revit para auditar el modelo BIM automáticamente.

---

## Paso a Paso: Flujo de Trabajo

```
1. Redactas el EIR  ?  2. Lo pegas en la web  ?  3. La IA genera el PEB
        ?  4. Revisas y ajustas  ?  5. Exportas el .json  ?  6. Cargas en Revit
```

---

## ?? Cómo Redactar un EIR Efectivo

La calidad del PEB generado depende directamente de la calidad del EIR.  
A continuación, los elementos que **debes incluir siempre**:

---

### 1. Datos Generales del Proyecto

Incluye nombre completo, ubicación, cliente, descripción del alcance y fechas.

**Ejemplo:**
```
Proyecto: Torre Corporativa "Ópalo", 22 pisos, uso mixto (oficinas y comercio).
Ubicación: Bogotá, Colombia — Calle 93 con Carrera 15.
Cliente: Inmobiliaria Ópalo S.A.S.
Número de contrato: 2024-BIM-047.
Fecha de inicio: 01 de marzo de 2025.
Fecha de entrega final: 31 de diciembre de 2026.
```

---

### 2. Disciplinas y Elementos BIM a Modelar

Sé explícito sobre qué disciplinas participan y qué elementos deben estar en el modelo.

**Ejemplo:**
```
Disciplinas: Arquitectura, Estructura, Instalaciones MEP (mecánica, eléctrica y plomería).
Elementos obligatorios:
- Arquitectura: muros, losas, columnas, puertas, ventanas, escaleras, techos.
- Estructura: columnas estructurales, vigas, losas de entrepisos.
- MEP: tuberías de agua fría/caliente, ductos de climatización, luminarias.
```

---

### 3. Parámetros de Información Requeridos

Este es el insumo clave para las **Reglas de Auditoría**. Describe qué dato debe tener cada elemento.

**Ejemplo:**
```
- Todas las puertas deben tener el parámetro "FireRating" con valor no vacío.
- Todos los muros cortina deben tener el parámetro "ThermalResistance" mayor que 2.5.
- Cada elemento debe tener un código de clasificación "Uniclass_Code" asignado.
- Las columnas estructurales deben tener el parámetro "LoadCapacity" en kN.
- Las luminarias deben tener "PowerConsumption" en watts y "LuminousFlux" en lúmenes.
```

---

### 4. Hitos de Entrega con Fechas

Lista los entregables importantes con su fecha objetivo y responsable.

**Ejemplo:**
```
Hitos de entrega:
- Modelo Arquitectónico LOD 200: 30 de abril de 2025 — Coordinador BIM.
- Modelo Estructural LOD 300: 30 de junio de 2025 — BIM Manager.
- Coordinación MEP completa (clash free): 31 de agosto de 2025 — Coordinador BIM.
- Modelo As-Built LOD 400: 15 de diciembre de 2026 — BIM Manager.
```

---

### 5. Estándares y Software

Especifica las versiones y normas que debe seguir el equipo.

**Ejemplo:**
```
Software: Autodesk Revit 2024 para modelado; Navisworks Manage 2024 para coordinación.
Sistema de clasificación: Uniclass 2015.
Unidades: Sistema Internacional (metros y kilogramos).
Formato de intercambio: IFC 4.0 (schema IFC4).
Nivel de información requerido: LOD 300 / LOI 3 para diseño ejecutivo.
Nomenclatura de archivos: [Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Nivel]
  Ejemplo: OPALO-ARQ-MOD-Z01-N03.rvt
```

---

### 6. Estrategia de Colaboración y CDE

Indica dónde y cómo se compartirá la información.

**Ejemplo:**
```
Plataforma CDE: Autodesk Construction Cloud (ACC).
URL del proyecto: https://acc.autodesk.com/opalo-tower
Flujo de aprobación: WIP (trabajo en progreso) ? Shared (revisión del coordinador) ? Published (aprobado por el cliente).
Reuniones de coordinación BIM: semanales, todos los martes a las 9:00 AM.
Detección de conflictos (clash detection): cada dos semanas con reporte en Navisworks.
```

---

## ?? Plantilla de EIR Completa (Copia y Adapta)

```
PROYECTO: [Nombre del proyecto]
UBICACIÓN: [Ciudad, País]
CLIENTE: [Nombre del cliente]
DESCRIPCIÓN: [Alcance general del proyecto]
CONTRATO: [Número de contrato]
FECHA INICIO: [YYYY-MM-DD]
FECHA FIN: [YYYY-MM-DD]

DISCIPLINAS BIM:
- [Lista de disciplinas]

ELEMENTOS Y PARÁMETROS REQUERIDOS:
- [Elemento]: parámetro "[Nombre]" debe ser [condición] [valor si aplica]
- [Elemento]: parámetro "[Nombre]" debe ser [condición] [valor si aplica]

HITOS DE ENTREGA:
- [Nombre del hito]: fecha [YYYY-MM-DD], responsable: [Rol]

SOFTWARE Y ESTÁNDARES:
- Revit: [versión]
- Clasificación: [Uniclass / OmniClass]
- Formato IFC: [versión]
- Unidades: [SI / Imperial]
- LOD/LOI requerido: [nivel]
- Nomenclatura archivos: [patrón]

CDE Y COLABORACIÓN:
- Plataforma: [nombre]
- URL: [enlace]
- Flujo aprobación: [descripción]
- Frecuencia coordinación: [periodicidad]
- Herramienta clash: [nombre software]
```

---

## ?? Cargar el JSON Generado en el Plugin de Revit

1. Genera el PEB en la aplicación web y haz clic en **"?? Exportar PEB (.json)"**.
2. Guarda el archivo en una carpeta local o en tu CDE.
3. Abre **Autodesk Revit** con tu modelo BIM cargado.
4. Ve a la pestaña **PEB_Automatico** en la cinta de opciones de Revit.
5. Haz clic en **"Cargar PEB"** y selecciona el archivo `.json` descargado.
6. Ejecuta la auditoría con **"Auditar Modelo"**. El plugin leerá la sección `reglasAuditoria` y generará un reporte de cumplimiento por elemento.

---

## ?? Consejos Clave

| ? Haz esto | ? Evita esto |
|---|---|
| Sé específico con nombres de parámetros | Usar términos vagos como "poner datos" |
| Incluye fechas en formato legible | Omitir las fechas de los hitos |
| Menciona el sistema de clasificación | No especificar Uniclass u OmniClass |
| Lista cada elemento BIM por nombre | Escribir solo "modelo completo" |
| Especifica la versión exacta de Revit | Omitir la versión del software |

---

## ?? Solución de Problemas Comunes

**El PEB generado tiene campos vacíos o "Por asignar"**
? Tu EIR no menciona esa información. Agrega los datos faltantes al texto y regenera.

**Error de conexión al generar**
? Verifica que Ollama esté corriendo (`ollama serve`) y que el modelo esté descargado (`ollama pull llama3.1`).

**El JSON no carga en Revit**
? Asegúrate de que el archivo no fue modificado manualmente. Usa siempre el exportado directamente desde la aplicación web.

---

*Manual elaborado para el equipo BIM — PEB_Automatico v1.0*
