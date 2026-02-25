namespace PEB_Automatico.Web.Data
{
    /// <summary>
    /// Textos de EIR de ejemplo para cargar directamente en la UI (Blazor WASM no tiene acceso a archivos del servidor).
    /// </summary>
    internal static class EirEjemplos
    {
        public const string Vivienda =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: EDIFICIO RESIDENCIAL LAS COLINAS — BLOQUE A y B\n" +
            "REFERENCIA: EIR-RES-2024-001 | REVISIÓN: P02 | FECHA: 15/03/2024\n" +
            "CLIENTE: PROMOTORA MEDITERRÁNEO S.A.\n\n" +
            "1. INFORMACIÓN GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Edificio Residencial Las Colinas — Bloques A y B\n" +
            "Promotor / Cliente    : Promotora Mediterráneo S.A.\n" +
            "Dirección obra        : Calle Sierra Nevada 45, 28034 Madrid, España\n" +
            "Tipología             : Edificación residencial plurifamiliar\n" +
            "Superficie total      : 8.400 m² construidos (4.200 m² por bloque)\n" +
            "Número de viviendas   : 48 unidades (24 por bloque), 2 plantas de sótano\n" +
            "Presupuesto estimado  : 6.200.000 EUR\n" +
            "Fecha inicio obra     : 01/09/2024\n" +
            "Fecha entrega prevista: 30/06/2026\n" +
            "Código CDE del proyecto: MED-RES-2024-LCO\n\n" +
            "2. PROPÓSITO Y USOS BIM REQUERIDOS\n" +
            "USOS OBLIGATORIOS:\n" +
            "- Coordinación de diseño multidisciplinar (arquitectura, estructura, MEP)\n" +
            "- Detección y resolución de interferencias (clash detection)\n" +
            "- Mediciones y presupuesto (quantity takeoff) para control de costes\n" +
            "- Planificación 4D vinculada al programa de obra\n" +
            "- Gestión de activos para comunidad de propietarios (Asset Management)\n\n" +
            "3. ENTREGABLES BIM Y FORMATOS DE INTERCAMBIO\n" +
            "- Modelo arquitectónico (ARQ): Autodesk Revit 2024 (.rvt)\n" +
            "- Modelo estructural (EST): Autodesk Revit 2024 (.rvt) o Tekla Structures\n" +
            "- Modelo MEP instalaciones (MEP): Autodesk Revit 2024 (.rvt)\n" +
            "- Modelo federado de coordinación: Autodesk Navisworks Manage (.nwf)\n" +
            "- IFC 2x3 para coordinación entre disciplinas\n" +
            "- IFC 4 para entrega final al cliente y gestión de activos\n" +
            "- COBie (UK formato .xlsx) en entrega final para O&M\n" +
            "Nomenclatura: [Cliente]-[Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Rev]\n" +
            "Ejemplo: MED-LCO-ARQ-MOD-BLOQ_A-C01.rvt\n\n" +
            "4. NIVELES DE INFORMACIÓN REQUERIDOS (LOD / LOI)\n" +
            "Fase diseño básico      : LOD 200\n" +
            "Fase licitación         : LOD 350\n" +
            "Fase construcción       : LOD 400\n" +
            "Entrega final (as-built): LOD 500\n" +
            "Clasificación Uniclass 2015 obligatoria en todos los elementos\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma CDE : Autodesk BIM 360 Docs\n" +
            "Código proyecto: MED-RES-2024-LCO\n" +
            "Estados: WIP, Shared, Published, Archived\n" +
            "Ciclo de publicación de modelos coordinados: mensual (día 1 de cada mes)\n\n" +
            "6. RESPONSABILIDADES BIM\n" +
            "- BIM Manager (BM): Responsable global de la estrategia BIM.\n" +
            "- BIM Coordinator (BC): Coordinación técnica entre disciplinas. Clash detection mensual.\n" +
            "- BIM Modeler ARQ / EST / MEP: Modelado y mantenimiento de cada disciplina.\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito 1 | 30/09/2024 | Modelos LOD 200 ARQ y EST para revisión cliente\n" +
            "Hito 2 | 15/12/2024 | Modelos LOD 300 federados + primer informe clash detection\n" +
            "Hito 3 | 28/02/2025 | Modelos LOD 350 para licitación + planificación 4D\n" +
            "Hito 4 | 30/06/2025 | Modelos LOD 400 para inicio de obra\n" +
            "Hito 5 | 15/05/2026 | Modelos as-built LOD 500 + COBie para entrega a comunidad\n\n" +
            "8. ESTÁNDARES Y CLASIFICACIÓN\n" +
            "- ISO 19650-1 e ISO 19650-2: Obligatorio en todos los procesos\n" +
            "- Uniclass 2015: Clasificación de todos los elementos del modelo\n" +
            "- NBS Chorus: Especificaciones técnicas vinculadas al modelo\n" +
            "- buildingSMART IFC: Implementación certificada requerida\n\n" +
            "9. CRITERIOS DE ACEPTACIÓN\n" +
            "- Modelos con más de 50 interferencias duras no resueltas: RECHAZADO\n" +
            "- Archivos IFC que no superen validación en Solibri Model Checker: RECHAZADO\n" +
            "- Elementos sin clasificación Uniclass 2015: RECHAZADO\n\n" +
            "10. SEGURIDAD\n" +
            "Información CONFIDENCIAL. Retención de datos: 10 años tras entrega de obra.";

        public const string Infraestructura =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: AMPLIACIÓN VIAL CORREDOR NORTE — TRAMO 3 (KM 14+200 A KM 22+800)\n" +
            "REFERENCIA: EIR-INF-2024-003 | REVISIÓN: C01 | FECHA: 10/04/2024\n" +
            "CLIENTE: MINISTERIO DE TRANSPORTES — DIRECCIÓN GENERAL DE CARRETERAS\n\n" +
            "1. INFORMACIÓN GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Ampliación Vial Corredor Norte — Tramo 3\n" +
            "Organismo contratante : Ministerio de Transportes, Movilidad y Agenda Urbana\n" +
            "Unidad gestora        : Dirección General de Carreteras — Demarcación Centro\n" +
            "Ubicación             : Comunidad de Madrid — KM 14+200 a KM 22+800 (N-320A)\n" +
            "Longitud del tramo    : 8,6 km\n" +
            "Tipología de obra     : Infraestructura vial — ampliación a doble calzada\n" +
            "Presupuesto base lic. : 48.700.000 EUR (IVA incluido)\n" +
            "Plazo de ejecución    : 36 meses desde acta de replanteo\n" +
            "Código expediente     : MITT-DGC-CN-T3-2024\n\n" +
            "2. USOS BIM REQUERIDOS\n" +
            "OBLIGATORIOS:\n" +
            "[U01] Topografía y replanteo digital — modelo de terreno existente (DTM)\n" +
            "[U02] Diseño geométrico 3D de trazado (alineaciones, perfiles, secciones)\n" +
            "[U03] Coordinación de diseño multidisciplinar (carretera, drenaje, estructuras)\n" +
            "[U04] Detección de interferencias con servicios existentes enterrados\n" +
            "[U05] Mediciones automatizadas desde modelo (movimiento de tierras, firmes)\n" +
            "[U06] Planificación 4D de fases constructivas y desviaciones de tráfico\n" +
            "[U07] Modelo as-built para transferencia a sistema de gestión de carreteras\n\n" +
            "3. SOFTWARE Y FORMATOS\n" +
            "- Autodesk Civil 3D 2024 (trazado, plataforma, drenaje)\n" +
            "- Autodesk Revit 2024 (estructuras: pasos inferiores, muros)\n" +
            "- Bentley OpenRoads Designer (alternativa aceptada para trazado)\n" +
            "- Autodesk Navisworks Manage (federación y clash detection)\n" +
            "- LandXML 1.2: Intercambio de geometría de trazado y DTM\n" +
            "- IFC 4x1 (IFC Alignment): Modelos de infraestructura lineal\n" +
            "- IFC 2x3: Modelos de estructuras para coordinación\n" +
            "- Sistema de referencia: ETRS89 UTM Zona 30N (EPSG:25830)\n" +
            "- Precisión mínima DTM: Malla 0,5m x 0,5m con tolerancia ±5cm\n\n" +
            "4. NIVELES DE INFORMACIÓN (LOD/LOI)\n" +
            "Proyecto básico        : LOD 300\n" +
            "Proyecto de construcción: LOD 350\n" +
            "Recepción provisional  : LOD 500 — As-built verificado topográficamente\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma CDE : Autodesk BIM 360 Docs (contratada por el Ministerio)\n" +
            "Estados: S0 WIP, S1 Shared Coordination, S2 Shared Information, S3 For Approval, S4 Published, S5 Archived\n" +
            "Frecuencia publicación durante diseño: cada 30 días naturales\n" +
            "Frecuencia publicación durante obra: cada 15 días naturales\n\n" +
            "6. RESPONSABILIDADES BIM\n" +
            "- BIM Manager (contratista): Interlocutor único con la DGC para BIM\n" +
            "- BIM Coordinator (carretera): Coordinación modelo vial y topografía\n" +
            "- BIM Coordinator (estructuras): Coordinación modelos de OD/OP y muros\n" +
            "- BIM Modeler Civil 3D: Modelado de trazado, plataforma y drenaje\n" +
            "- BIM Modeler Revit: Modelado de estructuras\n" +
            "- BIM Information Manager (DGC): Receptor y validador de entregables\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito M0 | +30 días  | BEP/PEB preliminar para aprobación DGC\n" +
            "Hito M1 | +90 días  | DTM levantamiento topo + modelo carretera LOD 200\n" +
            "Hito M2 | +180 días | Modelos LOD 300 todas las disciplinas + informe clash\n" +
            "Hito M3 | +270 días | Modelos LOD 350 proyecto construcción completo\n" +
            "Hito M4 | mensual   | Actualización modelos as-built durante fase obra\n" +
            "Hito M5 | Recepción | Modelo LOD 500 as-built + entrega GIS actualizado\n\n" +
            "8. CRITERIOS DE ACEPTACIÓN Y PENALIZACIONES\n" +
            "- Retraso en publicación del BEP inicial (>15 días): 0,05% del presupuesto/día\n" +
            "- Modelos que no superen validación IFC en Solibri: rechazo hasta corrección\n" +
            "- DTM con precisión inferior a la especificada: repetición del levantamiento";

        public const string Hospital =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: NUEVO HOSPITAL COMARCAL VALL VERDA — FASE 1 (BLOQUE ASISTENCIAL)\n" +
            "REFERENCIA: EIR-HSP-2024-007 | REVISIÓN: C02 | FECHA: 22/05/2024\n" +
            "CLIENTE: SERVEI CATALÀ DE LA SALUT (CATSALUT) — GENERALITAT DE CATALUNYA\n\n" +
            "1. INFORMACIÓN GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Nou Hospital Comarcal Vall Verda — Fase 1\n" +
            "Organismo promotor    : Servei Català de la Salut (CatSalut)\n" +
            "Entidad gestora       : Institut Català de la Salut (ICS)\n" +
            "Ubicación             : Avinguda de la Salut s/n, 08500 Vic, Barcelona\n" +
            "Tipología             : Hospital de tercer nivel — 320 camas\n" +
            "Superficie construida : 42.000 m² (Fase 1 bloque asistencial + urgencias)\n" +
            "Presupuesto Fase 1    : 87.400.000 EUR\n" +
            "Plazo de ejecución    : 48 meses\n" +
            "Código de proyecto    : ICS-HSP-VALLV-F1-2024\n\n" +
            "2. USOS BIM REQUERIDOS (CRÍTICOS)\n" +
            "[C01] Coordinación multidisciplinar ARQ + EST + MEP + instalaciones especiales\n" +
            "[C02] Clash detection semanal durante fase de diseño y quincenal en obra\n" +
            "[C03] Quantity takeoff para control económico mensual\n" +
            "[C04] Planificación 4D fases constructivas (obra viva + áreas operativas)\n" +
            "[C05] Modelo as-built completo para transferencia a GMAO del ICS\n" +
            "[C06] Simulación de flujos de trabajo clínico (patient flow) en áreas críticas\n\n" +
            "3. DISCIPLINAS Y SOFTWARE REQUERIDO\n" +
            "- Arquitectura (ARQ): Autodesk Revit 2024 — obligatorio\n" +
            "- Estructura (EST): Autodesk Revit 2024 o Tekla Structures 2024\n" +
            "- Mecánica HVAC (MEC): Autodesk Revit MEP 2024 — obligatorio\n" +
            "- Electricidad BT/MT (ELE): Autodesk Revit MEP 2024 — obligatorio\n" +
            "- Gases medicinales (GAS): Autodesk Revit MEP 2024 — obligatorio\n" +
            "- Equipamiento médico (EQP): Autodesk Revit 2024 — obligatorio desde LOD 300\n" +
            "- Federación y clash detection: Autodesk Navisworks Manage 2024\n" +
            "- Revisión y validación: Solibri Model Checker (licencia ICS)\n" +
            "- Formatos: IFC 2x3 coordinación, IFC 4 entrega final, COBie 2.4 (.xlsx) OBLIGATORIO para GMAO\n\n" +
            "4. NIVELES DE INFORMACIÓN (LOD / LOI)\n" +
            "Anteproyecto     : LOD 200\n" +
            "Proyecto básico  : LOD 300\n" +
            "Proyecto ejecución: LOD 350\n" +
            "Instalaciones críticas: LOD 400\n" +
            "As-built / O&M (TODOS los sistemas): LOD 500\n" +
            "Clasificación OBLIGATORIA: Uniclass 2015 en todos los elementos sin excepción\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma : Autodesk BIM 360 Docs\n" +
            "Administrador CDE: ICS Tecnologia — bim@ics.gencat.cat\n" +
            "Código proyecto BIM 360: ICS-VALLV-F1-2024\n" +
            "Estados: WIP, SHR (Shared), REV (For Review), APP (Approved), ARC (Archived)\n" +
            "Ciclo publicación diseño: cada 21 días naturales\n" +
            "Ciclo publicación obra: cada 14 días naturales\n\n" +
            "6. ORGANIZACIÓN BIM\n" +
            "- BIM Manager: Mínimo 5 años experiencia en proyectos sanitarios. Firma el BEP.\n" +
            "- BIM Coordinator MEP: Especialista en coordinación de instalaciones hospitalarias.\n" +
            "- BIM Coordinator ARQ/EST: Coordinación entre arquitectura y estructura.\n" +
            "- BIM Modeler ARQ (x2), BIM Modeler MEP (x3), BIM Modeler EQP\n" +
            "- BIM Information Manager (ICS): Validación final de entregables\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito H0 | +21 días tras firma | BEP definitivo aprobado por ICS\n" +
            "Hito H2 | +120 días           | Modelos LOD 200 todas las disciplinas\n" +
            "Hito H3 | +240 días           | Modelos LOD 300 + 1er clash report crítico\n" +
            "Hito H4 | +365 días           | Modelos LOD 350 para licitación especialidades\n" +
            "Hito H5 | Inicio obra         | Modelos LOD 400 instalaciones críticas\n" +
            "Hito H7 | Recepción provisional| Modelos as-built LOD 500 + COBie completo\n\n" +
            "8. SEGURIDAD DE LA INFORMACIÓN\n" +
            "Clasificación: CONFIDENCIAL — Datos de infraestructura crítica sanitaria\n" +
            "Obligatorio uso de VPN para acceso remoto al CDE\n" +
            "Retención de datos: mínimo 25 años por normativa de infraestructuras sanitarias";
    }
}
