# NexoBank Simulator (V2.0) — Simulador Interactivo de Inducción Bancaria

**Aprende a frenar fraudes y aplicar normas bancarias reales en turnos interactivos de 5 minutos, no desde un PDF.**

**NexoBank Simulator V2.0** es un *serious game* de simulación operacional desarrollado en **Unity 2022.3.62f3 LTS (2D / UI)** e inspirado en la inspección documental de *Papers, Please* y la gamificación ágil de *Duolingo*. Está diseñado para entrenar y diagnosticar a nuevos colaboradores de cooperativas de ahorro, microfinancieras, entidades bancarias y centros BPO durante su etapa de inducción.

\---

## Acceso al MVP Jugable

* **Versión Web (WebGL — sin instalar):** https://samiinchima.itch.io/nexobank
* **Versión Escritorio Windows 64 bits (`.exe` con respaldo local cifrado):** https://github.com/SamuelInchima/NexoBank/releases/tag/v2.0

\---

## Problema y Solución

### El Problema

Las capacitaciones bancarias tradicionales dependen de manuales PDF extensos y cuestionarios pasivos de opción múltiple. Los colaboradores nuevos memorizan respuestas sin desarrollar criterio bajo presión, exponiendo a la entidad a pérdidas económicas, ataques de ingeniería social y sanciones regulatorias (Habeas Data y SARLAFT).

### La Solución (NexoBank V2.0)

Un **turno laboral unificado de 5 minutos (300 segundos)** compuesto por **6 casos aleatorios en pesos colombianos (COP)** que mezclan atención presencial en ventanilla, operaciones empresariales y ciberataques multicanal (*phishing, smishing y vishing*). Para resolver cada caso, el colaborador debe:

1. **Ejecutar acciones diegéticas** cuando el expediente lo requiere (imprimir la orden empresarial en o contestar la llamada de vishing con audio de voz).
2. **Detectar pistas clicables** directamente sobre la evidencia para analizarlas en tiempo real en el **Escáner de Pistas**.
3. **Consultar la Libreta de Normas 2.5D** de 4 hojas y usar **Zoom / Arrastre** con botón rápido de centrado.
4. **Estampar APROBAR o REPORTAR**, recibiendo retroalimentación normativa inmediata, rachas de aciertos y un certificado final con **3 medallas**, mientras el **Panel de Supervisor** consolida **3 KPIs ejecutivos** con respaldo local cifrado y sincronización en la nube.

\---

## Ficha Técnica y Tecnologías

* **Motor:** Unity `2022.3.62f3 LTS` (Plantilla 2D Built-in Render Pipeline, Forward, Linear)
* **Lenguaje:** C# (`.NET Standard 2.1`) — **15 scripts modulares**, 0 errores y 0 advertencias de compilación
* **Interfaz:** Escena única (`Assets/Scenes/NexoBank.unity`), `Canvas` `1920x1080` (`Match 0.5`), `TextMeshPro 3.0.7` (`LiberationSans SDF`)
* **Persistencia Híbrida:** `UnityWebRequest` (HTTPS hacia Google Apps Script/Sheets) + respaldo local cifrado (`XOR + Base64`, `.csv` UTF-8 con BOM e informe `.html` imprimible a PDF protegidos con `#if !UNITY\\\\\\\_WEBGL`)
* **Despliegue:** Windows 64 bits (`StandaloneWindows64`) y WebGL (`Compression Format: Disabled`)
* **Auditoría de Calidad:** Verificado mediante servidor MCP de Unity (`0` errores de compilación, `0` referencias rotas sobre `304` objetos UI)

\---

## Autoría y Contexto Académico

* **Autor y Desarrollador:** Samuel Estiven González Inchima
* **Programa:** Tecnólogo en Desarrollo de Videojuegos y Entornos Interactivos — Ficha `3171050`
* **Instructor:** Eddier Yair Liberato Cuenca
* **Institución:** Servicio Nacional de Aprendizaje (SENA) — Centro de la Industria, la Empresa y los Servicios, Regional Neiva - Huila

