# EIR de Ejemplo — Ampliación Vial Corredor Norte Tramo 3

> **Referencia:** EIR-INF-2024-003 | **Revisión:** C01 | **Fecha:** 10/04/2024  
> **Tipo de Proyecto:** Infraestructura Vial  
> **Cliente:** Ministerio de Transportes — Dirección General de Carreteras

---

## 1. Información General del Proyecto

| Campo | Valor |
|-------|-------|
| Nombre | Ampliación Vial Corredor Norte — Tramo 3 |
| Organismo contratante | Ministerio de Transportes, Movilidad y Agenda Urbana |
| Unidad gestora | Dirección General de Carreteras — Demarcación Centro |
| Ubicación | Comunidad de Madrid — KM 14+200 a KM 22+800 (N-320A) |
| Longitud del tramo | 8,6 km |
| Tipología de obra | Infraestructura vial — ampliación a doble calzada |
| Presupuesto base lic. | 48.700.000 EUR (IVA incluido) |
| Plazo de ejecución | 36 meses desde acta de replanteo |
| Código expediente | MITT-DGC-CN-T3-2024 |

---

## 2. Propósito y Contexto BIM

El Ministerio exige el uso de metodología BIM conforme a lo establecido en la **Orden Circular 40/2019** del Ministerio de Fomento y a la **ISO 19650-2**.

**Objetivos principales del BIM:**
- Mejorar la coordinación entre los modelos de carretera, drenaje, estructuras, señalización y servicios afectados
- Generar información digital reutilizable para mantenimiento futuro
- Reducir incidencias en obra mediante detección temprana de interferencias con servicios existentes (gas, fibra óptica, red eléctrica)

---

## 3. Usos BIM Requeridos

### Obligatorios

| Código | Uso BIM |
|--------|---------|
| U01 | Topografía y replanteo digital — modelo de terreno existente (DTM) |
| U02 | Diseño geométrico 3D de trazado (alineaciones, perfiles, secciones) |
| U03 | Coordinación de diseño multidisciplinar (carretera, drenaje, estructuras) |
| U04 | Detección de interferencias con servicios existentes enterrados |
| U05 | Mediciones automatizadas desde modelo (movimiento de tierras, firmes) |
| U06 | Planificación 4D de fases constructivas y desviaciones de tráfico |
| U07 | Modelo as-built para transferencia a sistema de gestión de carreteras |

### Deseables

| Código | Uso BIM |
|--------|---------|
| U08 | Simulación de tráfico basada en geometría 3D del corredor |
| U09 | Análisis de visibilidad y seguridad vial |
| U10 | Generación automática de planos de replanteo desde modelo |

---

## 4. Software y Formatos

### 4.1 Software Autorizado

| Disciplina | Software |
|-----------|---------|
| Trazado, plataforma, drenaje | Autodesk Civil 3D 2024 |
| Estructuras (pasos inferiores, muros) | Autodesk Revit 2024 |
| Trazado (alternativa) | Bentley OpenRoads Designer |
| Federación y clash detection | Autodesk Navisworks Manage |
| Visualización y 4D | InfraWorks 2024 |

### 4.2 Formatos de Intercambio

| Formato | Uso |
|---------|-----|
| LandXML 1.2 | Intercambio de geometría de trazado y DTM |
| IFC 4x1 (IFC Alignment) | Modelos de infraestructura lineal |
| IFC 2x3 | Modelos de estructuras para coordinación |
| Shapefile / GeoJSON | Capas GIS de interferencias y servicios |
| PDF/A | Documentación técnica de entrega oficial |

### 4.3 Sistema de Referencia

- **Proyección:** ETRS89 UTM Zona 30N (EPSG:25830)
- **Altimetría:** Nivel medio del mar Alicante (NMMA)
- **Precisión mínima DTM:** Malla 0,5m x 0,5m con tolerancia ±5cm

---

## 5. Niveles de Información (LOD/LOI)

| Fase | LOD |
|------|-----|
| Proyecto básico | LOD 300 |
| Proyecto de construcción | LOD 350 |
| Fase ejecución obra | LOD 400 |
| Recepción provisional | LOD 500 |

**Parámetros LOI específicos:**

| Elemento | Parámetros LOI requeridos |
|---------|--------------------------|
| Firmes y pavimentos | Tipo de mezcla, espesor, CBR base, fecha ejecución |
| Obras de drenaje | Diámetro, material, pendiente, coordenadas de pozos |
| Estructuras (OD/OP) | Número de vigas, luz, canto, fecha hormigonado, resistencia |
| Señalización vertical | Código señal, reflectancia, fecha instalación, proveedor |
| Servicios afectados | Tipo, titular, coordenadas trazado, profundidad |

---

## 6. Common Data Environment (CDE)

| Campo | Valor |
|-------|-------|
| Plataforma CDE | Autodesk BIM 360 Docs (contratada por el Ministerio) |
| Administrador | DGC Tecnología |
| Estructura de carpetas | Según Manual de Gestión Documental DGC |

**Estados de revisión:**

| Estado | Descripción |
|--------|-------------|
| S0 | Work In Progress (WIP) |
| S1 | Shared for Coordination |
| S2 | Shared for Information |
| S3 | Shared for Approval |
| S4 | Published |
| S5 | Archived |

**Frecuencia de publicación:**
- Durante diseño: cada 30 días naturales
- Durante obra: cada 15 días naturales (coincidiendo con certificaciones)

---

## 7. Responsabilidades y Organización BIM

| Rol | Responsabilidad |
|-----|----------------|
| BIM Manager (contratista) | Interlocutor único con la DGC para BIM |
| BIM Coordinator (carretera) | Coordinación modelo vial y topografía |
| BIM Coordinator (estructuras) | Coordinación modelos de OD/OP y muros |
| BIM Modeler Civil 3D | Modelado de trazado, plataforma y drenaje |
| BIM Modeler Revit | Modelado de estructuras |
| BIM Information Manager (DGC) | Receptor y validador de todos los entregables |

---

## 8. Hitos de Entrega BIM

| Hito | Plazo | Descripción |
|------|-------|-------------|
| M0 | +30 días | BEP/PEB preliminar para aprobación DGC |
| M1 | +90 días | DTM levantamiento topo + modelo carretera LOD 200 |
| M2 | +180 días | Modelos LOD 300 todas las disciplinas + informe clash |
| M3 | +270 días | Modelos LOD 350 proyecto construcción completo |
| M4 | mensual | Actualización modelos as-built durante fase obra |
| M5 | Recepción | Modelo LOD 500 as-built + entrega GIS actualizado |

---

## 9. Requisitos de Coordinación con Servicios Existentes

| Servicio | Detalle |
|---------|---------|
| Gas Natural (Naturgy) | Gasoducto DN500 alta presión |
| Red eléctrica (REE) | Línea 220kV soterrada |
| Fibra óptica (Telefónica) | Ductos existentes |
| Abastecimiento (EMTMESA) | Colector Ø800mm paralelo al trazado |

- **Tolerancia mínima en modelos de servicios:** ±25cm
- Interferencias con separación libre menor de **1,0m** deben reportarse como hard clashes en informe mensual

---

## 10. Criterios de Aceptación y Penalizaciones

| Incumplimiento | Consecuencia |
|---------------|--------------|
| Retraso en publicación del BEP inicial (>15 días) | 0,05% del presupuesto/día |
| Modelos que no superen validación IFC en Solibri | Rechazo hasta corrección |
| Ausencia de actualización mensual de modelos as-built | Retención certificación |
| DTM con precisión inferior a la especificada | Repetición del levantamiento |

---

*EIR-INF-2024-003 — Rev C01 — Ministerio de Transportes, Movilidad y Agenda Urbana*
