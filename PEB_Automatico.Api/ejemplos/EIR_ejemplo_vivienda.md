# EIR de Ejemplo — Edificio Residencial Las Colinas

> **Referencia:** EIR-RES-2024-001 | **Revisión:** P02 | **Fecha:** 15/03/2024  
> **Tipo de Proyecto:** Edificación Residencial  
> **Cliente:** Promotora Mediterráneo S.A.

---

## 1. Información General del Proyecto

| Campo | Valor |
|-------|-------|
| Nombre | Edificio Residencial Las Colinas — Bloques A y B |
| Promotor / Cliente | Promotora Mediterráneo S.A. |
| Dirección obra | Calle Sierra Nevada 45, 28034 Madrid, España |
| Tipología | Edificación residencial plurifamiliar |
| Superficie total | 8.400 m² construidos (4.200 m² por bloque) |
| Número de viviendas | 48 unidades (24 por bloque), 2 plantas de sótano |
| Presupuesto estimado | 6.200.000 EUR |
| Fecha inicio obra | 01/09/2024 |
| Fecha entrega prevista | 30/06/2026 |
| Código CDE del proyecto | MED-RES-2024-LCO |

---

## 2. Propósito y Usos BIM Requeridos

### 2.1 Usos Obligatorios

- Coordinación de diseño multidisciplinar (arquitectura, estructura, MEP)
- Detección y resolución de interferencias (clash detection)
- Mediciones y presupuesto (quantity takeoff) para control de costes
- Planificación 4D vinculada al programa de obra
- Gestión de activos para comunidad de propietarios (Asset Management)

### 2.2 Usos Deseables

- Simulación energética basada en modelo BIM (IDA ICE o EnergyPlus)
- Visualización y renders para marketing y ventas
- Fabricación digital de elementos prefabricados de fachada

---

## 3. Entregables BIM y Formatos de Intercambio

### 3.1 Modelos Requeridos

| Disciplina | Software | Formato |
|-----------|---------|---------|
| Arquitectónico (ARQ) | Autodesk Revit 2024 | .rvt |
| Estructural (EST) | Autodesk Revit 2024 o Tekla Structures | .rvt |
| MEP Instalaciones | Autodesk Revit 2024 | .rvt |
| Modelo federado coordinación | Autodesk Navisworks Manage | .nwf |

### 3.2 Formatos de Intercambio Obligatorios

- **IFC 2x3** para coordinación entre disciplinas
- **IFC 4** para entrega final al cliente y gestión de activos
- **COBie** (UK formato .xlsx) en entrega final para O&M
- **PDF** para documentación contractual y aprobaciones

### 3.3 Nomenclatura de Archivos

```
Formato: [Cliente]-[Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Rev]
Ejemplo: MED-LCO-ARQ-MOD-BLOQ_A-C01.rvt
```

---

## 4. Niveles de Información Requeridos (LOD / LOI)

| Fase | LOD | Descripción |
|------|-----|-------------|
| Diseño básico | LOD 200 | Elementos con geometría aproximada |
| Licitación | LOD 350 | Elementos con conexiones e interfaces |
| Construcción | LOD 400 | Elementos con geometría de fabricación |
| Entrega final (as-built) | LOD 500 | Elementos verificados en obra con datos O&M |

**Parámetros LOI mínimos requeridos en entrega final:**
- Fabricante, modelo comercial, número de serie (equipos MEP)
- Fecha de instalación y garantía
- Programa de mantenimiento preventivo
- **Clasificación Uniclass 2015 obligatoria en todos los elementos**

---

## 5. Common Data Environment (CDE)

| Campo | Valor |
|-------|-------|
| Plataforma CDE | Autodesk BIM 360 Docs |
| Código de proyecto | MED-RES-2024-LCO |
| Administrador CDE | BIM Manager designado por contratista principal |
| Acceso cliente | Solo lectura en carpetas de entregables aprobados |

**Estados de publicación obligatorios (según ISO 19650-2):**

| Estado | Descripción |
|--------|-------------|
| WIP | Work In Progress — Solo acceso del autor |
| Shared | Disponible para revisión interna del equipo |
| Published | Aprobado para uso por otras disciplinas |
| Archived | Versión supersedida, solo consulta |

**Ciclo de publicación de modelos coordinados:** mensual (día 1 de cada mes)

---

## 6. Responsabilidades BIM

| Rol | Responsabilidad |
|-----|----------------|
| BIM Manager (BM) | Responsable global de la estrategia BIM. Punto de contacto con el cliente. |
| BIM Coordinator (BC) | Coordinación técnica entre disciplinas. Gestión CDE. Clash detection mensual. |
| BIM Modeler ARQ | Modelado y mantenimiento del modelo arquitectónico |
| BIM Modeler EST | Modelado y mantenimiento del modelo estructural |
| BIM Modeler MEP | Modelado y mantenimiento del modelo de instalaciones |

El cliente (Promotora Mediterráneo) designará un **BIM Information Manager** como punto de recepción y validación de entregables.

---

## 7. Hitos de Entrega BIM

| Hito | Fecha | Descripción |
|------|-------|-------------|
| Hito 1 | 30/09/2024 | Modelos LOD 200 disciplinas ARQ y EST para revisión cliente |
| Hito 2 | 15/12/2024 | Modelos LOD 300 federados + primer informe clash detection |
| Hito 3 | 28/02/2025 | Modelos LOD 350 para licitación + planificación 4D |
| Hito 4 | 30/06/2025 | Modelos LOD 400 disciplinas para inicio de obra |
| Hito 5 | 15/05/2026 | Modelos as-built LOD 500 + COBie para entrega a comunidad |

---

## 8. Estándares y Clasificación

- **ISO 19650-1 e ISO 19650-2:** Obligatorio en todos los procesos
- **UNE-EN ISO 19650-2:** Adaptación española aplicable
- **Uniclass 2015:** Clasificación de todos los elementos del modelo
- **NBS Chorus:** Especificaciones técnicas vinculadas al modelo
- **buildingSMART IFC:** Implementación certificada requerida

---

## 9. Criterios de Aceptación

El cliente rechazará entregables que incumplan alguno de los siguientes criterios:

- Modelos con más de **50 interferencias duras (hard clashes) no resueltas**
- Archivos IFC que no superen validación en **Solibri Model Checker**
- Elementos **sin clasificación Uniclass 2015**
- Nomenclatura de archivos que no siga el estándar definido en sección 3.3
- Modelos publicados fuera de los plazos indicados sin justificación escrita

---

## 10. Seguridad y Privacidad de la Información

- Toda la información del proyecto es **CONFIDENCIAL**
- Prohibida la publicación o compartición externa sin autorización escrita
- Los modelos no deben contener datos personales de compradores de viviendas
- **Retención de datos:** 10 años tras entrega de obra según normativa española

---

*EIR-RES-2024-001 — Rev P02 — Promotora Mediterráneo S.A.*
