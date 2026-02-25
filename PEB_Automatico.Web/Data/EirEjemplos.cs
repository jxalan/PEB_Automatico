namespace PEB_Automatico.Web.Data
{
    /// <summary>
    /// Textos de EIR de ejemplo para cargar directamente en la UI (Blazor WASM no tiene acceso a archivos del servidor).
    /// </summary>
    internal static class EirEjemplos
    {
        public const string Vivienda =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: EDIFICIO RESIDENCIAL LAS COLINAS - BLOQUE A y B\n" +
            "REFERENCIA: EIR-RES-2024-001 | REVISION: P02 | FECHA: 15/03/2024\n" +
            "CLIENTE: PROMOTORA MEDITERRANEO S.A.\n\n" +
            "1. INFORMACION GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Edificio Residencial Las Colinas - Bloques A y B\n" +
            "Promotor / Cliente    : Promotora Mediterraneo S.A.\n" +
            "Direccion obra        : Calle Sierra Nevada 45, 28034 Madrid, Espana\n" +
            "Tipologia             : Edificacion residencial plurifamiliar\n" +
            "Superficie total      : 8.400 m2 construidos (4.200 m2 por bloque)\n" +
            "Numero de viviendas   : 48 unidades (24 por bloque), 2 plantas de sotano\n" +
            "Presupuesto estimado  : 6.200.000 EUR\n" +
            "Fecha inicio obra     : 01/09/2024\n" +
            "Fecha entrega prevista: 30/06/2026\n" +
            "Codigo CDE del proyecto: MED-RES-2024-LCO\n\n" +
            "2. PROPOSITO Y USOS BIM REQUERIDOS\n" +
            "USOS OBLIGATORIOS:\n" +
            "- Coordinacion de diseno multidisciplinar (arquitectura, estructura, MEP)\n" +
            "- Deteccion y resolucion de interferencias (clash detection)\n" +
            "- Mediciones y presupuesto (quantity takeoff) para control de costes\n" +
            "- Planificacion 4D vinculada al programa de obra\n" +
            "- Gestion de activos para comunidad de propietarios (Asset Management)\n\n" +
            "3. ENTREGABLES BIM Y FORMATOS DE INTERCAMBIO\n" +
            "- Modelo arquitectonico (ARQ): Autodesk Revit 2024 (.rvt)\n" +
            "- Modelo estructural (EST): Autodesk Revit 2024 (.rvt) o Tekla Structures\n" +
            "- Modelo MEP instalaciones (MEP): Autodesk Revit 2024 (.rvt)\n" +
            "- Modelo federado de coordinacion: Autodesk Navisworks Manage (.nwf)\n" +
            "- IFC 2x3 para coordinacion entre disciplinas\n" +
            "- IFC 4 para entrega final al cliente y gestion de activos\n" +
            "- COBie (UK formato .xlsx) en entrega final para O&M\n" +
            "Nomenclatura: [Cliente]-[Proyecto]-[Disciplina]-[Tipo]-[Zona]-[Rev]\n" +
            "Ejemplo: MED-LCO-ARQ-MOD-BLOQ_A-C01.rvt\n\n" +
            "4. NIVELES DE INFORMACION REQUERIDOS (LOD / LOI)\n" +
            "Fase diseno basico      : LOD 200\n" +
            "Fase licitacion         : LOD 350\n" +
            "Fase construccion       : LOD 400\n" +
            "Entrega final (as-built): LOD 500\n" +
            "Clasificacion Uniclass 2015 obligatoria en todos los elementos\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma CDE : Autodesk BIM 360 Docs\n" +
            "Codigo proyecto: MED-RES-2024-LCO\n" +
            "Estados: WIP, Shared, Published, Archived\n" +
            "Ciclo de publicacion de modelos coordinados: mensual (dia 1 de cada mes)\n\n" +
            "6. RESPONSABILIDADES BIM\n" +
            "- BIM Manager (BM): Responsable global de la estrategia BIM.\n" +
            "- BIM Coordinator (BC): Coordinacion tecnica entre disciplinas. Clash detection mensual.\n" +
            "- BIM Modeler ARQ / EST / MEP: Modelado y mantenimiento de cada disciplina.\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito 1 | 30/09/2024 | Modelos LOD 200 ARQ y EST para revision cliente\n" +
            "Hito 2 | 15/12/2024 | Modelos LOD 300 federados + primer informe clash detection\n" +
            "Hito 3 | 28/02/2025 | Modelos LOD 350 para licitacion + planificacion 4D\n" +
            "Hito 4 | 30/06/2025 | Modelos LOD 400 para inicio de obra\n" +
            "Hito 5 | 15/05/2026 | Modelos as-built LOD 500 + COBie para entrega a comunidad\n\n" +
            "8. ESTANDARES Y CLASIFICACION\n" +
            "- ISO 19650-1 e ISO 19650-2: Obligatorio en todos los procesos\n" +
            "- Uniclass 2015: Clasificacion de todos los elementos del modelo\n" +
            "- NBS Chorus: Especificaciones tecnicas vinculadas al modelo\n" +
            "- buildingSMART IFC: Implementacion certificada requerida\n\n" +
            "9. CRITERIOS DE ACEPTACION\n" +
            "- Modelos con mas de 50 interferencias duras no resueltas: RECHAZADO\n" +
            "- Archivos IFC que no superen validacion en Solibri Model Checker: RECHAZADO\n" +
            "- Elementos sin clasificacion Uniclass 2015: RECHAZADO\n\n" +
            "10. SEGURIDAD\n" +
            "Informacion CONFIDENCIAL. Retencion de datos: 10 anos tras entrega de obra.";

        public const string Infraestructura =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: AMPLIACION VIAL CORREDOR NORTE - TRAMO 3 (KM 14+200 A KM 22+800)\n" +
            "REFERENCIA: EIR-INF-2024-003 | REVISION: C01 | FECHA: 10/04/2024\n" +
            "CLIENTE: MINISTERIO DE TRANSPORTES - DIRECCION GENERAL DE CARRETERAS\n\n" +
            "1. INFORMACION GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Ampliacion Vial Corredor Norte - Tramo 3\n" +
            "Organismo contratante : Ministerio de Transportes, Movilidad y Agenda Urbana\n" +
            "Unidad gestora        : Direccion General de Carreteras - Demarcacion Centro\n" +
            "Ubicacion             : Comunidad de Madrid - KM 14+200 a KM 22+800 (N-320A)\n" +
            "Longitud del tramo    : 8,6 km\n" +
            "Tipologia de obra     : Infraestructura vial - ampliacion a doble calzada\n" +
            "Presupuesto base lic. : 48.700.000 EUR (IVA incluido)\n" +
            "Plazo de ejecucion    : 36 meses desde acta de replanteo\n" +
            "Codigo expediente     : MITT-DGC-CN-T3-2024\n\n" +
            "2. USOS BIM REQUERIDOS\n" +
            "OBLIGATORIOS:\n" +
            "[U01] Topografia y replanteo digital - modelo de terreno existente (DTM)\n" +
            "[U02] Diseno geometrico 3D de trazado (alineaciones, perfiles, secciones)\n" +
            "[U03] Coordinacion de diseno multidisciplinar (carretera, drenaje, estructuras)\n" +
            "[U04] Deteccion de interferencias con servicios existentes enterrados\n" +
            "[U05] Mediciones automatizadas desde modelo (movimiento de tierras, firmes)\n" +
            "[U06] Planificacion 4D de fases constructivas y desviaciones de trafico\n" +
            "[U07] Modelo as-built para transferencia a sistema de gestion de carreteras\n\n" +
            "3. SOFTWARE Y FORMATOS\n" +
            "- Autodesk Civil 3D 2024 (trazado, plataforma, drenaje)\n" +
            "- Autodesk Revit 2024 (estructuras: pasos inferiores, muros)\n" +
            "- Bentley OpenRoads Designer (alternativa aceptada para trazado)\n" +
            "- Autodesk Navisworks Manage (federacion y clash detection)\n" +
            "- LandXML 1.2: Intercambio de geometria de trazado y DTM\n" +
            "- IFC 4x1 (IFC Alignment): Modelos de infraestructura lineal\n" +
            "- IFC 2x3: Modelos de estructuras para coordinacion\n" +
            "- Sistema de referencia: ETRS89 UTM Zona 30N (EPSG:25830)\n" +
            "- Precision minima DTM: Malla 0,5m x 0,5m con tolerancia +-5cm\n\n" +
            "4. NIVELES DE INFORMACION (LOD/LOI)\n" +
            "Proyecto basico        : LOD 300\n" +
            "Proyecto de construccion: LOD 350\n" +
            "Recepcion provisional  : LOD 500 - As-built verificado topograficamente\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma CDE : Autodesk BIM 360 Docs (contratada por el Ministerio)\n" +
            "Estados: S0 WIP, S1 Shared Coordination, S2 Shared Information, S3 For Approval, S4 Published, S5 Archived\n" +
            "Frecuencia publicacion durante diseno: cada 30 dias naturales\n" +
            "Frecuencia publicacion durante obra: cada 15 dias naturales\n\n" +
            "6. RESPONSABILIDADES BIM\n" +
            "- BIM Manager (contratista): Interlocutor unico con la DGC para BIM\n" +
            "- BIM Coordinator (carretera): Coordinacion modelo vial y topografia\n" +
            "- BIM Coordinator (estructuras): Coordinacion modelos de OD/OP y muros\n" +
            "- BIM Modeler Civil 3D: Modelado de trazado, plataforma y drenaje\n" +
            "- BIM Modeler Revit: Modelado de estructuras\n" +
            "- BIM Information Manager (DGC): Receptor y validador de entregables\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito M0 | +30 dias  | BEP/PEB preliminar para aprobacion DGC\n" +
            "Hito M1 | +90 dias  | DTM levantamiento topo + modelo carretera LOD 200\n" +
            "Hito M2 | +180 dias | Modelos LOD 300 todas las disciplinas + informe clash\n" +
            "Hito M3 | +270 dias | Modelos LOD 350 proyecto construccion completo\n" +
            "Hito M4 | mensual   | Actualizacion modelos as-built durante fase obra\n" +
            "Hito M5 | Recepcion | Modelo LOD 500 as-built + entrega GIS actualizado\n\n" +
            "8. CRITERIOS DE ACEPTACION Y PENALIZACIONES\n" +
            "- Retraso en publicacion del BEP inicial (>15 dias): 0,05% del presupuesto/dia\n" +
            "- Modelos que no superen validacion IFC en Solibri: rechazo hasta correccion\n" +
            "- DTM con precision inferior a la especificada: repeticion del levantamiento\n\n" +
            "9. ESTANDARES APLICABLES\n" +
            "- ISO 19650-2: Obligatorio en todos los procesos de entrega de informacion\n" +
            "- Orden Circular 40/2019 Ministerio de Fomento: BIM en licitaciones publicas\n" +
            "- Uniclass 2015 para clasificacion de elementos de infraestructura\n" +
            "- ETRS89 / UTM Zona 30N obligatorio en toda la cartografia y modelos\n\n" +
            "10. SEGURIDAD DE LA INFORMACION\n" +
            "Clasificacion: CONFIDENCIAL - Infraestructura critica del Estado\n" +
            "Acceso restringido al personal autorizado con firma de confidencialidad\n" +
            "Retencion de datos: 15 anos tras recepcion definitiva de la obra";

        public const string Hospital =
            "EXCHANGE INFORMATION REQUIREMENTS (EIR)\n" +
            "PROYECTO: NUEVO HOSPITAL COMARCAL VALL VERDA - FASE 1 (BLOQUE ASISTENCIAL)\n" +
            "REFERENCIA: EIR-HSP-2024-007 | REVISION: C02 | FECHA: 22/05/2024\n" +
            "CLIENTE: SERVEI CATALA DE LA SALUT (CATSALUT) - GENERALITAT DE CATALUNYA\n\n" +
            "1. INFORMACION GENERAL DEL PROYECTO\n" +
            "Nombre del proyecto   : Nou Hospital Comarcal Vall Verda - Fase 1\n" +
            "Organismo promotor    : Servei Catala de la Salut (CatSalut)\n" +
            "Entidad gestora       : Institut Catala de la Salut (ICS)\n" +
            "Ubicacion             : Avinguda de la Salut s/n, 08500 Vic, Barcelona\n" +
            "Tipologia             : Hospital de tercer nivel - 320 camas\n" +
            "Superficie construida : 42.000 m2 (Fase 1 bloque asistencial + urgencias)\n" +
            "Presupuesto Fase 1    : 87.400.000 EUR\n" +
            "Plazo de ejecucion    : 48 meses\n" +
            "Codigo de proyecto    : ICS-HSP-VALLV-F1-2024\n\n" +
            "2. USOS BIM REQUERIDOS (CRITICOS)\n" +
            "[C01] Coordinacion multidisciplinar ARQ + EST + MEP + instalaciones especiales\n" +
            "[C02] Clash detection semanal durante fase de diseno y quincenal en obra\n" +
            "[C03] Quantity takeoff para control economico mensual\n" +
            "[C04] Planificacion 4D fases constructivas (obra viva + areas operativas)\n" +
            "[C05] Modelo as-built completo para transferencia a GMAO del ICS\n" +
            "[C06] Simulacion de flujos de trabajo clinico (patient flow) en areas criticas\n\n" +
            "3. DISCIPLINAS Y SOFTWARE REQUERIDO\n" +
            "- Arquitectura (ARQ): Autodesk Revit 2024 - obligatorio\n" +
            "- Estructura (EST): Autodesk Revit 2024 o Tekla Structures 2024\n" +
            "- Mecanica HVAC (MEC): Autodesk Revit MEP 2024 - obligatorio\n" +
            "- Electricidad BT/MT (ELE): Autodesk Revit MEP 2024 - obligatorio\n" +
            "- Gases medicinales (GAS): Autodesk Revit MEP 2024 - obligatorio\n" +
            "- Equipamiento medico (EQP): Autodesk Revit 2024 - obligatorio desde LOD 300\n" +
            "- Federacion y clash detection: Autodesk Navisworks Manage 2024\n" +
            "- Revision y validacion: Solibri Model Checker (licencia ICS)\n" +
            "- Formatos: IFC 2x3 coordinacion, IFC 4 entrega final, COBie 2.4 (.xlsx) OBLIGATORIO para GMAO\n\n" +
            "4. NIVELES DE INFORMACION (LOD / LOI)\n" +
            "Anteproyecto     : LOD 200\n" +
            "Proyecto basico  : LOD 300\n" +
            "Proyecto ejecucion: LOD 350\n" +
            "Instalaciones criticas: LOD 400\n" +
            "As-built / O&M (TODOS los sistemas): LOD 500\n" +
            "Clasificacion OBLIGATORIA: Uniclass 2015 en todos los elementos sin excepcion\n\n" +
            "5. COMMON DATA ENVIRONMENT (CDE)\n" +
            "Plataforma : Autodesk BIM 360 Docs\n" +
            "Administrador CDE: ICS Tecnologia - bim@ics.gencat.cat\n" +
            "Codigo proyecto BIM 360: ICS-VALLV-F1-2024\n" +
            "Estados: WIP, SHR (Shared), REV (For Review), APP (Approved), ARC (Archived)\n" +
            "Ciclo publicacion diseno: cada 21 dias naturales\n" +
            "Ciclo publicacion obra: cada 14 dias naturales\n\n" +
            "6. ORGANIZACION BIM\n" +
            "- BIM Manager: Minimo 5 anos experiencia en proyectos sanitarios. Firma el BEP.\n" +
            "- BIM Coordinator MEP: Especialista en coordinacion de instalaciones hospitalarias.\n" +
            "- BIM Coordinator ARQ/EST: Coordinacion entre arquitectura y estructura.\n" +
            "- BIM Modeler ARQ (x2), BIM Modeler MEP (x3), BIM Modeler EQP\n" +
            "- BIM Information Manager (ICS): Validacion final de entregables\n\n" +
            "7. HITOS DE ENTREGA BIM\n" +
            "Hito H0 | +21 dias tras firma | BEP definitivo aprobado por ICS\n" +
            "Hito H2 | +120 dias           | Modelos LOD 200 todas las disciplinas\n" +
            "Hito H3 | +240 dias           | Modelos LOD 300 + 1er clash report critico\n" +
            "Hito H4 | +365 dias           | Modelos LOD 350 para licitacion especialidades\n" +
            "Hito H5 | Inicio obra         | Modelos LOD 400 instalaciones criticas\n" +
            "Hito H7 | Recepcion provisional| Modelos as-built LOD 500 + COBie completo\n\n" +
            "8. SEGURIDAD DE LA INFORMACION\n" +
            "Clasificacion: CONFIDENCIAL - Datos de infraestructura critica sanitaria\n" +
            "Obligatorio uso de VPN para acceso remoto al CDE\n" +
            "Retencion de datos: minimo 25 anos por normativa de infraestructuras sanitarias";
    }
}
