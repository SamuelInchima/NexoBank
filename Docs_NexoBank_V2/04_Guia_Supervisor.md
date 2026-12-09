# 04. Guía del Supervisor, Privacidad y Reportes

## 1. Acceso al Panel Administrativo
1. Desde el Menú Principal, haga clic en el botón **Admin**.
2. Ingrese la contraseña del supervisor en el campo enmascarado (`ContentType: Password`).
3. El sistema sincroniza la clave vigente desde el servidor remoto (`GET ?accion=obtenerClave`) o utiliza la clave local cifrada en `PlayerPrefs`.

## 2. Mini-Dashboard Ejecutivo (3 KPIs)
Al ingresar, `GestorSupervisor.cs` procesa el historial compacto (`Fecha | Colaborador | Efectividad% | Tiempo | Estado | Brechas`) y calcula en tiempo real:
* **Colaboradores Evaluados:** cantidad total de turnos registrados.
* **Efectividad Promedio:** porcentaje medio de aciertos del equipo.
* **Brecha Principal:** norma con mayor incidencia de fallos (`Habeas Data`, `SARLAFT`, `Token` o `Seguridad Digital`) para focalizar los refuerzos de capacitación.

## 3. Persistencia Híbrida y Exportación

| Funcionalidad | Windows 64 bits (`.exe`) | Navegador (`WebGL`) |
| :--- | :--- | :--- |
| **Sincronización en la nube (Google Sheets)** | Activa vía `UnityWebRequest` (`HTTPS`) | Activa vía `UnityWebRequest` (`HTTPS`) |
| **Respaldo local cifrado (`.dat` XOR + Base64)** | Activo en `Application.persistentDataPath` | Omitido por sandbox (`#if !UNITY_WEBGL`) |
| **Descargar Excel** | Abre `Resultados_NexoBank.csv` (UTF-8 con BOM y `;`) o fallback nube | Abre descarga directa `.xlsx` en nube |
| **Exportar Informe PDF** | Genera `Informe_Oficial_NexoBank.html` listo para imprimir a PDF | Usar descarga Excel en nube |
| **Cambiar Clave Global / Borrar Historial** | Actualiza nube y respaldo local | Actualiza servidor remoto |

## 4. Configuración Segura de Endpoints y Privacidad
* **Minimización de datos (Ley 1581):** El aplicativo solicita únicamente nombre corto o código de colaborador (por ejemplo, `EMP-104`) y sanitiza delimitadores (`|` y `;`) antes de almacenar registros.
* **Configuración de despliegue:** Por seguridad, las URLs productivas y la llave de cifrado no se publican en documentación abierta; deben configurarse en el Inspector de `GameManager -> GestorSupervisor` usando `<URL_SERVIDOR_NUBE>` y `<URL_DESCARGA_EXCEL_NUBE>`.
* **Escalamiento corporativo:** Gracias al desacople mediante peticiones HTTP estándar, el endpoint de piloto en Google Apps Script puede reemplazarse por Firebase, Supabase o un servidor bancario interno con autenticación por roles sin modificar la lógica del simulador.
