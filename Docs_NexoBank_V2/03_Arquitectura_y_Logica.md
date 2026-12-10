# 03. Arquitectura Técnica, 15 Scripts C# y Flujo del Sistema

## 1. Patrón de Arquitectura
NexoBank V2.0 opera bajo un patrón de **Hub Centralizado sobre Escena Única** (`Assets/Scenes/NexoBank.unity`, índice `0` en `Build Settings`). El objeto coordinador `GameManager` aloja los gestores centrales y las fuentes de audio, mientras los componentes especializados adjuntos al `Canvas` (`1920x1080`, `Match 0.5`) manejan las interacciones diegéticas.

## 2. Diagrama de Flujo del Sistema

```mermaid
flowchart TD
    A[Inicio: Windows .exe / WebGL] --> B[Intro Cinemática - Saltable con ESPACIO]
    B --> C[Menú Principal - 5 Accesos]
    C -->|Configuración / Manual| D[Panel Opciones / Instrucciones]
    D --> C
    C -->|Admin| E[Login Supervisor -> Mini-Dashboard 3 KPIs]
    E --> C
    C -->|NexoBank App| F[Ingreso de Turno + Guía Rápida 3 Pasos]
    F -->|Iniciar Turno| G[Turno Activo: Barajado Fisher-Yates de 6 Casos]
    G --> H[Inspección: Impresora / Llamada + Pistas + Escáner + Libreta 2.5D]
    H --> I[Sello: APROBAR o REPORTAR]
    I --> J{¿Decisión Correcta?}
    J -->|Sí| K[Franja Verde + Racha + Mantiene Vidas]
    J -->|No| L[Franja Roja + Temblor + -1 Estrella + Registra Brecha]
    K --> M{¿6 Casos, 0 Vidas o Reloj = 0?}
    L --> M
    M -->|No| H
    M -->|Sí| N[Resumen Final + 3 Medallas + Guardado Nube y Local Cifrado]
    N -->|Reintentar| G
    N -->|Menú| C
```

## 3. Inventario Real de los 15 Scripts (`Assets/Scripts/`)

| Script (`.cs`) | Ubicación | Responsabilidad Principal |
| :--- | :--- | :--- |
| `GestorIntroCinematica.cs` | `GameManager` | Fundidos de pantalla negra y salto con `[ESPACIO]` (Input Dual). |
| `GestorMenuPrincipal.cs` | `GameManager` | Navegación entre paneles, validación de identificador y salida. |
| `GestorTurnoEscritorio.cs` | `GameManager` | Mezcla Fisher-Yates de `DatosCasoTurno[]`, reloj `300 s`, pistas, vidas, rachas, sellos, feedback y medallas. |
| `GestorSupervisor.cs` | `GameManager` | Login admin, 3 KPIs, sincronización HTTPS, cifrado local `XOR+Base64`, CSV BOM y reporte HTML/PDF. |
| `GestorAudio.cs` | `GameManager` | Música en bucle y 12 SFX mediante `PlayOneShot` (+ `Audio_Voz_Vishing`). |
| `GestorOpciones.cs` | `GameManager` | Brillo, volúmenes de música/SFX, silencio y pantalla completa. |
| `EfectosTurnoUI.cs` | `GameManager` | Biblioteca auxiliar de corrutinas de animación UI. |
| `PistaClicable.cs` | 14 zonas `Pista_*` | Activa resaltador amarillo y envía análisis al Escáner de Pistas. |
| `ImpresoraCasoUI.cs` | `Tarjeta_Caso_5` | Impresión escalonada en 4 pasos bajo `RectMask2D` con audio dedicado. |
| `LlamadaVishingUI.cs` | `Tarjeta_Caso_6` | Tapa de llamada entrante, timbre en bucle y reproducción diferida de voz. |
| `ManualLibreta.cs` | `Panel_Manual_Normas` | Libreta normativa de 4 hojas con giro 2.5D, sombreado y audio de papel. |
| `GuiaDesplegableUI.cs` | `Caja_Guia_Rapida` | Cajón lateral deslizable en 3 pasos con pestaña animada. |
| `ZoomYMoverUI.cs` | 3 contenedores UI | Arrastre con límites, zoom con rueda del ratón y recentrado. |
| `EfectoBotonTecla.cs` | 14 botones UI | Hundimiento táctil elástico (`OnPointerDown` / `OnPointerUp`). |
| `RespiracionClienteUI.cs` | 2 NPCs (Casos 2 y 4) | Respiración sinusoidal continua en retratos 2D de clientes. |

## 4. Auditoría Técnica Verificada (MCP)
* **Compilación C#:** `0` errores y `0` advertencias.
* **Referencias en escena:** `0` referencias rotas y `0` scripts faltantes en `NexoBank.unity`.
* **Auditoría UI:** `304` objetos escaneados, `0` errores y `0` defectos de bordes `Sliced`; los 100 textos TMP y elementos decorativos tienen `Raycast Target = false`.
* **Multiplataforma:** Compatibilidad verificada con `#if !UNITY_WEBGL` para I/O local y `#if ENABLE_INPUT_SYSTEM` para teclado.
