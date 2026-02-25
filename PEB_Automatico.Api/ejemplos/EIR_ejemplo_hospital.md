# EIR de Ejemplo — Nuevo Hospital Comarcal Vall Verda

> **Referencia:** EIR-HSP-2024-007 | **Revisión:** C02 | **Fecha:** 22/05/2024  
> **Tipo de Proyecto:** Hospital y Edificación Sanitaria  
> **Cliente:** Servei Català de la Salut (CatSalut) — Generalitat de Catalunya

---

## 1. Información General del Proyecto

| Campo | Valor |
|-------|-------|
| Nombre | Nou Hospital Comarcal Vall Verda — Fase 1 |
| Organismo promotor | Servei Català de la Salut (CatSalut) |
| Entidad gestora | Institut Català de la Salut (ICS) |
| Ubicación | Avinguda de la Salut s/n, 08500 Vic, Barcelona |
| Tipología | Hospital de tercer nivel — 320 camas |
| Superficie construida | 42.000 m² (Fase 1 bloque asistencial + urgencias) |
| Presupuesto Fase 1 | 87.400.000 EUR |
| Plazo de ejecución | 48 meses |
| Inicio estimado obras | 01/02/2025 |
| Apertura prevista | 01/02/2029 |
| Código de proyecto | ICS-HSP-VALLV-F1-2024 |

---

## 2. Alcance y Contexto BIM

El modelo BIM será la **fuente de verdad** para:

1. Coordinación de diseño durante proyecto y obra
2. Commissioning de instalaciones críticas
3. Alimentación del sistema **GMAO** (Gestión de Mantenimiento Asistido por Ordenador) de ICS para toda la vida útil del edificio (50 años estimados)

---

## 3. Usos BIM Requeridos

### Críticos *(incumplimiento = rechazo del contrato de obra)*

| Código | Uso BIM |
|--------|---------|
| C01 | Coordinación multidisciplinar ARQ + EST + MEP + instalaciones especiales |
| C02 | Clash detection semanal durante diseño y quincenal en obra |
| C03 | Quantity takeoff para control económico mensual |
| C04 | Planificación 4D fases constructivas (obra viva + áreas operativas) |
| C05 | Modelo as-built completo para transferencia a GMAO del ICS |
| C06 | Simulación de flujos de trabajo clínico en áreas críticas |

### Importantes *(incumplimiento = penalización económica)*

| Código | Uso BIM |
|--------|---------|
| I01 | Modelado LOI completo para inventario de activos hospitalarios |
| I02 | Integración con sistema BMS (Johnson Controls Metasys) |
| I03 | Modelo de evacuación y seguridad contra incendios |

### Deseables

| Código | Uso BIM |
|--------|---------|
| D01 | Simulación CFD de HVAC en quirófanos y UCI |
| D02 | Realidad aumentada para formación del personal técnico |
| D03 | Digital Twin conectado a sensores IoT del edificio |

---

## 4. Disciplinas y Software Requerido

### 4.1 Modelos por Disciplina

| Disciplina | Software | Obligatoriedad |
|-----------|---------|----------------|
| Arquitectura (ARQ) | Autodesk Revit 2024 | Obligatorio |
| Estructura (EST) | Autodesk Revit 2024 o Tekla Structures 2024 | Obligatorio |
| Mecánica HVAC (MEC) | Autodesk Revit MEP 2024 | Obligatorio |
| Electricidad BT/MT (ELE) | Autodesk Revit MEP 2024 | Obligatorio |
| Fontanería y saneamiento | Autodesk Revit MEP 2024 | Obligatorio |
| Gases medicinales (GAS) | Autodesk Revit MEP 2024 | Obligatorio |
| Voz y datos / BMS (TEC) | Autodesk Revit MEP 2024 | Recomendado |
| Equipamiento médico (EQP) | Autodesk Revit 2024 | Obligatorio desde LOD 300 |

### 4.2 Herramientas de Coordinación

| Herramienta | Uso |
|------------|-----|
| Autodesk Navisworks Manage 2024 | Federación y clash detection |
| Solibri Model Checker | Revisión y validación (licencia ICS) |
| Autodesk InfraWorks o Synchro Pro | Visualización 4D |
| Autodesk BIM 360 Docs | Gestión documental CDE (licencia CatSalut) |

### 4.3 Formatos de Intercambio

| Formato | Uso |
|---------|-----|
| IFC 2x3 | Coordinación durante diseño y obra |
| IFC 4 | Entrega final as-built para GMAO |
| **COBie 2.4 (.xlsx)** | Datos de activos para GMAO — **OBLIGATORIO** |
| BCF 2.1 | Gestión de incidencias entre disciplinas |
| PDF/A-3 | Documentación contractual y certificados |

---

## 5. Niveles de Información (LOD / LOI)

| Fase | LOD |
|------|-----|
| Anteproyecto | LOD 200 |
| Proyecto básico | LOD 300 |
| Proyecto ejecución | LOD 350 |
| Para fabricación (instalaciones críticas) | LOD 400 |
| As-built / O&M (TODOS los sistemas) | **LOD 500** |

**Parámetros LOI mínimos para COBie (entrega final):**

| Elemento | Parámetros LOI |
|---------|---------------|
| Equipos HVAC | Fabricante, modelo, nº serie, potencia, caudal, filtros, acceso mantenimiento, garantía |
| Gases medicinales | Tipo de gas, presión nominal, trazado completo, válvulas de sectorización con coordenadas |
| Grupos electrógenos | Potencia, combustible, autonomía, banco de baterías |
| Ascensores/montacamillas | Fabricante, capacidad, nº inspección, empresa mantenimiento |
| Equipamiento médico fijo | Código CMDB ICS, tipo de anclaje, conexiones MEP |

> **Clasificación obligatoria:** Uniclass 2015 en **todos los elementos sin excepción**  
> **Codificación de espacios:** Código de zona clínica ICS (facilitado por ICS)

---

## 6. Common Data Environment (CDE)

| Campo | Valor |
|-------|-------|
| Plataforma | Autodesk BIM 360 Docs |
| Administrador CDE | ICS Tecnologia — bim@ics.gencat.cat |
| Código proyecto BIM 360 | ICS-VALLV-F1-2024 |
| Estructura de carpetas | Manual CDE ICS versión 3.1 |

**Estados de publicación (nomenclatura ICS):**

| Estado | Descripción |
|--------|-------------|
| WIP | Work In Progress |
| SHR | Shared — Para revisión interna |
| REV | For Review — Enviado a ICS/CatSalut |
| APP | Approved — Disponible para todas las disciplinas |
| ARC | Archived — Versión supersedida |

**Ciclo de publicación:**
- Fase diseño: modelos por disciplina cada **21 días naturales**
- Fase obra: modelo federado actualizado cada **14 días naturales**
- Modelo as-built: entrega final **30 días post-recepción**

---

## 7. Organización BIM y Responsabilidades

### 7.1 Roles Obligatorios (Contratista Principal)

| Rol | Requisito |
|-----|-----------|
| BIM Manager | Mínimo 5 años experiencia en proyectos sanitarios. Firma el BEP. |
| BIM Coordinator MEP | Especialista en coordinación de instalaciones hospitalarias |
| BIM Coordinator ARQ/EST | Coordinación entre arquitectura y estructura |
| BIM Modeler ARQ (x2) | Modelado arquitectónico por plantas/zonas |
| BIM Modeler MEP (x3) | Uno por especialidad: HVAC, ELE, GAS/FON |
| BIM Modeler EQP | Especializado en equipamiento médico |

### 7.2 Roles Cliente (ICS / CatSalut)

| Rol | Función |
|-----|---------|
| BIM Information Manager (ICS) | Validación final de entregables |
| Referente Técnico Clínico (ICS) | Validación de espacios y flujos clínicos |
| Responsable GMAO (ICS) | Validación de datos COBie para GMAO |

### 7.3 Acreditación Requerida

El BIM Manager y los BIM Coordinators deben acreditar:
- Certificación BIM Level 2 (BSI/BRE) o equivalente reconocida, **ó**
- Mínimo 3 proyectos hospitalarios BIM finalizados como referencia

---

## 8. Hitos de Entrega BIM

| Hito | Plazo | Descripción |
|------|-------|-------------|
| H0 | +21 días tras firma | BEP definitivo aprobado por ICS |
| H1 | +60 días | Plan de ejecución BIM fase diseño aprobado |
| H2 | +120 días | Modelos LOD 200 todas las disciplinas |
| H3 | +240 días | Modelos LOD 300 + 1er clash report crítico |
| H4 | +365 días | Modelos LOD 350 para licitación especialidades |
| H5 | Inicio obra | Modelos LOD 400 instalaciones críticas |
| H6 | Quincenal en obra | Actualización modelos + informe clash quincenal |
| H7 | Recepción provisional | Modelos as-built LOD 500 + COBie completo |
| H8 | +30 días recepción | Formación equipo GMAO ICS sobre modelo |

---

## 9. Requisitos Especiales — Áreas Críticas

Las siguientes áreas requieren **LOD 400 desde fase de proyecto** y validación clínica presencial:

### Bloque Quirúrgico (6 quirófanos + 2 híbridos)
- Flujos de gases medicinales: O?, N?O, aire medicinal, vacío, CO?
- HVAC: Flujo laminar unidireccional, diferencial de presión positivo
- Iluminación quirúrgica: Coordenadas exactas de anclajes en techo
- UPS: Alimentación garantizada <0,5s para cada quirófano

### UCI Polivalente (30 camas)
- Cabeceras de paciente: tomas gas, electricidad, datos — modeladas individualmente
- Sistema de llamada de enfermería integrado con modelo de espacios

### Urgencias (zona crítica + boxes)
- Circuito sucio/limpio modelado y validado con dirección de enfermería
- Acceso ambulancias: gálibo **4,5m altura libre** verificado en modelo

---

## 10. Seguridad de la Información

- **Clasificación:** CONFIDENCIAL — Datos de infraestructura crítica sanitaria
- El modelo BIM **no debe contener datos clínicos de pacientes** en ningún caso
- Acceso restringido a personal acreditado por ICS
- **Obligatorio uso de VPN** para acceso remoto al CDE
- **Retención de datos:** mínimo 25 años por normativa de infraestructuras sanitarias
- Plan de contingencia BIM obligatorio (copia de seguridad diaria del CDE)

---

*EIR-HSP-2024-007 — Rev C02 — DOCUMENTO CONFIDENCIAL — CatSalut / ICS — USO RESTRINGIDO*
