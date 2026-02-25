using System;
using System.Collections.Generic;

namespace PEB_Automatico.Shared.Models
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Plan de Ejecución BIM — Formato N° 05 MEF / ISO 19650-2 Anexo A
    // Estrategia Nacional Plan BIM Perú
    // ═══════════════════════════════════════════════════════════════════════════
    public class PEBContrato
    {
        public string Proyecto { get; set; } = string.Empty;
        public string Fase { get; set; } = string.Empty;

        // ── Sección A: Aspectos Generales (MEF Formato N°05) ─────────────────
        public InformacionProyecto InfoProyecto { get; set; } = new InformacionProyecto();
        public List<MiembroEquipo> EquipoEjecucion { get; set; } = new List<MiembroEquipo>();
        public List<RaciHito> MatrizRaci { get; set; } = new List<RaciHito>();

        // ── Sección B: Estrategia de Entrega de Información ──────────────────
        public List<ObjetivoBim> ObjetivosBim { get; set; } = new List<ObjetivoBim>();
        public List<HitoEntrega> HitosEntrega { get; set; } = new List<HitoEntrega>();
        public ConfiguracionCDE ConfigCDE { get; set; } = new ConfiguracionCDE();

        // ── Sección C: Normas de Información y Anexos ────────────────────────
        public NormasInformacion Normas { get; set; } = new NormasInformacion();
        public List<ReglaAuditoria> ReglasAuditoria { get; set; } = new List<ReglaAuditoria>();

        // ── Secciones heredadas (compatibilidad) ─────────────────────────────
        public GestionInformacion GestionInfo { get; set; } = new GestionInformacion();
        public List<ResponsabilidadBim> MatrizResponsabilidades { get; set; } = new List<ResponsabilidadBim>();
        public EstandaresSoftware Estandares { get; set; } = new EstandaresSoftware();
        public EstrategiaColaboracion Colaboracion { get; set; } = new EstrategiaColaboracion();
        public InfraestructuraTI Infraestructura { get; set; } = new InfraestructuraTI();
    }

    // ── Sección A1: Datos de la Inversión (MEF: CUI, nombre, ubicación) ───────
    public class InformacionProyecto
    {
        public NivelConfianza Confianza { get; set; } = NivelConfianza.Media;
        public string MotivoConfianza { get; set; } = string.Empty;
        public string CodigoCui { get; set; } = string.Empty;
        public string IdProyecto { get; set; } = string.Empty;
        public string NombreProyecto { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string EntidadEjecutora { get; set; } = string.Empty;
        public string ContactoCliente { get; set; } = string.Empty;
        public string FaseIso19650 { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string Departamento { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string Distrito { get; set; } = string.Empty;
        public string DireccionObra { get; set; } = string.Empty;
        public string SistemaCoordenadas { get; set; } = string.Empty;
        public string NumeroContrato { get; set; } = string.Empty;
        public string FechaInicio { get; set; } = string.Empty;
        public string FechaFin { get; set; } = string.Empty;
        public string PresupuestoReferencial { get; set; } = string.Empty;
        public string Disciplinas { get; set; } = string.Empty;
        public string NivelGobierno { get; set; } = string.Empty;
    }

    // ── Sección A2: Equipo de Ejecución BIM (MEF Roles Oficiales) ────────────
    public class MiembroEquipo
    {
        public string RolOficial { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Certificacion { get; set; } = string.Empty;
        public string Disciplina { get; set; } = string.Empty;
        public string NivelAccesoCDE { get; set; } = string.Empty;
    }

    // ── Sección A3: Matriz RACI por Hitos Clave ───────────────────────────────
    public class RaciHito
    {
        public string Hito { get; set; } = string.Empty;
        public string LiderBim { get; set; } = string.Empty;
        public string GestorBim { get; set; } = string.Empty;
        public string CoordinadorBim { get; set; } = string.Empty;
        public string ModeladorBim { get; set; } = string.Empty;
        public string SupervisorBim { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
    }

    // ── Sección B1: Objetivos y Usos BIM (Guía Nacional BIM) ─────────────────
    public class ObjetivoBim
    {
        public NivelConfianza Confianza { get; set; } = NivelConfianza.Media;
        public string MotivoConfianza { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public string UsoBim { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string UsosBim { get; set; } = string.Empty;
        public string Fase { get; set; } = string.Empty;
        public string Responsable { get; set; } = string.Empty;
        public string Software { get; set; } = string.Empty;
    }

    // ── Sección B2: Hitos de Entrega con LOIN ────────────────────────────────
    public class HitoEntrega
    {
        public NivelConfianza Confianza { get; set; } = NivelConfianza.Media;
        public string MotivoConfianza { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Fecha { get; set; } = string.Empty;
        public string Fase { get; set; } = string.Empty;
        public string Entregable { get; set; } = string.Empty;
        public string Formato { get; set; } = string.Empty;
        public string LoinAlfanumerico { get; set; } = string.Empty;
        public string LoinGeometrico { get; set; } = string.Empty;
        public string Disciplinas { get; set; } = string.Empty;
        public string Responsable { get; set; } = string.Empty;
        public string CriteriosAceptacion { get; set; } = string.Empty;
        public string EstadoCDE { get; set; } = string.Empty;
    }

    // ── Sección B3: CDE — Configuración de Estados y Contenedores ────────────
    public class ConfiguracionCDE
    {
        public string Plataforma { get; set; } = string.Empty;
        public string UrlCDE { get; set; } = string.Empty;
        public string Administrador { get; set; } = string.Empty;
        public string DescripcionWIP { get; set; } = "Trabajo en Progreso — edición activa del autor";
        public string DescripcionSHA { get; set; } = "Compartido — en revisión por Coordinador BIM";
        public string DescripcionPUB { get; set; } = "Publicado — aprobado y liberado al cliente";
        public string DescripcionARCH { get; set; } = "Archivado — versión histórica inmutable";
        public string ContenedoresWIP { get; set; } = string.Empty;
        public string ContenedoresSHA { get; set; } = string.Empty;
        public string ContenedoresPUB { get; set; } = string.Empty;
        public string ContenedoresARCH { get; set; } = string.Empty;
        public string PoliticaVersionado { get; set; } = string.Empty;
        public string PoliticaBackup { get; set; } = string.Empty;
    }

    // ── Sección C1: Normas de Información ────────────────────────────────────
    public class NormasInformacion
    {
        public NivelConfianza Confianza { get; set; } = NivelConfianza.Media;
        public string MotivoConfianza { get; set; } = string.Empty;
        // Nomenclatura ISO 19650-2 §7.4
        public string PatronNomenclatura { get; set; } = string.Empty;
        public string EjemploNomenclatura { get; set; } = string.Empty;
        public string CodigoProyecto { get; set; } = string.Empty;
        public string CodigosDisciplina { get; set; } = string.Empty;
        public string CodigosTipoDocumento { get; set; } = string.Empty;
        public string CodigosZona { get; set; } = string.Empty;
        public string CodigosNivel { get; set; } = string.Empty;

        // Clasificación OmniClass / Uniclass (Guía Nacional BIM Perú)
        public string SistemaClasificacion { get; set; } = string.Empty;
        public string TablaOmniClass21 { get; set; } = string.Empty;
        public string TablaOmniClass23 { get; set; } = string.Empty;
        public string VersionUniclass { get; set; } = string.Empty;

        // Control de Calidad
        public string MetodosValidacion { get; set; } = string.Empty;
        public string FrecuenciaRevision { get; set; } = string.Empty;
        public string HerramientaClash { get; set; } = string.Empty;
        public string HerramientaValidacion { get; set; } = string.Empty;
        public string ResponsableQC { get; set; } = string.Empty;
    }

    // ── Sección C2: Reglas de Auditoría QA/QC ────────────────────────────────
    public class ReglaAuditoria
    {
        public string CategoriaRevit { get; set; } = string.Empty;
        public string ParametroRequerido { get; set; } = string.Empty;
        public string TipoDato { get; set; } = string.Empty;
        public string Condicion { get; set; } = string.Empty;
        public string ValorEsperado { get; set; } = string.Empty;
        public string CodigoOmniClass { get; set; } = string.Empty;
    }

    // ── Clases de compatibilidad ──────────────────────────────────────────────
    public class GestionInformacion
    {
        public string PlataformaCDE { get; set; } = string.Empty;
        public string UrlCDE { get; set; } = string.Empty;
        public string AdministradorCDE { get; set; } = string.Empty;
        public string EstadoWIP { get; set; } = "Trabajo en progreso — edición activa del autor";
        public string EstadoShared { get; set; } = "Compartido — en revisión por el coordinador BIM";
        public string EstadoPublished { get; set; } = "Publicado — aprobado y liberado al cliente";
        public string EstadoArchived { get; set; } = "Archivado — versión histórica inmutable";
        public string PatronNombramiento { get; set; } = string.Empty;
        public string EjemploNombramiento { get; set; } = string.Empty;
        public string CodigosDisciplina { get; set; } = string.Empty;
        public string CodigosTipoDocumento { get; set; } = string.Empty;
        public string CodigosEstado { get; set; } = string.Empty;
        public string PoliticaVersionado { get; set; } = string.Empty;
        public string PoliticaBackup { get; set; } = string.Empty;
    }

    public class ResponsabilidadBim
    {
        public string Rol { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Funciones { get; set; } = string.Empty;
        public string NivelAccesoCDE { get; set; } = string.Empty;
        public string Raci { get; set; } = string.Empty;
    }

    public class EstandaresSoftware
    {
        public string VersionRevit { get; set; } = string.Empty;
        public string SoftwareModelado { get; set; } = string.Empty;
        public string SoftwareCoordinacion { get; set; } = string.Empty;
        public string SistemaClasificacion { get; set; } = string.Empty;
        public string UnidadesMedida { get; set; } = string.Empty;
        public string FormatoIntercambio { get; set; } = string.Empty;
        public string EsquemaIfc { get; set; } = string.Empty;
        public string NivelInformacion { get; set; } = string.Empty;
        public string NomenclaturaArchivos { get; set; } = string.Empty;
        public string EsquemaNomenclatura { get; set; } = string.Empty;
        public string PluginsRequeridos { get; set; } = string.Empty;
        public string PlantillasRevit { get; set; } = string.Empty;
        public string BibliotecaFamilias { get; set; } = string.Empty;
    }

    public class EstrategiaColaboracion
    {
        public string PlataformaCDE { get; set; } = string.Empty;
        public string UrlCDE { get; set; } = string.Empty;
        public string FlujoAprobacion { get; set; } = string.Empty;
        public string FrecuenciaCoordinacion { get; set; } = string.Empty;
        public string HerramientaClash { get; set; } = string.Empty;
        public string FrecuenciaClash { get; set; } = string.Empty;
        public string ProtocoloComunicacion { get; set; } = string.Empty;
        public string HerramientaRFI { get; set; } = string.Empty;
        public string ProcesoRFI { get; set; } = string.Empty;
    }

    public class InfraestructuraTI
    {
        public string HardwareMinimo { get; set; } = string.Empty;
        public string SistemaOperativo { get; set; } = string.Empty;
        public string AlmacenamientoLocal { get; set; } = string.Empty;
        public string ConexionRed { get; set; } = string.Empty;
        public string PluginsRevit { get; set; } = string.Empty;
        public string SoftwareAdicional { get; set; } = string.Empty;
        public string Seguridad { get; set; } = string.Empty;
        public string Capacitacion { get; set; } = string.Empty;
    }
}