<a id="top"></a>



<div align="center">

# 🏗️ CAD Modeler Lite

### Plugin para Autodesk Revit — Automatización de Modelado Estructural desde CAD

<br>

[![Revit API](https://img.shields.io/badge/Revit%20API-2021--2026-0696D7?style=for-the-badge&logo=autodesk&logoColor=white)](https://www.autodesk.com/developer-network/platform-technologies/revit)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet-framework/net48)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=for-the-badge&logo=sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/Licencia-MIT-green?style=for-the-badge&logo=opensourceinitiative&logoColor=white)](LICENSE)
[![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022-5C2D91?style=for-the-badge&logo=visualstudio&logoColor=white)](https://visualstudio.microsoft.com/)

<br>

</div>

<div align="center">

**Plugin de Autodesk Revit que transforma geometría CAD (.dwg) en elementos estructurales de manera automática.**
Lee las capas del archivo vinculado, interpreta su nomenclatura y genera ejes, zapatas, columnas, vigas,
losas, muros y bases de concreto — con dimensiones, posiciones y materiales precisos.

</div>

<table>
<tr>
<td width="50%">

### 🔧 ¿Qué hace?
Convierte tu DWG estructural en un modelo BIM Revit completo con **un solo clic**. Soporta **16 categorías de elementos** en una sola ejecución: desde zapatas y cimientos hasta vigas de techo y losas de entrepiso.

### 👥 ¿Para quién?
Modeladores BIM, ingenieros estructurales y estudios de ingeniería que trabajan el flujo **CAD → Revit** en estructuras de concreto y mixtas.

</td>
<td width="50%">

### ⏱️ ¿Cuánto ahorra?
Reduce el modelado estructural de **14 horas a menos de 3 horas** por proyecto — un **80 % de reducción** que se traduce en **˜ USD 394 de ahorro** por proyecto con tarifas estándar de modelador BIM.

### 🌍 ¿Dónde funciona?
Revit **2021 a 2026**. Nomenclatura adaptada a la práctica latinoamericana. Aplicable a cualquier mercado BIM internacional.

</td>
</tr>
</table>

<div align="center">

<br>

### 📊 Métricas Clave

| ⏱️ Ahorro de Tiempo | 💰 Ahorro por Proyecto | 📈 ROI Anual | 🖥️ Versiones Soportadas |
|:---:|:---:|:---:|:---:|
| **80 %** | **˜ USD 394** | **˜ +2,850 %** | **6** |
| 11.25 h ahorradas | A tarifa de 35 USD/h | 1 modelador / año | Revit 2021–2026 |

> **Nota:** Considera 16 categorías. El ahorro cubre cimentación, losa de piso, bases, superestructura, muros y las elevaciones/secciones derivadas. Tiempo manual: 2 h prep CAD + 12 h modelado = 14 h; con plugin: 2 h prep + 0.75 h ejecución = 2.75 h → **11.25 h ahorradas/proyecto**. Tarifa de referencia: **35 USD/h** (consenso encuestas 2024, rango 30–50 USD/h para modeladores BIM con experiencia).

<br>

---

### 📋 Índice de Contenidos

![ELEMENTOS & FLUJO](https://img.shields.io/badge/🏗_ELEMENTOS_%26_FLUJO-1a3a6e?style=flat-square)

[![ELEMENTOS](https://img.shields.io/badge/-ELEMENTOS-1d4ed8?style=flat-square&logoColor=white)](#sec-elementos)
[![FLUJO](https://img.shields.io/badge/-FLUJO-1d4ed8?style=flat-square&logoColor=white)](#sec-flujo)
[![PREP-CAD](https://img.shields.io/badge/-PREP--CAD-1d4ed8?style=flat-square&logoColor=white)](#sec-prep-cad)
[![NOMENCLATURA](https://img.shields.io/badge/-NOMENCLATURA-1d4ed8?style=flat-square&logoColor=white)](#sec-nomenclatura)
[![EJEMPLOS](https://img.shields.io/badge/-EJEMPLOS-1d4ed8?style=flat-square&logoColor=white)](#sec-ejemplos)
[![PREFIJOS](https://img.shields.io/badge/-PREFIJOS-1d4ed8?style=flat-square&logoColor=white)](#sec-prefijos)

![CATEGORÍAS (16)](https://img.shields.io/badge/📦_CATEGORÍAS_DE_ELEMENTOS_(16)-5c2a0a?style=flat-square)

[![1 EJES](https://img.shields.io/badge/1-EJES-ffffff?style=flat-square&labelColor=8B4513)](#sec-ejes)
[![2 ZAP.REG](https://img.shields.io/badge/2-ZAP.REG-ffffff?style=flat-square&labelColor=8B4513)](#sec-zr)
[![3 F.ZAP.REG](https://img.shields.io/badge/3-F.ZAP.REG-ffffff?style=flat-square&labelColor=8B4513)](#sec-fzr)
[![4 Z.COMB](https://img.shields.io/badge/4-Z.COMB-ffffff?style=flat-square&labelColor=8B4513)](#sec-zc)
[![5 F.Z.COMB](https://img.shields.io/badge/5-F.Z.COMB-ffffff?style=flat-square&labelColor=8B4513)](#sec-fzc)
[![6 CIMIENTO](https://img.shields.io/badge/6-CIMIENTO-ffffff?style=flat-square&labelColor=8B4513)](#sec-cc)
[![7 F.CIMIENTO](https://img.shields.io/badge/7-F.CIMIENTO-ffffff?style=flat-square&labelColor=8B4513)](#sec-fcc)
[![8 PLATEA](https://img.shields.io/badge/8-PLATEA-ffffff?style=flat-square&labelColor=8B4513)](#sec-pl)
[![9 PEDESTAL](https://img.shields.io/badge/9-PEDESTAL-ffffff?style=flat-square&labelColor=8B4513)](#sec-ped)
[![10 COLUMNA](https://img.shields.io/badge/10-COLUMNA-ffffff?style=flat-square&labelColor=8B4513)](#sec-cca)
[![11 V.CIM](https://img.shields.io/badge/11-V.CIM-ffffff?style=flat-square&labelColor=8B4513)](#sec-vc)
[![12 L.PISO](https://img.shields.io/badge/12-L.PISO-ffffff?style=flat-square&labelColor=8B4513)](#sec-lp)
[![13 BASE](https://img.shields.io/badge/13-BASE-ffffff?style=flat-square&labelColor=8B4513)](#sec-ba)
[![14 MURO](https://img.shields.io/badge/14-MURO-ffffff?style=flat-square&labelColor=8B4513)](#sec-mc)
[![15 V.TECHO](https://img.shields.io/badge/15-V.TECHO-ffffff?style=flat-square&labelColor=8B4513)](#sec-vt)
[![16 L.TECHO](https://img.shields.io/badge/16-L.TECHO-ffffff?style=flat-square&labelColor=8B4513)](#sec-lt)

![PROYECTO & REFERENCIAS](https://img.shields.io/badge/📁_PROYECTO_%26_REFERENCIAS-1a1a1a?style=flat-square)

[![CONFIG](https://img.shields.io/badge/-CONFIG-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-config)
[![ESTRUCTURA](https://img.shields.io/badge/-ESTRUCTURA-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-estructura)
[![FAMILIAS](https://img.shields.io/badge/-FAMILIAS-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-familias)
[![CONTRIBUIR](https://img.shields.io/badge/-CONTRIBUIR-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-contribuir)
[![LICENCIA](https://img.shields.io/badge/-LICENCIA-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-licencia)
[![ENLACES](https://img.shields.io/badge/-ENLACES-ffffff?style=flat-square&labelColor=2d2d2d)](#sec-enlaces)

![ANÁLISIS ECONÓMICO & ROADMAP](https://img.shields.io/badge/💹_ANÁLISIS_ECONÓMICO_%26_ROADMAP-033a27?style=flat-square)

[![COMPARACION](https://img.shields.io/badge/-COMPARACION-ffffff?style=flat-square&labelColor=065f46)](#sec-comparacion)
[![ROI](https://img.shields.io/badge/-ROI-ffffff?style=flat-square&labelColor=065f46)](#sec-roi)
[![PRECIOS](https://img.shields.io/badge/-PRECIOS-ffffff?style=flat-square&labelColor=92400e)](#sec-precios)
[![ROADMAP](https://img.shields.io/badge/-ROADMAP-ffffff?style=flat-square&labelColor=4c1d95)](#sec-roadmap)
[![GLOSARIO](https://img.shields.io/badge/-GLOSARIO-ffffff?style=flat-square&labelColor=4c1d95)](#sec-glosario)
[![HISTORIAL](https://img.shields.io/badge/-HISTORIAL-ffffff?style=flat-square&labelColor=7f1d1d)](#sec-historial)

</div>

---

## 🎬 Demostración en Acción

<div align="center">
  <img src="docs/images/construccion.GIF" alt="Demostración CAD Modeler Lite" title="Plugin en acción" width="800">
  <p><em>El plugin detectando capas CAD, validando nomenclatura y creando elementos estructurales automáticamente en Revit</em></p>
</div>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

## ⚡ Características Principales

<table>
<tr>
<td width="50%">

### 🔍 Detección Automática
Reconoce capas CAD con nomenclatura estructurada y las convierte en elementos Revit.

### 🧠 Creación Inteligente
Crea tipos de familia automáticamente si no existen en el modelo.

### 📦 Soporte de Bloques
Procesa bloques CAD anidados con múltiples niveles de profundidad.

### 🏗️ Material Estructural
Asigna automáticamente `CONCRETO f'c=280` o `f'c=100` según categoría.

</td>
<td width="50%">

### 📐 Validación Geométrica
Verifica longitudes mínimas, valores redondeados y geometría válida.

### 🔄 Orientación Automática
Detecta y aplica rotación según geometría dibujada.

### 📊 Reporte Detallado
Genera log exportable con elementos creados, advertencias y errores.

### 🔗 Link CAD Movido
Soporta links CAD que han sido reposicionados después de vincular.

</td>
</tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-elementos"></a>

## 📋 Elementos Soportados

El plugin detecta capas con nomenclatura específica y crea automáticamente los siguientes **16 elementos en orden**:

<table>
<tr>
<th align="center">#</th>
<th>Categoría Revit</th>
<th>Elemento</th>
<th align="center">Prefijo</th>
<th>Material</th>
</tr>
<tr><td align="center"><b>1</b></td><td>Grid</td><td>📍 Ejes de proyecto</td><td align="center"><code>EJE</code></td><td>—</td></tr>
<tr><td align="center"><b>2</b></td><td>Structural Foundation - Isolated</td><td>🏠 Zapatas regulares</td><td align="center"><code>ZR</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>3</b></td><td>Structural Foundation - Isolated</td><td>🏠 Falsas zapatas regulares</td><td align="center"><code>FZR</code></td><td>f'c=100</td></tr>
<tr><td align="center"><b>4</b></td><td>Structural Foundation - Slab</td><td>🏗️ Zapatas combinadas</td><td align="center"><code>ZC</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>5</b></td><td>Structural Foundation - Slab</td><td>🏗️ Falsas zapatas combinadas</td><td align="center"><code>FZC</code></td><td>f'c=100</td></tr>
<tr><td align="center"><b>6</b></td><td>Structural Foundation - Slab</td><td>🏗️ Cimientos corridos</td><td align="center"><code>CC</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>7</b></td><td>Structural Foundation - Slab</td><td>🏗️ Falsos cimientos corridos</td><td align="center"><code>FCC</code></td><td>f'c=100</td></tr>
<tr><td align="center"><b>8</b></td><td>Structural Foundation - Slab</td><td>🏗️ Plateas de cimentación</td><td align="center"><code>PL</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>9</b></td><td>Structural Columns</td><td>🏛️ Pedestales</td><td align="center"><code>PED</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>10</b></td><td>Structural Columns</td><td>🏛️ Columnas</td><td align="center"><code>CCA</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>11</b></td><td>Structural Framing</td><td>🔩 Vigas de cimentación</td><td align="center"><code>VC</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>12</b></td><td>Floor</td><td>🧱 Losas de piso</td><td align="center"><code>LP</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>13</b></td><td>Structural Foundation - Slab</td><td>🧱 Bases de concreto</td><td align="center"><code>BA</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>14</b></td><td>Wall</td><td>🧱 Muros estructurales</td><td align="center"><code>MC</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>15</b></td><td>Structural Framing</td><td>🔩 Vigas de techo</td><td align="center"><code>VT</code></td><td>f'c=280</td></tr>
<tr><td align="center"><b>16</b></td><td>Floor</td><td>🧱 Losas de techo (nivel superior)</td><td align="center"><code>LT</code></td><td>f'c=280</td></tr>
</table>

> 📐 **Planos derivados:** Con estos 16 elementos se pueden desarrollar planos de cimentación, losa de piso, encofrados de entrepiso, elevaciones estructurales y detalles de sección.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-flujo"></a>

## 🔄 Flujo de Trabajo

El plugin guía al usuario paso a paso mediante una secuencia intuitiva de **4 diálogos interactivos**:

### 1️⃣ Selección de Link CAD

Diálogo WPF con checkboxes para seleccionar uno o varios links a la vez.

| Escenario | Comportamiento |
|-----------|----------------|
| ❌ Sin links | Mensaje: *"No hay links CAD vinculados"* |
| ✅ Un solo link | Se preselecciona automáticamente |
| 📋 Múltiples links | Lista compacta con checkboxes |

**Botones:** `[Seleccionar todo]` `[Deseleccionar todo]` `[Cancelar]` `[Aceptar]`

### 2️⃣ Selección de Niveles

| Campo | Descripción |
|-------|-------------|
| 🏠 **Nivel Base** | Nivel general de cimentación (obligatorio) |
| 🏗️ **Nivel Superior** | Para columnas, vigas de techo y losas de techo (visible si existen niveles superiores) |

> El diálogo de nivel superior se muestra automáticamente cuando hay niveles con elevación mayor al nivel base seleccionado.

### 3️⃣ Resumen de Detección

🔍 Vista previa de capas detectadas con validación de nomenclatura en tiempo real.

### 4️⃣ Resultado Final

✅ Resumen completo con conteo de elementos creados por categoría, opción de ver detalles y exportar log.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-prep-cad"></a>

## 📐 Instructivo de Preparación del Archivo CAD

### ✅ Elementos Soportados en DWG

<table>
<tr><th>Tipo de Elemento</th><th>Uso</th></tr>
<tr><td><b>LINE</b></td><td>Ejes, vigas, muros</td></tr>
<tr><td><b>POLYLINE</b> (abierta)</td><td>Ejes, vigas, muros</td></tr>
<tr><td><b>POLYLINE</b> (cerrada)</td><td>Zapatas, columnas, pedestales, losas, cimientos, bases</td></tr>
<tr><td><b>LWPOLYLINE</b></td><td>Todos los anteriores</td></tr>
<tr><td><b>Bloques</b></td><td>Conteniendo cualquiera de los anteriores</td></tr>
</table>

### ❌ Elementos NO Soportados

<table>
<tr><th>Tipo</th><th>Razón</th></tr>
<tr><td><code>ARC</code>, <code>SPLINE</code>, <code>CIRCLE</code>, <code>ELLIPSE</code></td><td>Geometría curva no compatible</td></tr>
<tr><td><code>HATCH</code></td><td>No es geometría lineal</td></tr>
<tr><td><code>TEXT</code> / <code>MTEXT</code></td><td>No es geometría</td></tr>
</table>

### Validaciones de Geometría

```python
longitud_minima   = 10      # mm - Elementos menores se ignoran
longitud_maxima   = 500000  # mm (500m) - Genera alerta con opciones
tolerancia        = 0.5     # mm - Para medidas redondas
min_segmentos     = 3       # Para polilineas cerradas
elevacion_z       = "any"   # Se aplana automaticamente a Z=0
```

### 📏 Regla de Dimensiones

> **Las dimensiones en planta se detectan siempre desde la geometría CAD.**
>
> El nombre del layer solo contiene **peraltes y offsets**. El largo, ancho, espesor y longitud se extraen automáticamente de la polilínea dibujada.
>
> **Aplica a:** Zapatas regulares (ZR/FZR), Columnas (CCA), Pedestales (PED), Vigas (VC/VT), Muros (MC).
>
> Los elementos de sistema (ZC, FZC, CC, FCC, PL, BA, LP, LT) usan la forma completa de la polilínea cerrada.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-nomenclatura"></a>

## 📝 Formato de Nomenclatura de Capas

### Estructura General

```
PREFIJO_PARAM1_PARAM2

Donde:
  PREFIJO  = Identificador de categoría (obligatorio)
  PARAM1   = Peralte (mm) o Base Offset (mm)
  PARAM2   = Offset (mm) o Top Offset (mm)
  Nota: Las dimensiones en planta se detectan desde el dibujo CAD
```

<table>
<tr><th>Campo</th><th align="center">Obligatorio</th><th>Tipo</th><th>Descripción</th></tr>
<tr><td><code>PREFIJO</code></td><td align="center">Sí</td><td>Texto</td><td>EJE, ZR, FZR, ZC, FZC, CC, FCC, PL, PED, CCA, VC, LP, BA, MC, VT, LT</td></tr>
<tr><td><code>PARAM1</code></td><td align="center">Sí</td><td>Entero (mm)</td><td>Peralte o Base Offset según categoría</td></tr>
<tr><td><code>PARAM2</code></td><td align="center">Sí</td><td>Entero con signo</td><td>Offset o Top Offset según categoría</td></tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-ejemplos"></a>

## 📌 Ejemplos Rápidos por Elemento

<table>
<tr>
<th align="center">#</th>
<th>Elemento</th>
<th>Prefijo</th>
<th>Ejemplo Layer CAD</th>
<th>Resultado en Revit</th>
</tr>
<tr><td align="center"><b>1</b></td><td>Eje</td><td><code>EJE/EJES</code></td><td><code>EJE</code></td><td>Grid: 1.A, 1.B, 1.1, 1.2...</td></tr>
<tr><td align="center"><b>2</b></td><td>Zapata Regular</td><td><code>ZR</code></td><td><code>ZR_700_-800</code></td><td>Tipo: 1200x1500x700, Material: f'c=280</td></tr>
<tr><td align="center"><b>3</b></td><td>Falsa Zapata Regular</td><td><code>FZR</code></td><td><code>FZR_700_-800</code></td><td>Tipo: 1200x1500x700, Material: f'c=100</td></tr>
<tr><td align="center"><b>4</b></td><td>Zapata Combinada</td><td><code>ZC</code></td><td><code>ZC_01_700_-800</code></td><td>Tipo: EST-SFN-700 (ZC-01)</td></tr>
<tr><td align="center"><b>5</b></td><td>Falsa Zapata Combinada</td><td><code>FZC</code></td><td><code>FZC_500_-1500</code></td><td>Tipo: EST-SFN-500 (FZ)</td></tr>
<tr><td align="center"><b>6</b></td><td>Cimiento Corrido</td><td><code>CC</code></td><td><code>CC_500_-1000</code></td><td>Tipo: EST-SFN-500 (CC)</td></tr>
<tr><td align="center"><b>7</b></td><td>Falso Cimiento Corrido</td><td><code>FCC</code></td><td><code>FCC_500_-1500</code></td><td>Tipo: EST-SFN-500 (FZ)</td></tr>
<tr><td align="center"><b>8</b></td><td>Platea</td><td><code>PL</code></td><td><code>PL_500_-1000</code></td><td>Tipo: EST-SFN-500 (PL)</td></tr>
<tr><td align="center"><b>9</b></td><td>Pedestal</td><td><code>PED</code></td><td><code>PED_-1000_500</code></td><td>Tipo: 300x450, Material: f'c=280</td></tr>
<tr><td align="center"><b>10</b></td><td>Columna</td><td><code>CCA</code></td><td><code>CCA_-1000_-350</code></td><td>Tipo: 400x550, Material: f'c=280</td></tr>
<tr><td align="center"><b>11</b></td><td>Viga Cimentación</td><td><code>VC</code></td><td><code>VC_700_-700</code></td><td>Tipo: 150x700, Usage: Other</td></tr>
<tr><td align="center"><b>12</b></td><td>Losa de Piso</td><td><code>LP</code></td><td><code>LP_350_-250</code></td><td>Tipo: EST-FLO-MACIZA_350</td></tr>
<tr><td align="center"><b>13</b></td><td>Base de Concreto</td><td><code>BA</code></td><td><code>BA_200_100</code></td><td>Tipo: EST-SFN-200 (B)</td></tr>
<tr><td align="center"><b>14</b></td><td>Muro de Concreto</td><td><code>MC</code></td><td><code>MC_-1000_500</code></td><td>Tipo: EST-WAL-MC_250</td></tr>
<tr><td align="center"><b>15</b></td><td>Viga de Techo</td><td><code>VT</code></td><td><code>VT_400_0</code></td><td>Tipo: 250x400, Usage: Girder</td></tr>
<tr><td align="center"><b>16</b></td><td>Losa de Techo</td><td><code>LT</code></td><td><code>LT_250_0</code></td><td>Tipo: EST-FLO-MACIZA_250</td></tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-prefijos"></a>

## 🗂️ Resumen Rápido de Prefijos

<table>
<tr>
<th align="center">#</th>
<th align="center">Prefijo</th>
<th>Categoría</th>
<th>Geometría CAD</th>
<th>Formato</th>
<th>Material</th>
</tr>
<tr><td align="center">1</td><td align="center"><code>EJE/EJES</code></td><td>Grid</td><td>Línea / Polilínea abierta</td><td><code>EJE</code> o <code>EJES</code></td><td>—</td></tr>
<tr><td align="center">2</td><td align="center"><code>ZR</code></td><td>Zapata Regular</td><td>Polilínea cerrada rectangular</td><td><code>ZR_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">3</td><td align="center"><code>FZR</code></td><td>Falsa Zapata Regular</td><td>Polilínea cerrada rectangular</td><td><code>FZR_[PERALTE]_[OFFSET]</code></td><td>f'c=100</td></tr>
<tr><td align="center">4</td><td align="center"><code>ZC</code></td><td>Zapata Combinada</td><td>Polilínea cerrada (forma libre)</td><td><code>ZC_[ID]_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">5</td><td align="center"><code>FZC</code></td><td>Falsa Zapata Combinada</td><td>Polilínea cerrada (forma libre)</td><td><code>FZC_[PERALTE]_[OFFSET]</code></td><td>f'c=100</td></tr>
<tr><td align="center">6</td><td align="center"><code>CC</code></td><td>Cimiento Corrido</td><td>Polilínea cerrada</td><td><code>CC_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">7</td><td align="center"><code>FCC</code></td><td>Falso Cimiento Corrido</td><td>Polilínea cerrada</td><td><code>FCC_[PERALTE]_[OFFSET]</code></td><td>f'c=100</td></tr>
<tr><td align="center">8</td><td align="center"><code>PL</code></td><td>Platea de Cimentación</td><td>Polilínea cerrada</td><td><code>PL_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">9</td><td align="center"><code>PED</code></td><td>Pedestal</td><td>Polilínea cerrada rectangular</td><td><code>PED_[BASE_OFFSET]_[TOP_OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">10</td><td align="center"><code>CCA</code></td><td>Columna</td><td>Polilínea cerrada rectangular</td><td><code>CCA_[BASE_OFFSET]_[TOP_LVL_OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">11</td><td align="center"><code>VC</code></td><td>Viga Cimentación</td><td>Línea o Rect. cerrado</td><td><code>VC_[PERALTE]_[Z_OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">12</td><td align="center"><code>LP</code></td><td>Losa de Piso</td><td>Polilínea cerrada</td><td><code>LP_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">13</td><td align="center"><code>BA</code></td><td>Base de Concreto</td><td>Polilínea cerrada</td><td><code>BA_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">14</td><td align="center"><code>MC</code></td><td>Muro de Concreto</td><td>Línea o Rect. cerrado</td><td><code>MC_[BASE_OFFSET]_[TOP_OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">15</td><td align="center"><code>VT</code></td><td>Viga de Techo</td><td>Línea o Rect. cerrado</td><td><code>VT_[PERALTE]_[Z_OFFSET]</code></td><td>f'c=280</td></tr>
<tr><td align="center">16</td><td align="center"><code>LT</code></td><td>Losa de Techo</td><td>Polilínea cerrada</td><td><code>LT_[PERALTE]_[OFFSET]</code></td><td>f'c=280</td></tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-ejes"></a>

## 📍 1. EJES (Grid)

```
EJE                    # Todos los ejes en una sola capa
                       # Verticales (izq. a der.): 1.A, 1.B, 1.C, 1.D ...
                       # Horizontales (abajo-arriba): 1.1, 1.2, 1.3, 1.4 ...
                       # NOTA: El prefijo "1." evita conflictos con ejes existentes
```

También se acepta la capa con nombre `EJES` (con S al final).

> Solo se soporta el formato auto-nombrado. Las líneas/polilíneas abiertas en la capa se clasifican como verticales u horizontales y se nombran automáticamente.

---

<a id="sec-zr"></a>

## 🏠 2. ZAPATA REGULAR

**Structural Foundation - Isolated** | Familia: `EST-SFN-Zapata_4_lados` | Material: `CONCRETO f'c=280` | Mark: `ZAPATA REGULAR`

```
ZR_[PERALTE]_[OFFSET]

Ejemplos:
  ZR_700_-800     Peralte 700mm, offset -800mm
  ZR_500_-600     Largo y Ancho se detectan de la polyline
```

---

<a id="sec-fzr"></a>

## 🏠 3. FALSA ZAPATA REGULAR

**Structural Foundation - Isolated** | Familia: `EST-SFN-Falsa Zapata_4_Lados` | Material: `CONCRETO f'c=100` | Mark: `FALSA ZAPATA`

```
FZR_[PERALTE]_[OFFSET]

Ejemplos:
  FZR_700_-800    Peralte 700mm, offset -800mm
```

---

<a id="sec-zc"></a>

## 🏗️ 4. ZAPATA COMBINADA

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (ZC-[ID])` | Material: `CONCRETO f'c=280` | Mark: `ZAPATA COMBINADA`

```
ZC_[ID]_[PERALTE]_[OFFSET]

Ejemplos:
  ZC_01_700_-1000    Tipo: EST-SFN-700 (ZC-01)
```

---

<a id="sec-fzc"></a>

## 🏗️ 5. FALSA ZAPATA COMBINADA

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (FZ)` | Material: `CONCRETO f'c=100` | Mark: `FALSA ZAPATA`

```
FZC_[PERALTE]_[OFFSET]

Ejemplos:
  FZC_500_-1500   Tipo: EST-SFN-500 (FZ), offset -1500mm
```

---

<a id="sec-cc"></a>

## 🏗️ 6. CIMIENTO CORRIDO

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (CC)` | Material: `CONCRETO f'c=280` | Mark: `CIMIENTO CORRIDO`

```
CC_[PERALTE]_[OFFSET]

Ejemplos:
  CC_500_-1000    Tipo: EST-SFN-500 (CC), offset -1000mm
```

---

<a id="sec-fcc"></a>

## 🏗️ 7. FALSO CIMIENTO CORRIDO

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (FZ)` | Material: `CONCRETO f'c=100` | Mark: `FALSO CIMIENTO`

```
FCC_[PERALTE]_[OFFSET]

Ejemplos:
  FCC_500_-1500   Tipo: EST-SFN-500 (FZ), offset -1500mm
```

---

<a id="sec-pl"></a>

## 🏗️ 8. PLATEA DE CIMENTACIÓN

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (PL)` | Material: `CONCRETO f'c=280` | Mark: `PLATEA DE CIMENTACION`

```
PL_[PERALTE]_[OFFSET]

Ejemplos:
  PL_700_-600     Tipo: EST-SFN-700 (PL), offset -600mm
```

---

<a id="sec-ped"></a>

## 🏛️ 9. PEDESTAL

**Structural Columns** | Familia: `EST-SCL-Concreto_[]` | Material: `CONCRETO f'c=280` | Mark: `PEDESTAL CONCRETO`

```
PED_[BASE_OFFSET]_[TOP_OFFSET]

Ejemplos:
  PED_-1000_500     Base offset -1000mm, top offset +500mm
                    b y h se detectan de la polyline
```

---

<a id="sec-cca"></a>

## 🏛️ 10. COLUMNA

**Structural Columns** | Familia: `EST-SCL-Concreto_[]` | Material: `CONCRETO f'c=280` | Mark: `COLUMNA CONCRETO`

```
CCA_[BASE_OFFSET]_[TOP_LEVEL_OFFSET]

Ejemplos:
  CCA_-1000_-350    Base offset -1000mm, top level offset -350mm
                    b y h se detectan de la polyline
```

> ✅ Si se selecciona **nivel superior**, la columna se conecta y el segundo parámetro se aplica como offset relativo al nivel superior.
> ⚠️ Si **no** se selecciona nivel superior, la columna queda **Unconnected** con altura predeterminada 3000 mm.

---

<a id="sec-vc"></a>

## 🔩 11. VIGA DE CIMENTACIÓN

**Structural Framing** | Familia: `EST-SFR-Concreto_[]` | Material: `CONCRETO f'c=280` | Mark: `VIGA DE CIMENTACION`

```
VC_[PERALTE]_[Z_OFFSET]

Ejemplos:
  VC_700_-700    Peralte 700mm, z-offset -700mm
                 Ancho (b) se detecta de la polyline rectangular
```

> 📌 **Structural Usage:** `Other` por defecto

---

<a id="sec-lp"></a>

## 🧱 12. LOSA DE PISO

**Floor** | Tipo Revit: `EST-FLO-MACIZA_[PERALTE]` | Material: `CONCRETO f'c=280` | Mark: `LOSA DE PISO`

```
LP_[PERALTE]_[OFFSET]

Ejemplos:
  LP_350_-250    Tipo: EST-FLO-MACIZA_350, offset -250mm
```

> ✅ Soporta aberturas internas (polilíneas cerradas dentro del contorno)

---

<a id="sec-ba"></a>

## 🧱 13. BASE DE CONCRETO

**Structural Foundation - Slab** | Tipo Revit: `EST-SFN-[PERALTE] (B)` | Material: `CONCRETO f'c=280` | Mark: `BASE DE CONCRETO`

```
BA_[PERALTE]_[OFFSET]

Ejemplos:
  BA_200_100     Tipo: EST-SFN-200 (B), offset +100mm sobre nivel general
  BA_500_0       Tipo: EST-SFN-500 (B), offset 0mm
```

> 📌 Se crea como Foundation Slab. Se crea **después de la losa de piso** en el orden de creación.

---

<a id="sec-mc"></a>

## 🧱 14. MURO DE CONCRETO

**Wall** | Tipo Revit: `EST-WAL-MC_[ESPESOR]` | Material: `CONCRETO f'c=280` | Mark: `MURO CONCRETO`

```
MC_[BASE_OFFSET]_[TOP_OFFSET]

Ejemplos:
  MC_-1000_500    Base offset -1000mm, top offset +500mm
                  Espesor y largo se detectan desde la polyline rectangular
```

> ⚠️ Se aplica automáticamente Disallow Join en ambos extremos

---

<a id="sec-vt"></a>

## 🔩 15. VIGA DE TECHO

**Structural Framing** | Familia: `EST-SFR-Concreto_[]` | Material: `CONCRETO f'c=280` | Mark: `VIGA DE TECHO`

```
VT_[PERALTE]_[Z_OFFSET]

Ejemplos:
  VT_400_0       Peralte 400mm, z-offset 0mm respecto al nivel superior
```

> ⚠️ **Requiere nivel superior** para crearse. 📌 **Structural Usage:** `Girder` por defecto

---

<a id="sec-lt"></a>

## 🧱 16. LOSA DE TECHO

**Floor - Nivel Superior** | Tipo Revit: `EST-FLO-MACIZA_[PERALTE]` | Material: `CONCRETO f'c=280` | Mark: `LOSA DE TECHO`

```
LT_[PERALTE]_[OFFSET]

Ejemplos:
  LT_250_0       Tipo: EST-FLO-MACIZA_250, offset 0mm sobre nivel superior
```

> 📌 Se posiciona en el **nivel superior** seleccionado. Requiere nivel superior válido. ✅ Soporta aberturas internas.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

## ⚠️ Notas Importantes

### ⚠️ Advertencias Normales de Revit

| Advertencia | Explicación |
|-------------|-------------|
| **Mark duplicado** | Todos los elementos de la misma categoría tienen el mismo Mark. Esto es intencional. |
| **Structural Usage cambiado** | Revit recalcula automáticamente el Structural Usage basándose en geometría y conexiones. |

### 🔗 Link CAD Movido

- Link movido/rotado: ✅ soportado
- Bloques anidados múltiples niveles: ✅ soportado
- True North aplicado: ✅ soportado

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

## 📦 Instalación

### 💻 Requisitos

- 🏢 Autodesk Revit 2021, 2022, 2023, 2024, 2025 o 2026
- ⚙️ .NET Framework 4.8 (Revit 2021–2024) o .NET 8.0 (Revit 2025–2026)

### 🔧 Compilación desde Código Fuente

```bash
git clone https://github.com/jxalan/Cad_Modeler_Lite.git
cd Cad_Modeler_Lite
# Abrir en Visual Studio 2022+
# Seleccionar configuración: Debug R24
# Compilar (F6)
```

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

## 🚀 Uso del Plugin

<table>
<tr><th align="center">Paso</th><th>Acción</th></tr>
<tr><td align="center">1️⃣</td><td>📂 En Revit: <b>Insert</b> → <b>Link CAD</b> → Seleccionar DWG</td></tr>
<tr><td align="center">2️⃣</td><td>🎮 Ir a la pestaña <b>CAD Modeler</b> → Clic en <b>Crear desde CAD</b></td></tr>
<tr><td align="center">3️⃣</td><td>✅ Seleccionar Link(s) CAD con checkboxes</td></tr>
<tr><td align="center">4️⃣</td><td>📏 Seleccionar Nivel Base y Nivel Superior (opcional)</td></tr>
<tr><td align="center">5️⃣</td><td>🔍 Revisar resumen de detección</td></tr>
<tr><td align="center">6️⃣</td><td>⚡ Clic en <b>CREAR</b></td></tr>
<tr><td align="center">7️⃣</td><td>📊 Revisar resultado y exportar log si es necesario</td></tr>
</table>

---

<a id="sec-familias"></a>

## 🏗️🔩🧱🏛️ Familias Requeridas

### 📦 Familias Cargables

<table>
<tr><th>Categoría</th><th>Familia</th></tr>
<tr><td>🏠 Zapata Regular</td><td><code>EST-SFN-Zapata_4_lados</code></td></tr>
<tr><td>🏠 Falsa Zapata Regular</td><td><code>EST-SFN-Falsa Zapata_4_Lados</code></td></tr>
<tr><td>🏛️ Columna / Pedestal</td><td><code>EST-SCL-Concreto_[]</code></td></tr>
<tr><td>🔩 Viga</td><td><code>EST-SFR-Concreto_[]</code></td></tr>
</table>

> 📌 **Nota:** `[]` representa el carácter Unicode U+25A1 (cuadrado blanco □)

### 🔧 Familias de Sistema (se duplican automáticamente)

<table>
<tr><th>Categoría</th><th>Prefijo de Tipo</th></tr>
<tr><td>Zapata Combinada, Cimiento, Platea, Base Concreto</td><td><code>EST-SFN-</code></td></tr>
<tr><td>Losa</td><td><code>EST-FLO-MACIZA_</code></td></tr>
<tr><td>Muro</td><td><code>EST-WAL-MC_</code></td></tr>
</table>

---

<a id="sec-config"></a>

## ⚙️ Configuración

```yaml
altura_columna_unconnected: 3000    # mm
tolerancia_redondeo:         0.5    # mm
longitud_minima:             10     # mm
longitud_maxima_alerta:   500000    # mm (500 m)
discrepancia_dimensiones:    10     # %
comments_default:        "ESTRUCTURAS"
material_regular:        "CONCRETO f'c=280"
material_falso:          "CONCRETO f'c=100"
```

---

<a id="sec-estructura"></a>

## 📁 Estructura del Proyecto

```
Cad_Modeler_Lite/
+-- Application.cs
+-- Commands/
¦   +-- CadModelerLiteCommand.cs    (v5.1: 16 categorías)
¦   +-- StartupCommand.cs
+-- Views/
¦   +-- CadLinkSelectionWindow.xaml
¦   +-- CadLinkSelectionWindow.xaml.cs
+-- Services/
¦   +-- CadReaderService.cs
¦   +-- LayerParserService.cs       (v5.1: 17 prefijos incl. BA)
¦   +-- TypeResolverService.cs
¦   +-- ElementCreatorService.cs    (v5.1: CreateConcreteBases)
¦   +-- GeometryAnalyzerService.cs
¦   +-- UnitService.cs
+-- Models/
¦   +-- LayerMapping.cs
¦   +-- CreationResult.cs           (16 contadores)
¦   +-- ElementCategory.cs          (16 categorías + Unknown)
+-- Resources/
    +-- FamilyConfig.cs
```

---

<a id="sec-contribuir"></a>

## 🤝 Contribuciones

1. 🍴 Haz un fork del proyecto
2. 🌿 Crea una rama: `git checkout -b feature/NuevaCaracteristica`
3. 💾 Realiza el commit: `git commit -m 'Add: NuevaCaracteristica'`
4. 🚀 Sube los cambios: `git push origin feature/NuevaCaracteristica`
5. 🔍 Abre un Pull Request

---

<a id="sec-comparacion"></a>

## 📊 Comparación: Manual vs. Automatizado

> **Proyecto típico:** 150+ elementos estructurales (zapatas, columnas, vigas, losas, muros, bases)

<table>
<tr>
<th width="50%">❌ Método Manual</th>
<th width="50%">✅ CAD Modeler Lite</th>
</tr>
<tr>
<td>

| Etapa | Tiempo |
|-------|--------|
| 📰 Preparación CAD | 2 horas |
| 🏛️ Modelado Cimentación | 5 horas |
| 🧱 Modelado Losa/Base | 2 horas |
| 🏛️ Modelado Superestructura | 5 horas |
| **Total** | **14 horas** |

</td>
<td>

| Etapa | Tiempo |
|-------|--------|
| 📰 Preparación CAD (organizar capas) | 2 horas |
| ⚡ Plugin + Revisión/ajuste | 0.75 horas |
| **Total** | **2.75 horas** |

</td>
</tr>
</table>

### 💰 Ahorro por Proyecto

<table>
<tr>
<td align="center"><b>11.25 horas</b><br><sub>⏱️ Tiempo Ahorrado</sub></td>
<td align="center"><b>80 %</b><br><sub>📈 Reducción de Tiempo</sub></td>
<td align="center"><b>˜ USD 394</b><br><sub>💰 Ahorro a 35 USD/h</sub></td>
<td align="center"><b>˜ USD 563</b><br><sub>💰 Ahorro a 50 USD/h</sub></td>
</tr>
</table>

> El ahorro **no** se limita al plano de cimentaciones. Abarca la automatización completa de: planos de cimentación (zapatas, cimientos, plateas, pedestales), losa de piso, bases de concreto, vigas y losas de techo, muros estructurales, y las elevaciones/secciones derivadas de ese modelo.
>
> **Tarifa de referencia:** 35 USD/h (rango 30–50 USD/h según encuestas salariales 2024 para modeladores BIM con experiencia en estructuras). Los valores representan el costo real hora para la empresa, incluyendo cargas sociales y overhead.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-roi"></a>

## 📈 Análisis Económico

> 💡 **Un modelador BIM con CAD Modeler Lite recupera la licencia anual en solo 1.2 proyectos.** Con una carga típica de 3 proyectos/mes, la inversión se paga en **˜ 2 semanas** y genera un retorno anual de **˜ +2,850 %** — automatizando cimentaciones, losas, bases, columnas, vigas, muros y todas las vistas estructurales derivadas.

---

### 📊 Supuestos de Productividad

| Concepto | Valor |
|----------|-------|
| Proyecto típico | 150+ elementos (zapatas, cols., vigas, losas, muros, bases) |
| Método manual | 2 h prep CAD + 12 h modelado = **14 h/proyecto** |
| Con CAD Modeler Lite | 2 h prep CAD + 0.75 h plugin/revisión = **2.75 h/proyecto** |
| **Horas ahorradas** | **11.25 h/proyecto (80 %)** |
| Carga de trabajo tipo | 3 proyectos/mes por modelador |

> 💡 El ahorro **tiende a aumentar** en proyectos donde el plugin se usa en todas las vistas estructurales (cimentación, losa de piso, bases, elevaciones, secciones), especialmente en estructuras predominantemente de concreto o mixtas.

---

### 💵 Tarifa de Referencia — Consenso 2024

Según encuestas salariales y reportes de honorarios BIM 2024 (Latinoamérica e internacionales), el **costo real por hora** de un modelador BIM estructural con experiencia se sitúa entre **30 y 50 USD/h** cuando se consideran:

- Salario neto del profesional
- Cargas sociales y laborales (30–50 % adicional)
- Licencias de software (Revit, AutoCAD)
- Overhead operativo (equipos, oficina, gestión)

| Componente | Rango estimado |
|------------|----------------|
| Salario neto modelador BIM (Latam/Internacional) | 15 – 30 USD/h |
| Cargas sociales + beneficios | 5 – 12 USD/h |
| Licencias Revit + AutoCAD (prorrateado) | 3 – 5 USD/h |
| Overhead operativo | 2 – 5 USD/h |
| **Costo total empresa** | **30 – 50 USD/h** |

> 💡 Para el análisis se usa **35 USD/h** como valor de referencia (mediana del rango). Esto es coherente con tarifas de servicios de modelado BIM subcontratados ($25–50/h) reportadas por consultoras y plataformas internacionales.

---

### 💰 Escenario Base — 1 Modelador BIM (35 USD/h)

<table>
<tr>
<td align="center" width="25%">

**Por proyecto**
11.25 h × $35/h
### ˜ USD 394

</td>
<td align="center" width="25%">

**Mensual**
$394 × 3 proy.
### ˜ USD 1,181

</td>
<td align="center" width="25%">

**Anual**
$1,181 × 12
### ˜ USD 14,175

</td>
<td align="center" width="25%">

**ROI Anual**
($14,175 - $480) / $480
### ˜ +2,853 %

</td>
</tr>
</table>

```
📌 Resumen rápido:
   Inversión anual (1 licencia):   USD 480
   Ahorro anual (1 modelador):     USD 14,175
   Retorno neto:                   USD 13,695
   ROI:                            ˜ +2,853 %
   Payback:                        ˜ 1.2 proyectos (˜ 2 semanas)
   Horas liberadas al año:         405 horas
```

---

### 📊 Comparativa por Rango de Tarifa

| Escenario | Tarifa (USD/h) | Ahorro/proyecto | Ahorro anual (3 proy/mes) | ROI | Payback |
|-----------|----------------|-----------------|---------------------------|-----|---------|
| Tarifa baja (junior/Latam) | 30 | ˜ **USD 338** | ˜ **USD 12,150/año** | ˜ **+2,431 %** | ˜ 2 semanas |
| **Tarifa referencia** | **35** | ˜ **USD 394** | ˜ **USD 14,175/año** | ˜ **+2,853 %** | **˜ 2 semanas** |
| Tarifa media-alta | 40 | ˜ **USD 450** | ˜ **USD 16,200/año** | ˜ **+3,275 %** | ˜ 1.5 semanas |
| Tarifa alta (senior/especializado) | 50 | ˜ **USD 563** | ˜ **USD 20,250/año** | ˜ **+4,119 %** | ˜ 1 semana |

> Todos los escenarios usan la **licencia anual individual de USD 480/año**. Incluso con la tarifa más baja del rango (30 USD/h), el plugin genera **más de USD 12,000/año** de ahorro por modelador y se paga en **menos de 3 semanas** de uso.

---

### 👥 Impacto por Tamaño de Equipo (35 USD/h)

<table>
<tr>
<th>👥 Equipo</th>
<th>Ahorro Anual</th>
<th>Inversión</th>
<th>ROI</th>
<th>Horas Liberadas</th>
</tr>
<tr>
<td><b>1 modelador</b> <br><sub>Freelance / estudio pequeño</sub></td>
<td align="center"><b>USD 14,175</b></td>
<td align="center">USD 480</td>
<td align="center"><b>+2,853 %</b></td>
<td align="center">405 h/año</td>
</tr>
<tr>
<td><b>3 modeladores</b> <br><sub>Estudio mediano</sub></td>
<td align="center"><b>USD 42,525</b></td>
<td align="center">USD 1,440</td>
<td align="center"><b>+2,853 %</b></td>
<td align="center">1,215 h/año</td>
</tr>
<tr>
<td><b>5 modeladores</b> <br><sub>Empresa mediana</sub></td>
<td align="center"><b>USD 70,875</b></td>
<td align="center">USD 2,400</td>
<td align="center"><b>+2,853 %</b></td>
<td align="center">2,025 h/año<br><sub>˜ 1 FTE adicional</sub></td>
</tr>
<tr>
<td><b>10 modeladores</b> <br><sub>Empresa grande</sub></td>
<td align="center"><b>USD 141,750</b></td>
<td align="center">USD 4,800</td>
<td align="center"><b>+2,853 %</b></td>
<td align="center">4,050 h/año<br><sub>˜ 2 FTE adicionales</sub></td>
</tr>
</table>

> **5 modeladores** liberan **2,025 horas/año** — el equivalente a contratar **1 empleado adicional a tiempo completo**. Con 10 modeladores, el ahorro anual supera los **USD 140,000** con una inversión de solo **USD 4,800**.

---

### 📈 Proyección Acumulada a 3 Años (1 modelador, 35 USD/h)

| Año | Inversión acum. | Ahorro acum. | Retorno neto acum. |
|-----|-----------------|--------------|---------------------|
| **Año 1** | USD 480 | USD 14,175 | **+ USD 13,695** |
| **Año 2** | USD 960 | USD 28,350 | **+ USD 27,390** |
| **Año 3** | USD 1,440 | USD 42,525 | **+ USD 41,085** |

> En 3 años, **un solo modelador** genera más de **USD 41,000 de ahorro neto** con una inversión total de **USD 1,440** en licencias.

---

### 📈 Proyección Acumulada a 3 Años (5 modeladores, 35 USD/h)

| Año | Inversión acum. | Ahorro acum. | Retorno neto acum. | Horas liberadas acum. |
|-----|-----------------|--------------|---------------------|------------------------|
| **Año 1** | USD 2,400 | USD 70,875 | **+ USD 68,475** | 2,025 h |
| **Año 2** | USD 4,800 | USD 141,750 | **+ USD 136,950** | 4,050 h |
| **Año 3** | USD 7,200 | USD 212,625 | **+ USD 205,425** | 6,075 h |

> En 3 años, un equipo de 5 modeladores acumula **más de USD 205,000 en ahorro neto** y libera **6,075 horas** de trabajo que pueden destinarse a más proyectos, coordinación o revisión de calidad.

---

### 🎯 Valor Estratégico — Más Allá del Ahorro Directo

El plugin automatiza el grueso del modelado estructural de **estructuras de concreto**: cimentaciones, pedestales, columnas, vigas, losas y muros. En **estructuras mixtas (concreto + acero)** cubre prácticamente todo el subsistema de concreto (cobertura ~70–95 %), reduciendo el tiempo necesario para complementar con perfiles metálicos.

Al generar automáticamente los elementos que alimentan **planos de cimentación, losa de piso, bases, elevaciones y secciones estructurales**, el impacto va más allá del ahorro directo:

- 🔄 **Menor tiempo de coordinación** entre disciplinas
- ✅ **Eliminación de errores** por digitación manual de dimensiones y posiciones
- ⚡ **Respuesta inmediata ante cambios de diseño** — actualizar el DWG y reejecutar
- 📊 **Mayor capacidad de producción** de planos estructurales por parte del equipo
- 📈 **Ventaja competitiva** — entregar propuestas BIM en menos tiempo que la competencia
- 🔧 **Escalabilidad** — el mismo plugin funciona igual con 1 o con 50 proyectos al mes

---

> **Nota metodológica:** La tarifa de 35 USD/h representa el costo real por hora de un modelador BIM estructural para la empresa (salario + cargas + licencias + overhead), basado en encuestas de honorarios BIM en Latinoamérica (2024), listas comparativas internacionales y reportes de plataformas de empleo. El rango real oscila entre 30–50 USD/h según mercado, seniority y tipo de contratación. Todos los cálculos son conservadores para proyectos donde el concreto domina el volumen de elementos.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-precios"></a>

## 💲 Estrategia de Precios

### Modelos de Licenciamiento

<table>
<tr>
<th width="33%">📅 Licencia Anual</th>
<th width="33%">💼 Licencia Flotante</th>
<th width="33%">🎓 Académica</th>
</tr>
<tr>
<td align="center">

**$480 USD**
<br><sub>por usuario / año</sub>

</td>
<td align="center">

**$800 USD**
<br><sub>por licencia concurrente / año</sub>

</td>
<td align="center">

**$192 USD**
<br><sub>60% descuento</sub>

</td>
</tr>
<tr>
<td>

- ✅ 16 categorías de elementos
- 🔄 Updates automáticos
- 📧 Soporte email
- 🗓️ Sin compromiso anual

</td>
<td>

- 👥 Equipos ilimitados
- ⚡ Uso simultáneo
- 🖥️ Gestión centralizada
- 🌟 Soporte prioritario

</td>
<td>

- 🎓 Universidades
- ✅ Funcionalidad completa
- 📚 Licencia educativa

</td>
</tr>
</table>

### 💰 Descuentos por Volumen

| Licencias | Descuento |
|:---------:|:---------:|
| 2–5 | 10% OFF |
| 6–10 | **20% OFF** |
| 11+ | 30% OFF |

> Precios sujetos a revisión. Contactar para cotizaciones corporativas.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-roadmap"></a>

## 🗺️ Hoja de Ruta

### ✅ Fase Actual: Estructuras — Cimentación + Superestructura (2025–2026)

- 16 categorías de elementos
- Multi-link CAD
- Material estructural automático
- Soporte Revit 2021–2026

### 🔧 Fase 2: Extensión de Estructuras (2026)

| Elemento | Estado |
|----------|--------|
| Losas con aberturas complejas | Viable |
| Vigas inclinadas | Viable |

### 🏗️ Fase 3: Arquitectura (2027)

| Elemento | Estado |
|----------|--------|
| Muros arquitectónicos | Viable |
| Puertas y ventanas | Viable |

### 🤖 Fase 4: IA y Automatización Avanzada (2028+)

| Elemento | Estado |
|----------|--------|
| Detección IA de elementos | En investigación |
| Cloud processing | En investigación |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-glosario"></a>

## 📖 Glosario

<table>
<tr><th width="25%">Término</th><th>Definición</th></tr>
<tr><td><b>BIM</b></td><td><i>Building Information Modeling</i> — Proceso de creación y gestión de información digital de edificios con modelado 3D y datos integrados.</td></tr>
<tr><td><b>CAD</b></td><td><i>Computer-Aided Design</i> — Software de diseño 2D en formato DWG/DXF con geometría sin información paramétrica.</td></tr>
<tr><td><b>LOD</b></td><td><i>Level of Development</i> — Nivel de desarrollo del modelo BIM (100–500) que indica detalle y confiabilidad.</td></tr>
<tr><td><b>Revit API</b></td><td>Interfaz de programación para crear plugins personalizados en Autodesk Revit usando C#.</td></tr>
<tr><td><b>Layer / Capa</b></td><td>Sistema de organización en CAD. Cada capa contiene elementos con nomenclatura estructurada que el plugin interpreta.</td></tr>
<tr><td><b>ROI</b></td><td><i>Return on Investment</i> — Porcentaje de rentabilidad: (Ganancia - Inversión) / Inversión × 100 %</td></tr>
<tr><td><b>Family Type</b></td><td>En Revit, define características paramétricas de un elemento (dimensiones, materiales).</td></tr>
<tr><td><b>Zapata</b></td><td>Elemento de cimentación que distribuye cargas verticales al terreno. Puede ser aislada, combinada o corrida.</td></tr>
<tr><td><b>Parser</b></td><td>Componente que analiza y extrae información estructurada de datos (ej.: nombres de capas CAD).</td></tr>
<tr><td><b>Peralte</b></td><td>Altura o espesor de un elemento estructural (zapata, losa, viga). Se especifica en mm en el nombre del layer.</td></tr>
<tr><td><b>Offset</b></td><td>Desplazamiento vertical respecto al nivel de referencia. Negativo = debajo del nivel; positivo = arriba del nivel.</td></tr>
<tr><td><b>Foundation Slab</b></td><td>Familia de sistema en Revit para elementos de cimentación tipo losa (zapatas combinadas, cimientos, plateas, bases).</td></tr>
</table>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-historial"></a>

## 📅 Historial de Versiones

> **Última actualización:** Enero 2025 | [Ver changelog completo](CHANGELOG.md)

### Comparación de Versiones

<table>
<tr>
<th width="33%">v5.1 (Actual)</th>
<th width="33%">v5.0</th>
<th width="33%">v1.0.30</th>
</tr>
<tr>
<td>

- ✅ **16 categorías** (nueva: BA)
- ✅ Solo Formato 1 para ejes
- ✅ Base de concreto restaurada
- ✅ 0 warnings compilación

</td>
<td>

- ⚠️ 15 categorías
- ⚠️ 2 formatos para ejes
- ❌ Sin base de concreto
- Prefijos v5.0

</td>
<td>

- ✅ 15 categorías
- ✅ Multi-selección Links CAD
- ✅ TopLevelOffset
- ✅ Diálogo WPF checkboxes

</td>
</tr>
</table>

### 🔖 Versión Actual: 5.1.0

- **16 categorías de elementos:** EJE, ZR, FZR, ZC, FZC, CC, FCC, PL, PED, CCA, VC, LP, BA, MC, VT, LT
- **Restaurada Base de Concreto (BA):** Prefijo `BA`, tipo `EST-SFN-[PERALTE] (B)`, creada después de losa de piso
- **Solo Formato 1 para ejes:** Eliminado formato nombrado (EJE_A); solo auto-nombrado (EJE/EJES)
- **0 warnings de compilación**

### Versiones Anteriores

<details>
<summary><b>v5.0.0 (25 Ene 2025)</b> — Materiales estructurales, prefijos simplificados</summary>

- **15 categorías de elementos** (nuevas: FZR, FZC, FCC)
- **Material estructural:** f'c=280 para regulares, f'c=100 para falsos
- **Prefijos renombrados:** Z→ZR, P→PED, C→CCA, V→VT, M→MC
- **Solo un formato por categoría**

</details>

<details>
<summary><b>v1.0.30 (24 Ene 2025)</b> — Multi-selección Links CAD + Niveles mejorados</summary>

- Diálogo WPF con checkboxes para seleccionar links
- Selección de nivel superior siempre visible si aplica
- Offset relativo a nivel superior para columnas, vigas y losas de techo

</details>

<details>
<summary><b>Historial de Desarrollo (v1.0.10–v1.0.27)</b></summary>

Releases de desarrollo interno. Ver [CHANGELOG.md](CHANGELOG.md) para detalles.

</details>

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-licencia"></a>

## ⚖️ Licencia

Este proyecto está licenciado bajo la **Licencia MIT**. Consulta el archivo [LICENSE](LICENSE) para más detalles.

Copyright (c) 2025 [jxalan](https://github.com/jxalan)

> 📌 El código fuente en este repositorio se distribuye bajo los términos de la licencia MIT. El uso comercial con soporte y actualizaciones garantizadas requiere la adquisición de una licencia comercial válida.

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<a id="sec-enlaces"></a>

## 🔗 Enlaces Útiles

| Recurso | Descripción |
|---------|-------------|
| 🐛 [GitHub Issues](https://github.com/jxalan/Cad_Modeler_Lite/issues) | Reportar problemas |
| 📊 [Especificación Técnica](docs/especificaciones/ESPECIFICACION_TECNICA.md) | Especificaciones técnicas detalladas |
| 🛠️ [Guía de Desarrollo](docs/dev/INSTRUCCIONES_DESARROLLO.md) | Instrucciones para desarrolladores |
| 📖 [Guía Técnica](Ref/doc/GUIA_TECNICA_CAD_MODELER_LITE.md) | Guía técnica consolidada de Revit API |
| 📝 [CHANGELOG.md](CHANGELOG.md) | Historial de cambios completo |
| 🌐 [Revit API Docs](https://www.revitapidocs.com/) | Documentación de Revit API |
| 📝 [The Building Coder](https://jeremytammik.github.io/tbc/a/) | Blog de Jeremy Tammik — Revit API |
| ⭐ [Nice3point Revit Templates](https://github.com/Nice3point/RevitTemplates) | Plantilla base del proyecto |

<div align="right">

[![VOLVER ARRIBA](https://img.shields.io/badge/-VOLVER_ARRIBA-blue?style=flat-square&labelColor=555555)](#top)

</div>

---

<div align="center">

**Desarrollado con ❤️ para la comunidad BIM**

[![Made with Love](https://img.shields.io/badge/Made%20with%20Love-for%20BIM-red?style=for-the-badge&logo=github&logoColor=white)](https://github.com/jxalan/Cad_Modeler_Lite)

</div>
