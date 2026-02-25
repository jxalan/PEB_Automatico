using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using PEB_Automatico.Shared.Models;

namespace PEB_Automatico.Api.Services
{
    public static class WordDocumentService
    {
        // ?? Color palette ????????????????????????????????????????????????????
        private const string ColorPrimario = "1E3A5F";      // Azul marino profesional
        private const string ColorSecundario = "2563EB";    // Azul acento
        private const string ColorTablaHeader = "1E3A5F";   // Cabecera de tabla
        private const string ColorTablaFila = "EFF6FF";     // Fila par (celeste claro)
        private const string ColorBorde = "BFDBFE";         // Borde tabla

        public static byte[] GenerarPEB(PEBContrato peb)
        {
            using var ms = new MemoryStream();
            using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document, true))
            {
                var mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                var body = mainPart.Document.AppendChild(new Body());

                AgregarEstilos(mainPart);
                AgregarConfiguracionPagina(body);

                // ?? Portada ??????????????????????????????????????????????????
                AgregarPortada(body, peb);
                AgregarSaltoPagina(body);

                // ?? Índice manual ?????????????????????????????????????????????
                AgregarTitulo(body, "Tabla de Contenidos");
                string[] secciones = {
                    "SECCION A — Aspectos Generales y Equipo de Ejecucion",
                    "  A.1  Datos de la Inversion (Codigo CUI, Nombre, Ubicacion)",
                    "  A.2  Equipo de Ejecucion BIM (Roles Oficiales MEF)",
                    "  A.3  Matriz RACI por Hitos Clave",
                    "SECCION B — Estrategia de Entrega de Informacion",
                    "  B.1  Objetivos y Usos BIM (Guia Nacional BIM Peru)",
                    "  B.2  Hitos de Entrega — LOIN (LOD + LOI)",
                    "  B.3  CDE — Configuracion de Estados y Contenedores",
                    "SECCION C — Normas de Informacion y Anexos",
                    "  C.1  Nomenclatura ISO 19650-2 §7.4",
                    "  C.2  Clasificacion OmniClass Table 21/23 y Uniclass",
                    "  C.3  Control de Calidad — Metodos y Frecuencia",
                    "  C.4  Reglas de Auditoria QA/QC (Plugin Revit)",
                };
                foreach (var s in secciones)
                    AgregarParrafo(body, s, sangria: s.StartsWith("  "));
                AgregarSaltoPagina(body);

                // ????????????????????????????????????????????????????????????
                // SECCION A: ASPECTOS GENERALES Y EQUIPO DE EJECUCION
                // ????????????????????????????????????????????????????????????
                AgregarTituloPrincipal(body, "SECCION A — Aspectos Generales y Equipo de Ejecucion");

                // A.1 Datos de la Inversión
                AgregarTitulo(body, "A.1  Datos de la Inversion");
                AgregarSubtitulo(body, "Identificacion del Proyecto");
                var info = peb.InfoProyecto;
                AgregarParClaveValor(body, "Codigo CUI (Invierte.pe / SNIP)", info.CodigoCui);
                AgregarParClaveValor(body, "ID Interno del Proyecto", info.IdProyecto);
                AgregarParClaveValor(body, "Nombre de la Inversion", info.NombreProyecto);
                AgregarParClaveValor(body, "Descripcion / Alcance", info.Descripcion);
                AgregarSubtitulo(body, "Entidad y Contrato");
                AgregarParClaveValor(body, "Entidad Ejecutora", info.EntidadEjecutora);
                AgregarParClaveValor(body, "Cliente / Unidad Formuladora", info.Cliente);
                AgregarParClaveValor(body, "Contacto del Cliente", info.ContactoCliente);
                AgregarParClaveValor(body, "Nivel de Gobierno", info.NivelGobierno);
                AgregarParClaveValor(body, "N° de Contrato", info.NumeroContrato);
                AgregarParClaveValor(body, "Fase ISO 19650", info.FaseIso19650);
                AgregarSubtitulo(body, "Ubicacion Geografica");
                AgregarParClaveValor(body, "Departamento", info.Departamento);
                AgregarParClaveValor(body, "Provincia", info.Provincia);
                AgregarParClaveValor(body, "Distrito", info.Distrito);
                AgregarParClaveValor(body, "Direccion de Obra", info.DireccionObra);
                AgregarParClaveValor(body, "Sistema de Coordenadas", info.SistemaCoordenadas);
                AgregarSubtitulo(body, "Cronograma y Presupuesto");
                AgregarParClaveValor(body, "Fecha de Inicio", info.FechaInicio);
                AgregarParClaveValor(body, "Fecha de Termino", info.FechaFin);
                AgregarParClaveValor(body, "Presupuesto Referencial", info.PresupuestoReferencial);
                AgregarParClaveValor(body, "Disciplinas BIM", info.Disciplinas);

                // A.2 Equipo de Ejecucion
                AgregarTitulo(body, "A.2  Equipo de Ejecucion BIM");
                AgregarParrafo(body, "Roles oficiales segun la Guia Nacional BIM Peru (D.S. 329-2020-EF).", cursiva: true);
                if (peb.EquipoEjecucion.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "Rol Oficial MEF", "Nombre Completo", "Empresa", "Correo Electronico", "Disciplina", "Acceso CDE" },
                        peb.EquipoEjecucion.Select(m => new[] { m.RolOficial, m.Nombre, m.Empresa, m.Correo, m.Disciplina, m.NivelAccesoCDE }).ToArray());
                else if (peb.MatrizResponsabilidades.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "Rol BIM", "Nombre", "Empresa", "Correo", "Funciones", "Acceso CDE", "RACI" },
                        peb.MatrizResponsabilidades.Select(r => new[] { r.Rol, r.Nombre, r.Empresa, r.Correo, r.Funciones, r.NivelAccesoCDE, r.Raci }).ToArray());

                // A.3 Matriz RACI
                AgregarTitulo(body, "A.3  Matriz RACI por Hitos Clave");
                AgregarParrafo(body, "R = Responsable  ·  A = Autoridad (Accountable)  ·  C = Consultado  ·  I = Informado", cursiva: true);
                if (peb.MatrizRaci.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "Hito / Actividad", "Lider BIM", "Gestor BIM", "Coordinador", "Modelador", "Supervisor", "Cliente" },
                        peb.MatrizRaci.Select(r => new[] { r.Hito, r.LiderBim, r.GestorBim, r.CoordinadorBim, r.ModeladorBim, r.SupervisorBim, r.Cliente }).ToArray());
                AgregarSaltoPagina(body);

                // ????????????????????????????????????????????????????????????
                // SECCION B: ESTRATEGIA DE ENTREGA DE INFORMACION
                // ????????????????????????????????????????????????????????????
                AgregarTituloPrincipal(body, "SECCION B — Estrategia de Entrega de Informacion");

                // B.1 Objetivos BIM
                AgregarTitulo(body, "B.1  Objetivos y Usos BIM");
                AgregarParrafo(body, "Segun la Guia Nacional BIM Peru: Modelado, Coordinacion 3D, 4D, 5D, 6D, 7D, As-Built, Presupuesto.", cursiva: true);
                if (peb.ObjetivosBim.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "Prioridad", "Uso BIM", "Descripcion del Objetivo", "Fase", "Responsable", "Software" },
                        peb.ObjetivosBim.Select(o => new[] { o.Prioridad, o.UsoBim, o.Descripcion, o.Fase, o.Responsable, o.Software }).ToArray());

                // B.2 Hitos LOIN
                AgregarTitulo(body, "B.2  Hitos de Entrega de Informacion — LOIN");
                AgregarParrafo(body, "LOIN = Level of Information Need. Define requisitos geometricos (LOD 100-500) y alfanumericos (LOI 1-4) por hito.", cursiva: true);
                if (peb.HitosEntrega.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "Hito", "Fecha", "Fase", "Entregable", "Formato", "LOIN Alfanumerico", "LOIN Geometrico", "Responsable", "Estado CDE" },
                        peb.HitosEntrega.Select(h => new[] { h.Nombre, h.Fecha, h.Fase, h.Entregable, h.Formato, h.LoinAlfanumerico, h.LoinGeometrico, h.Responsable, h.EstadoCDE }).ToArray());

                // B.3 CDE
                AgregarTitulo(body, "B.3  CDE — Configuracion de Estados y Contenedores");
                var cde = peb.ConfigCDE;
                AgregarParClaveValor(body, "Plataforma CDE", cde.Plataforma);
                AgregarParClaveValor(body, "URL del CDE", cde.UrlCDE);
                AgregarParClaveValor(body, "Administrador del CDE", cde.Administrador);
                AgregarParClaveValor(body, "Politica de Versionado", cde.PoliticaVersionado);
                AgregarParClaveValor(body, "Politica de Backup", cde.PoliticaBackup);
                AgregarSubtitulo(body, "Estados del Flujo de Trabajo ISO 19650");
                AgregarTablaSimple(body,
                    new[] { "Estado", "Codigo", "Descripcion", "Contenedores" },
                    new[]
                    {
                        new[] { "Work in Progress", "WIP", cde.DescripcionWIP, cde.ContenedoresWIP },
                        new[] { "Shared", "SHA", cde.DescripcionSHA, cde.ContenedoresSHA },
                        new[] { "Published", "PUB", cde.DescripcionPUB, cde.ContenedoresPUB },
                        new[] { "Archived", "ARCH", cde.DescripcionARCH, cde.ContenedoresARCH },
                    });

                // Datos heredados de GestionInfo si existen
                if (!string.IsNullOrWhiteSpace(peb.GestionInfo.PlataformaCDE) && string.IsNullOrWhiteSpace(cde.Plataforma))
                {
                    var gi = peb.GestionInfo;
                    AgregarSubtitulo(body, "Nomenclatura de Contenedores de Informacion");
                    AgregarParClaveValor(body, "Patron de Nombramiento", gi.PatronNombramiento);
                    AgregarParClaveValor(body, "Ejemplo", gi.EjemploNombramiento);
                    AgregarParClaveValor(body, "Codigos de Disciplina", gi.CodigosDisciplina);
                    AgregarParClaveValor(body, "Codigos de Tipo Documento", gi.CodigosTipoDocumento);
                    AgregarParClaveValor(body, "Codigos de Estado", gi.CodigosEstado);
                }
                AgregarSaltoPagina(body);

                // ????????????????????????????????????????????????????????????
                // SECCION C: NORMAS DE INFORMACION Y ANEXOS
                // ????????????????????????????????????????????????????????????
                AgregarTituloPrincipal(body, "SECCION C — Normas de Informacion y Anexos Tecnicos");

                // C.1 Nomenclatura
                AgregarTitulo(body, "C.1  Nomenclatura ISO 19650-2 §7.4");
                var normas = peb.Normas;
                AgregarParClaveValor(body, "Patron de Nomenclatura", normas.PatronNomenclatura);
                AgregarParClaveValor(body, "Ejemplo", normas.EjemploNomenclatura);
                AgregarParClaveValor(body, "Codigo del Proyecto", normas.CodigoProyecto);
                AgregarParClaveValor(body, "Codigos de Disciplina", normas.CodigosDisciplina);
                AgregarParClaveValor(body, "Codigos de Tipo Documento", normas.CodigosTipoDocumento);
                AgregarParClaveValor(body, "Codigos de Zona", normas.CodigosZona);
                AgregarParClaveValor(body, "Codigos de Nivel", normas.CodigosNivel);

                // C.2 Clasificacion
                AgregarTitulo(body, "C.2  Sistemas de Clasificacion — OmniClass / Uniclass");
                AgregarParClaveValor(body, "Sistema de Clasificacion Principal", normas.SistemaClasificacion);
                AgregarParClaveValor(body, "Version Uniclass", normas.VersionUniclass);
                AgregarParClaveValor(body, "OmniClass Table 21 — Elementos", normas.TablaOmniClass21);
                AgregarParClaveValor(body, "OmniClass Table 23 — Productos", normas.TablaOmniClass23);

                // Estandares tecnico adicional
                if (!string.IsNullOrWhiteSpace(peb.Estandares.VersionRevit))
                {
                    AgregarSubtitulo(body, "Recursos Tecnicos y Software");
                    var est = peb.Estandares;
                    AgregarParClaveValor(body, "Version Revit", est.VersionRevit);
                    AgregarParClaveValor(body, "Software de Modelado", est.SoftwareModelado);
                    AgregarParClaveValor(body, "Software de Coordinacion", est.SoftwareCoordinacion);
                    AgregarParClaveValor(body, "Formato de Intercambio", est.FormatoIntercambio);
                    AgregarParClaveValor(body, "Esquema IFC", est.EsquemaIfc);
                    AgregarParClaveValor(body, "Nivel de Informacion (LOD/LOI)", est.NivelInformacion);
                    AgregarParClaveValor(body, "Plugins Requeridos", est.PluginsRequeridos);
                    AgregarParClaveValor(body, "Plantillas Revit", est.PlantillasRevit);
                }

                // C.3 Control de Calidad
                AgregarTitulo(body, "C.3  Control de Calidad — Metodos y Frecuencia");
                AgregarParClaveValor(body, "Metodos de Validacion", normas.MetodosValidacion);
                AgregarParClaveValor(body, "Frecuencia de Revision", normas.FrecuenciaRevision);
                AgregarParClaveValor(body, "Herramienta Clash Detection", normas.HerramientaClash);
                AgregarParClaveValor(body, "Herramienta Validacion IFC", normas.HerramientaValidacion);
                AgregarParClaveValor(body, "Responsable QC", normas.ResponsableQC);

                if (!string.IsNullOrWhiteSpace(peb.Colaboracion.PlataformaCDE))
                {
                    var col = peb.Colaboracion;
                    AgregarParClaveValor(body, "Flujo de Aprobacion", col.FlujoAprobacion);
                    AgregarParClaveValor(body, "Frecuencia de Coordinacion", col.FrecuenciaCoordinacion);
                    AgregarParClaveValor(body, "Herramienta RFI", col.HerramientaRFI);
                    AgregarParClaveValor(body, "Proceso RFI", col.ProcesoRFI);
                    AgregarParClaveValor(body, "Protocolo de Comunicacion", col.ProtocoloComunicacion);
                }

                // C.4 Reglas QA/QC
                AgregarTitulo(body, "C.4  Reglas de Auditoria QA/QC — Plugin Revit");
                AgregarParrafo(body, "Estas reglas son ejecutadas por el plugin de Revit para verificar el cumplimiento del LOIN y los codigos OmniClass.", cursiva: true);
                if (peb.ReglasAuditoria.Count > 0)
                    AgregarTablaSimple(body,
                        new[] { "#", "Categoria Revit", "Parametro", "Tipo Dato", "Condicion", "Valor Esperado", "OmniClass" },
                        peb.ReglasAuditoria.Select((r, i) =>
                            new[] { (i + 1).ToString(), r.CategoriaRevit, r.ParametroRequerido, r.TipoDato, r.Condicion, r.ValorEsperado, r.CodigoOmniClass }).ToArray());

                // Infraestructura TI
                if (!string.IsNullOrWhiteSpace(peb.Infraestructura.HardwareMinimo))
                {
                    AgregarTitulo(body, "Anexo — Requisitos de Infraestructura TI");
                    var infra = peb.Infraestructura;
                    AgregarParClaveValor(body, "Hardware Minimo", infra.HardwareMinimo);
                    AgregarParClaveValor(body, "Sistema Operativo", infra.SistemaOperativo);
                    AgregarParClaveValor(body, "Almacenamiento Local", infra.AlmacenamientoLocal);
                    AgregarParClaveValor(body, "Conexion de Red", infra.ConexionRed);
                    AgregarParClaveValor(body, "Plugins Revit", infra.PluginsRevit);
                    AgregarParClaveValor(body, "Software Adicional", infra.SoftwareAdicional);
                    AgregarParClaveValor(body, "Seguridad y Acceso", infra.Seguridad);
                    AgregarParClaveValor(body, "Plan de Capacitacion", infra.Capacitacion);
                }

                // ?? Pie de documento ??????????????????????????????????????????
                AgregarSaltoPagina(body);
                AgregarPieDocumento(body);

                mainPart.Document.Save();
            }
            return ms.ToArray();
        }

        // ????????????????????????????????????????????????????????????????????
        // HELPERS
        // ????????????????????????????????????????????????????????????????????

        private static void AgregarConfiguracionPagina(Body body)
        {
            var sectPr = new SectionProperties(
                new PageSize { Width = 12240, Height = 15840 },
                new PageMargin { Top = 1134, Bottom = 1134, Left = 1134, Right = 1134 }
            );
            body.AppendChild(sectPr);
        }

        private static void AgregarPortada(Body body, PEBContrato peb)
        {
            // Línea superior decorativa
            AgregarParagraphConColor(body, "??????????????????????????????????????????????????", ColorSecundario, 10, bold: false, centrado: true);
            AgregarParrafo(body, string.Empty);

            AgregarParagraphConColor(body, "PLAN DE EJECUCIÓN BIM", ColorPrimario, 28, bold: true, centrado: true);
            AgregarParagraphConColor(body, "BIM Execution Plan (BEP)", ColorSecundario, 16, bold: false, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, peb.InfoProyecto.NombreProyecto.ToUpper(), ColorPrimario, 18, bold: true, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, $"Fase: {peb.Fase}", "374151", 12, bold: false, centrado: true);
            AgregarParagraphConColor(body, $"Cliente: {peb.InfoProyecto.Cliente}", "374151", 12, bold: false, centrado: true);
            AgregarParagraphConColor(body, $"N° Contrato: {peb.InfoProyecto.NumeroContrato}", "374151", 12, bold: false, centrado: true);
            AgregarParagraphConColor(body, $"Ubicación: {peb.InfoProyecto.Ubicacion}", "374151", 12, bold: false, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, $"Fecha de Inicio: {peb.InfoProyecto.FechaInicio}     •     Fecha de Término: {peb.InfoProyecto.FechaFin}", "374151", 11, bold: false, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, "??????????????????????????????????????????????????", ColorSecundario, 10, bold: false, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, "Elaborado conforme a la norma ISO 19650-2 — Anexo A", "6B7280", 10, bold: false, centrado: true);
            AgregarParagraphConColor(body, $"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}", "6B7280", 10, bold: false, centrado: true);
        }

        private static void AgregarPieDocumento(Body body)
        {
            AgregarParagraphConColor(body, "?????????????????????????????????????????????????????", "9CA3AF", 10, bold: false, centrado: true);
            AgregarParagraphConColor(body, "FIRMA Y APROBACIÓN DEL DOCUMENTO", ColorPrimario, 13, bold: true, centrado: true);
            AgregarParrafo(body, string.Empty);
            AgregarTablaSimple(body,
                new[] { "Rol", "Nombre", "Firma", "Fecha" },
                new[]
                {
                    new[] { "BIM Manager", "", "_______________________", "___/___/______" },
                    new[] { "Coordinador BIM", "", "_______________________", "___/___/______" },
                    new[] { "Representante Cliente", "", "_______________________", "___/___/______" }
                });
            AgregarParrafo(body, string.Empty);
            AgregarParagraphConColor(body, $"Documento generado por PEB Automático · ISO 19650-2 · {DateTime.Now.Year}", "9CA3AF", 9, bold: false, centrado: true);
        }

        private static void AgregarTituloPrincipal(Body body, string texto)
        {
            var para = new Paragraph();
            var run = new Run();
            var props = new RunProperties();
            props.AppendChild(new Bold());
            props.AppendChild(new FontSize { Val = "32" });
            props.AppendChild(new Color { Val = ColorPrimario });
            run.AppendChild(props);
            run.AppendChild(new Text(texto));
            var paraPr = new ParagraphProperties();
            paraPr.AppendChild(new Justification { Val = JustificationValues.Center });
            paraPr.AppendChild(new SpacingBetweenLines { Before = "320", After = "160" });
            para.AppendChild(paraPr);
            para.AppendChild(run);
            body.AppendChild(para);

            var lineaPara = new Paragraph();
            var lineaRun = new Run();
            var lineaProps = new RunProperties();
            lineaProps.AppendChild(new Color { Val = ColorPrimario });
            lineaProps.AppendChild(new FontSize { Val = "8" });
            lineaRun.AppendChild(lineaProps);
            lineaRun.AppendChild(new Text("???????????????????????????????????????????????????????????????????????"));
            var lineaParaPr = new ParagraphProperties();
            lineaParaPr.AppendChild(new Justification { Val = JustificationValues.Center });
            lineaParaPr.AppendChild(new SpacingBetweenLines { Before = "0", After = "200" });
            lineaPara.AppendChild(lineaParaPr);
            lineaPara.AppendChild(lineaRun);
            body.AppendChild(lineaPara);
        }

        private static void AgregarTitulo(Body body, string texto)
        {
            var para = new Paragraph();
            var run = new Run();
            var props = new RunProperties();
            props.AppendChild(new Bold());
            props.AppendChild(new FontSize { Val = "28" });
            props.AppendChild(new Color { Val = ColorPrimario });
            run.AppendChild(props);
            run.AppendChild(new Text(texto));
            var paraPr = new ParagraphProperties();
            paraPr.AppendChild(new SpacingBetweenLines { Before = "240", After = "120" });
            para.AppendChild(paraPr);
            para.AppendChild(run);
            body.AppendChild(para);

            // Línea separadora
            var lineaPara = new Paragraph();
            var lineaRun = new Run();
            var lineaProps = new RunProperties();
            lineaProps.AppendChild(new Color { Val = ColorSecundario });
            lineaProps.AppendChild(new FontSize { Val = "8" });
            lineaRun.AppendChild(lineaProps);
            lineaRun.AppendChild(new Text("????????????????????????????????????????????????????????????????????????"));
            var lineaParaPr = new ParagraphProperties();
            lineaParaPr.AppendChild(new SpacingBetweenLines { Before = "0", After = "120" });
            lineaPara.AppendChild(lineaParaPr);
            lineaPara.AppendChild(lineaRun);
            body.AppendChild(lineaPara);
        }

        private static void AgregarSubtitulo(Body body, string texto)
        {
            var para = new Paragraph();
            var run = new Run();
            var props = new RunProperties();
            props.AppendChild(new Bold());
            props.AppendChild(new FontSize { Val = "22" });
            props.AppendChild(new Color { Val = ColorSecundario });
            run.AppendChild(props);
            run.AppendChild(new Text(texto));
            var paraPr = new ParagraphProperties();
            paraPr.AppendChild(new SpacingBetweenLines { Before = "200", After = "80" });
            para.AppendChild(paraPr);
            para.AppendChild(run);
            body.AppendChild(para);
        }

        private static void AgregarParrafo(Body body, string texto, bool cursiva = false, bool sangria = false)
        {
            var para = new Paragraph();
            var paraPr = new ParagraphProperties();
            paraPr.AppendChild(new SpacingBetweenLines { Before = "40", After = "40" });
            if (sangria)
                paraPr.AppendChild(new Indentation { Left = "360" });
            para.AppendChild(paraPr);
            var run = new Run();
            var props = new RunProperties();
            props.AppendChild(new FontSize { Val = "20" });
            if (cursiva) props.AppendChild(new Italic());
            props.AppendChild(new Color { Val = "374151" });
            run.AppendChild(props);
            run.AppendChild(new Text(texto) { Space = SpaceProcessingModeValues.Preserve });
            para.AppendChild(run);
            body.AppendChild(para);
        }

        private static void AgregarParClaveValor(Body body, string clave, string valor)
        {
            var para = new Paragraph();
            var paraPr = new ParagraphProperties();
            paraPr.AppendChild(new SpacingBetweenLines { Before = "40", After = "40" });
            para.AppendChild(paraPr);

            // Clave en negrita azul
            var runClave = new Run();
            var propsClave = new RunProperties();
            propsClave.AppendChild(new Bold());
            propsClave.AppendChild(new FontSize { Val = "20" });
            propsClave.AppendChild(new Color { Val = ColorPrimario });
            runClave.AppendChild(propsClave);
            runClave.AppendChild(new Text($"{clave}: ") { Space = SpaceProcessingModeValues.Preserve });

            // Valor normal
            var runValor = new Run();
            var propsValor = new RunProperties();
            propsValor.AppendChild(new FontSize { Val = "20" });
            propsValor.AppendChild(new Color { Val = "374151" });
            runValor.AppendChild(propsValor);
            runValor.AppendChild(new Text(string.IsNullOrWhiteSpace(valor) ? "—" : valor) { Space = SpaceProcessingModeValues.Preserve });

            para.AppendChild(runClave);
            para.AppendChild(runValor);
            body.AppendChild(para);
        }

        private static void AgregarParagraphConColor(Body body, string texto, string color, int tamanoPt, bool bold, bool centrado)
        {
            var para = new Paragraph();
            var paraPr = new ParagraphProperties();
            if (centrado)
                paraPr.AppendChild(new Justification { Val = JustificationValues.Center });
            paraPr.AppendChild(new SpacingBetweenLines { Before = "80", After = "80" });
            para.AppendChild(paraPr);

            var run = new Run();
            var props = new RunProperties();
            props.AppendChild(new FontSize { Val = (tamanoPt * 2).ToString() });
            props.AppendChild(new Color { Val = color });
            if (bold) props.AppendChild(new Bold());
            run.AppendChild(props);
            run.AppendChild(new Text(texto) { Space = SpaceProcessingModeValues.Preserve });
            para.AppendChild(run);
            body.AppendChild(para);
        }

        private static void AgregarTablaSimple(Body body, string[] cabeceras, string[][] filas)
        {
            var tabla = new Table();

            // Propiedades generales de la tabla
            var tblProps = new TableProperties();
            tblProps.AppendChild(new TableWidth { Width = "9638", Type = TableWidthUnitValues.Dxa });
            tblProps.AppendChild(new TableLayout { Type = TableLayoutValues.Autofit });
            var borders = new TableBorders();
            borders.AppendChild(new TopBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 6 });
            borders.AppendChild(new BottomBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 6 });
            borders.AppendChild(new LeftBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 6 });
            borders.AppendChild(new RightBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 6 });
            borders.AppendChild(new InsideHorizontalBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 4 });
            borders.AppendChild(new InsideVerticalBorder { Val = BorderValues.Single, Color = ColorBorde, Size = 4 });
            tblProps.AppendChild(borders);
            tabla.AppendChild(tblProps);

            // Fila de cabecera
            var filaCabecera = new TableRow();
            foreach (var cab in cabeceras)
            {
                var cell = new TableCell();
                var cellProps = new TableCellProperties();
                cellProps.AppendChild(new Shading { Val = ShadingPatternValues.Clear, Fill = ColorTablaHeader });
                cellProps.AppendChild(new TableCellMargin(
                    new TopMargin { Width = "80", Type = TableWidthUnitValues.Dxa },
                    new BottomMargin { Width = "80", Type = TableWidthUnitValues.Dxa },
                    new LeftMargin { Width = "120", Type = TableWidthUnitValues.Dxa },
                    new RightMargin { Width = "120", Type = TableWidthUnitValues.Dxa }));
                cell.AppendChild(cellProps);
                var para = new Paragraph();
                var run = new Run();
                var props = new RunProperties();
                props.AppendChild(new Bold());
                props.AppendChild(new FontSize { Val = "18" });
                props.AppendChild(new Color { Val = "FFFFFF" });
                run.AppendChild(props);
                run.AppendChild(new Text(cab));
                para.AppendChild(run);
                cell.AppendChild(para);
                filaCabecera.AppendChild(cell);
            }
            tabla.AppendChild(filaCabecera);

            // Filas de datos
            for (int i = 0; i < filas.Length; i++)
            {
                var fila = new TableRow();
                bool esPar = i % 2 == 1;
                foreach (var celda in filas[i])
                {
                    var cell = new TableCell();
                    var cellProps = new TableCellProperties();
                    if (esPar)
                        cellProps.AppendChild(new Shading { Val = ShadingPatternValues.Clear, Fill = ColorTablaFila });
                    cellProps.AppendChild(new TableCellMargin(
                        new TopMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
                        new BottomMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
                        new LeftMargin { Width = "120", Type = TableWidthUnitValues.Dxa },
                        new RightMargin { Width = "120", Type = TableWidthUnitValues.Dxa }));
                    cell.AppendChild(cellProps);
                    var para = new Paragraph();
                    var run = new Run();
                    var props = new RunProperties();
                    props.AppendChild(new FontSize { Val = "18" });
                    props.AppendChild(new Color { Val = "1F2937" });
                    run.AppendChild(props);
                    run.AppendChild(new Text(celda ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
                    para.AppendChild(run);
                    cell.AppendChild(para);
                    fila.AppendChild(cell);
                }
                tabla.AppendChild(fila);
            }

            body.AppendChild(tabla);
            AgregarParrafo(body, string.Empty);
        }

        private static void AgregarEstilos(MainDocumentPart mainPart)
        {
            var stylesPart = mainPart.AddNewPart<StyleDefinitionsPart>();
            stylesPart.Styles = new Styles();
            // Default paragraph font
            var docDefaults = new DocDefaults(
                new RunPropertiesDefault(
                    new RunPropertiesBaseStyle(
                        new RunFonts { Ascii = "Calibri", HighAnsi = "Calibri" },
                        new FontSize { Val = "20" })));
            stylesPart.Styles.AppendChild(docDefaults);
        }

        private static void AgregarSaltoPagina(Body body)
        {
            var para = new Paragraph(new Run(new Break { Type = BreakValues.Page }));
            body.AppendChild(para);
        }
    }
}
