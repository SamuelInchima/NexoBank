# 02. Diseño de Interacción, Casos en COP y Mecánicas (GDD)

## 1. Estética e Identidad Visual
NexoBank V2.0 abandona la metáfora de escritorio de Windows de la versión 1.0 y adopta la estética de una **aplicación bancaria corporativa moderna** combinada con objetos diegéticos manipulables:
* **Paleta principal:** Azul Marino (`#0A2540`), Azul Cian (`#0096D6`), Blanco Hielo (`#F4F9FD`).
* **Semántica:** Verde Esmeralda (`#0FB880` / `#00D63D`) para aprobaciones y progreso; Rojo Alerta (`#ED4242` / `#B91C1C`) para reportes, errores y últimos 15 segundos del reloj; Amarillo translúcido (`#F3F358`) para resaltado de pistas y Crema (`#F5ECDB`) para las hojas de la libreta.
* **Tipografía:** `LiberationSans SDF` (`TextMeshPro 3.0.7`) en los 100 componentes de texto de la escena.

## 2. Ejes Normativos (Libreta de Normas 2.5D — 4 Hojas)
1. **Habeas Data (Ley 1581 de 2012):** Solo el titular o quien presente Poder Notarial vigente puede consultar saldos o desbloquear tarjetas.
2. **SARLAFT (Circular Externa 027 de 2020):** Toda operación en efectivo igual o superior a `$10.000.000 COP` en el mismo día exige Formulario de Origen de Fondos; fraccionar montos («pitufeo») está prohibido.
3. **Firmas y Token Empresarial:** Los giros corporativos exigen documento físico original con firma verificada y/o Token Virtual Empresarial validado.
4. **Seguridad Digital:** Comunicados oficiales únicamente desde `@nexobank.com`; jamás abrir enlaces acortados (`bit.ly`) ni entregar claves o los 6 dígitos personales del Token.

## 3. Banco Activo de 6 Casos Aleatorios (COP)

| # | Expediente (`GameObject`) | Norma | Pistas | Mecánica / Evidencia | Decisión |
| :-: | :--- | :--- | :-: | :--- | :-: |
| 1 | `Tarjeta_Caso_1` — Correo Oficial de Intranet | Seguridad Digital | 2 | Remitente `seguridad@nexobank.com`, aviso informativo sin enlaces ni claves. | **APROBAR** |
| 2 | `Tarjeta_Caso_2` — Depósito Fraccionado | SARLAFT | 2 | Cliente NPC Manuel García (`RespiracionClienteUI`): `$27.000.000 COP` en 3 pagos de `$9.000.000 COP` sin Origen de Fondos. | **REPORTAR** |
| 3 | `Tarjeta_Caso_3` — Smishing por WhatsApp | Seguridad Digital | 3 | Número externo `+57 314 000 9988` suplantando directivo con enlace `bit.ly/cierre-nexo26` pidiendo usuario de cajero. | **REPORTAR** |
| 4 | `Tarjeta_Caso_4` — Desbloqueo sin Titular | Habeas Data | 2 | Clienta NPC Carmen Díaz (`RespiracionClienteUI`) en urgencia médica con acta de matrimonio pero sin Poder Notarial vigente. | **REPORTAR** |
| 5 | `Tarjeta_Caso_5` — Giro Empresarial Validado | Firmas y Token | 2 | **Impresora 2D en 4 pasos (`ImpresoraCasoUI`)**: nómina Constructora Andina por `$60.000.000 COP` con firma original y Token validado. | **APROBAR** |
| 6 | `Tarjeta_Caso_6` — Llamada de Vishing | Seguridad Digital | 3 | **Llamada entrante (`LlamadaVishingUI`)**: timbre en bucle y audio de voz (`AudioCasoVishing.mp3`) pidiendo los 6 dígitos del Token. | **REPORTAR** |

## 4. Gamificación, Ayudas y Medallas
* **Cronómetro global:** 5 minutos (`300 s`), pausado durante el feedback y con alerta roja, pulso de escala y tic-tac en los últimos 15 segundos.
* **Vidas y rachas:** 3 estrellas de vida; cada error descuenta 1 estrella y reinicia la racha (`Racha xN` visible desde 2 aciertos seguidos).
* **Ayudas cognitivas:** Cajón lateral tutorial de 3 pasos en el ingreso, Barra de Guía contextual con aviso automático tras 15 segundos sin encontrar pistas, Libreta 2.5D y Zoom/Arrastre con botón `Centrar`.
* **Medallas del Certificado:**
  * **Cero Fraude:** sin agotar tiempo, 0 fallos digitales y `>= 4` aciertos.
  * **Guardián de Normas:** sin agotar tiempo, 0 fallos normativos y `>= 4` aciertos.
  * **Velocidad:** finalizar con `>= 60 s` restantes y efectividad `>= 80%`.
