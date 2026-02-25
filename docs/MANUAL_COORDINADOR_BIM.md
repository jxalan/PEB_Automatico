# Manual del Coordinador BIM
## Sistema PEB_Automatico — ISO 19650-2 / MEF Formato N°05

---

## 1. Cómo generar un PEB con IA

1. Abre la aplicación en tu navegador.
2. En el selector **Tipo de Proyecto**, elige el que corresponde (Residencial, Infraestructura, Hospital, Data Center o General).
3. En el selector **Modelo IA**, elige:
   - **? phi3.5** — Para uso diario y pruebas (~1 min)
   - **?? mistral** — Para entrega final al cliente (~4 min)
4. Pega el texto completo del EIR en el área de texto.
5. Pulsa **Asistente IA — Generar PEB**.
6. Espera a que la barra de progreso llegue al 100%.
7. Revisa cada sección con el wizard (pasos 1 a 4).
8. Exporta el PEB en formato DOCX o JSON.

---

## 2. Qué revisar en el PEB generado

### Sección A — Datos del Proyecto
- Verifica que el código CUI, nombre y cliente sean correctos.
- Comprueba fechas de inicio y fin.

### Sección B — Estrategia BIM
- Revisa que los Usos BIM coincidan con los del EIR.
- Verifica los hitos de entrega y sus fechas.

### Sección C — Normas y QA/QC
- Comprueba que el sistema de clasificación es el correcto (Uniclass 2015 / OmniClass).
- Revisa las reglas de auditoría generadas para el plugin Revit.

---

## 3. Indicadores de Confianza

Cada sección del PEB muestra un badge de confianza:

| Badge | Significado |
|-------|-------------|
| ?? **Alta** | Dato extraído literalmente del EIR |
| ?? **Media** | Dato inferido del contexto del EIR |
| ?? **Baja** | Dato generado por defecto (no estaba en el EIR) |

**Acción recomendada:** Revisa manualmente todas las secciones con confianza Baja o Media.

---

## 4. Validación EIR ? PEB

Después de generar el PEB, en la página principal encontrarás la sección colapsable **Validación EIR ? PEB**:

1. Pulsa **Ejecutar Validación**.
2. El sistema analiza qué secciones del PEB tienen respaldo en el EIR original.
3. La barra de progreso muestra el porcentaje de cobertura.
4. Los requisitos faltantes (en rojo) son las secciones que debes completar manualmente.

---

## 5. Exportar a DOCX

1. Ve al **Paso 5: Generar** en el wizard.
2. Pulsa **?? Descargar PEB (.docx)**.
3. El archivo generado incluye:
   - Portada institucional
   - Tabla de contenidos
   - Sección A: Datos del proyecto, equipo y matriz RACI
   - Sección B: Objetivos BIM, hitos y configuración CDE
   - Sección C: Nomenclatura, clasificación OmniClass, reglas QA/QC

---

## 6. Historial de Versiones

Accede desde el menú lateral **?? Historial**:

- Ver todas las versiones guardadas con fecha, revisión y estado.
- Descargar cualquier versión anterior en JSON.
- Eliminar versiones obsoletas.

Para guardar una nueva versión, en el Paso 5 completa:
- **Código de revisión**: P01, C01, A01 (Preliminar/Coordinación/Aprobado)
- **Estado**: Preliminar, Coordinación o Aprobado
- **Autor**: Tu nombre o el del equipo

---

## 7. Glosario BIM

| Término | Definición |
|---------|------------|
| **EIR** | Exchange Information Requirements — Requisitos de información del cliente |
| **PEB / BEP** | Plan de Ejecución BIM / BIM Execution Plan |
| **LOD** | Level of Development — Nivel de desarrollo geométrico |
| **LOI** | Level of Information — Nivel de información alfanumérica |
| **LOIN** | Level of Information Need — Necesidad de información (LOD + LOI) |
| **CDE** | Common Data Environment — Entorno Común de Datos |
| **IFC** | Industry Foundation Classes — Formato estándar de intercambio BIM |
| **COBie** | Construction Operations Building Information Exchange |
| **Clash Detection** | Detección de interferencias entre modelos |
| **WIP** | Work In Progress — Trabajo en progreso (estado CDE) |
| **RACI** | Responsable, Autorizado, Consultado, Informado |
| **ISO 19650** | Estándar internacional para gestión de información en proyectos BIM |
| **Uniclass 2015** | Sistema de clasificación de elementos de construcción |
| **OmniClass** | Sistema de clasificación norteamericano para construcción |
