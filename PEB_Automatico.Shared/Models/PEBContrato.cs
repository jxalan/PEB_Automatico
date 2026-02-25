using System;
using System.Collections.Generic;

namespace PEB_Automatico.Shared.Models
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Plan de Ejecución BIM (PEB / BEP) — ISO 19650-2 Anexo A
    // ═══════════════════════════════════════════════════════════════════════════
    public class PEBContrato
    {
        // ── Identificadores raíz ─────────────────────────────────────────────
        public string Proyecto { get; set; } = string.Empty;
        public string Fase { get; set; } = string.Empty;

        // ── Sección 1: Información General del Proyecto ──────────────────────
        public InformacionProyecto InfoProyecto { get; set; } = new InformacionProyecto();

        // ── Sección 2: Objetivos y Usos BIM ─────────────────────────────────
        public List<ObjetivoBim> ObjetivosBim { get; set; } = new List<ObjetivoBim>();

        // ── Sección 3: Matriz de Responsabilidades (RAM) ─────────────────────
        public List<ResponsabilidadBim> MatrizResponsabilidades { get; set; } = new List<ResponsabilidadBim>();

        // ── Sección 4: Hitos de Entrega de Información ───────────────────────
        public List<HitoEntrega> HitosEntrega { get; set; } = new List<HitoEntrega>();

        // ── Sección 5: Estándares Técnicos ───────────────────────────────────
        public EstandaresSoftware Estandares { get; set; } = new EstandaresSoftware();

        // ── Sección 6: Procedimientos de Colaboración (CDE) ──────────────────
        public EstrategiaColaboracion Colaboracion { get; set; } = new EstrategiaColaboracion();

        // ── Sección 7: Estrategia de Calidad QA/QC ───────────────────────────
        public List<ReglaAuditoria> ReglasAuditoria { get; set; } = new List<ReglaAuditoria>();

        // ── Sección 8: Requisitos de Infraestructura ─────────────────────────
        public InfraestructuraTI Infraestructura { get; set; } = new InfraestructuraTI();
    }

    // ── Sección 1: Información General ───────────────────────────────────────
    public class InformacionProyecto
    {
        public string IdProyecto { get; set; } = string.Empty;
        public string NombreProyecto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string FaseIso19650 { get; set; } = string.Empty;   // Ej: "Fase 2 - Diseño"
        public string Ubicacion { get; set; } = string.Empty;
        public string SistemaCoordenadas { get; set; } = string.Empty; // Ej: "WGS84 / MAGNA-SIRGAS"
        public string NumeroContrato { get; set; } = string.Empty;
        public string FechaInicio { get; set; } = string.Empty;
        public string FechaFin { get; set; } = string.Empty;
    }

    // ── Sección 2: Objetivos y Usos BIM ─────────────────────────────────────
    public class ObjetivoBim
    {
        public string Prioridad { get; set; } = string.Empty;   // Alta / Media / Baja
        public string Descripcion { get; set; } = string.Empty;
        public string UsosBim { get; set; } = string.Empty;     // Ej: "Coordinación 3D, Detección de Clashes"
    }

    // ── Sección 3: Matriz de Responsabilidades (RAM + RACI) ──────────────────
    public class ResponsabilidadBim
    {
        public string Rol { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Funciones { get; set; } = string.Empty;
        public string NivelAccesoCDE { get; set; } = string.Empty;
        public string Raci { get; set; } = string.Empty;    // R / A / C / I
    }

    // ── Sección 4: Hitos de Entrega con LOIN ────────────────────────────────
    public class HitoEntrega
    {
        public string Nombre { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Entregable { get; set; } = string.Empty;
        public string Formato { get; set; } = string.Empty;      // Ej: ".rvt, .ifc, .pdf"
        public string LoinAlfanumerico { get; set; } = string.Empty; // Ej: "LOI 3 — Propiedades técnicas"
        public string LoinGeometrico { get; set; } = string.Empty;   // Ej: "LOD 300 — Geometría precisa"
        public string Responsable { get; set; } = string.Empty;
    }

    // ── Sección 5: Estándares Técnicos ───────────────────────────────────────
    public class EstandaresSoftware
    {
        public string VersionRevit { get; set; } = string.Empty;
        public string SistemaClasificacion { get; set; } = string.Empty;
        public string UnidadesMedida { get; set; } = string.Empty;
        public string FormatoIntercambio { get; set; } = string.Empty;
        public string NivelInformacion { get; set; } = string.Empty;
        public string NomenclaturaArchivos { get; set; } = string.Empty;
        public string EsquemaNomenclatura { get; set; } = string.Empty; // Ej: "[Proyecto]-[Disc]-[Tipo]-[Zona]-[Nivel]"
        public string PluginsRequeridos { get; set; } = string.Empty;
    }

    // ── Sección 6: Colaboración y CDE ────────────────────────────────────────
    public class EstrategiaColaboracion
    {
        public string PlataformaCDE { get; set; } = string.Empty;
        public string UrlCDE { get; set; } = string.Empty;
        public string FlujoAprobacion { get; set; } = string.Empty;
        public string FrecuenciaCoordinacion { get; set; } = string.Empty;
        public string HerramientaClash { get; set; } = string.Empty;
        public string FrecuenciaClash { get; set; } = string.Empty;   // Ej: "Quincenal"
        public string ProtocoloComunicacion { get; set; } = string.Empty; // Ej: "Teams + correo oficial"
    }

    // ── Sección 7: Reglas de Auditoría QA/QC (plugin Revit) ─────────────────
    public class ReglaAuditoria
    {
        public string CategoriaRevit { get; set; } = string.Empty;
        public string ParametroRequerido { get; set; } = string.Empty;
        public string TipoDato { get; set; } = string.Empty;
        public string Condicion { get; set; } = string.Empty;
        public string ValorEsperado { get; set; } = string.Empty;
    }

    // ── Sección 8: Infraestructura TI ────────────────────────────────────────
    public class InfraestructuraTI
    {
        public string HardwareMinimo { get; set; } = string.Empty;    // Ej: "RAM 32 GB, GPU 8 GB VRAM"
        public string SistemaOperativo { get; set; } = string.Empty;  // Ej: "Windows 10 64-bit"
        public string AlmacenamientoLocal { get; set; } = string.Empty; // Ej: "SSD 500 GB mínimo"
        public string ConexionRed { get; set; } = string.Empty;       // Ej: "100 Mbps simétrico"
        public string PluginsRevit { get; set; } = string.Empty;      // Ej: "Dynamo 2.x, BIMcollab Zoom"
        public string SoftwareAdicional { get; set; } = string.Empty; // Ej: "Navisworks 2024, Solibri"
    }
}