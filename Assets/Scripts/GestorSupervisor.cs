using UnityEngine;
using TMPro;
using System.IO;
using System;
using System.Text;
using System.Collections;
using UnityEngine.Networking;

public class GestorSupervisor : MonoBehaviour
{
    [Header("Registro del Colaborador")]
    public TMP_InputField inputNombreJugador;

    [Header("Panel de Contraseña (Login Supervisor)")]
    public GameObject panelLoginSupervisor;
    public TMP_InputField inputClaveSupervisor;
    public TextMeshProUGUI textoErrorClave;
    public string claveSecreta = "Nexo2026";

    [Header("Cambiar Contraseña Global")]
    public TMP_InputField inputNuevaClaveGlobal;
    public TextMeshProUGUI textoConfirmacionClave;

    [Header("Mini-Dashboard Ejecutivo (3 Indicadores)")]
    public GameObject panelHistorialSupervisor;
    public TextMeshProUGUI textoKpiEvaluados;
    public TextMeshProUGUI textoKpiPromedio;
    public TextMeshProUGUI textoKpiBrecha;
    public TextMeshProUGUI textoPantallaHistorial;
    public TextMeshProUGUI textoEstadoExportacion;
    public GameObject botonExportarResultados;

    [Header("Confirmación de Borrado")]
    public GameObject panelConfirmarBorrado;

    [Header("Servidor en la Nube y Excel")]
    public string urlServidorNube = "";
    public string urlDescargaExcelNube = "";
    public string carpetaRedCompartidaOpcional = "";

    [Header("Conexión con Sonidos")]
    public GestorAudio scriptAudio;

    private string rutaArchivoHistorial;
    private string rutaArchivoCSV;
    private string ultimoHistorialCargado = "";
    private Coroutine corrutinaTextoConfirmacion;
    private readonly string llaveSeguridadInterna = "ClaveCifrado_NexoBank_SENA_2026";

    void Start()
    {
#if UNITY_WEBGL
        if (botonExportarResultados != null)
            botonExportarResultados.SetActive(false);
#else
        try
        {
            if (!string.IsNullOrEmpty(carpetaRedCompartidaOpcional) && Directory.Exists(carpetaRedCompartidaOpcional))
            {
                rutaArchivoHistorial = Path.Combine(carpetaRedCompartidaOpcional, "Historial_Protegido_NexoBank.dat");
                rutaArchivoCSV = Path.Combine(carpetaRedCompartidaOpcional, "Resultados_NexoBank.csv");
            }
            else
            {
                rutaArchivoHistorial = Path.Combine(Application.persistentDataPath, "Historial_Protegido_NexoBank.dat");
                rutaArchivoCSV = Path.Combine(Application.persistentDataPath, "Resultados_NexoBank.csv");
            }
        }
        catch (Exception errorRuta)
        {
            Debug.LogWarning("No se pudo preparar la ruta local: " + errorRuta.Message);
            rutaArchivoHistorial = Path.Combine(Application.persistentDataPath, "Historial_Protegido_NexoBank.dat");
            rutaArchivoCSV = Path.Combine(Application.persistentDataPath, "Resultados_NexoBank.csv");
        }
#endif

        if (panelLoginSupervisor != null) panelLoginSupervisor.SetActive(false);
        if (panelHistorialSupervisor != null) panelHistorialSupervisor.SetActive(false);
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);
        if (textoErrorClave != null) textoErrorClave.text = "";
        if (textoConfirmacionClave != null) textoConfirmacionClave.text = "";
        if (textoEstadoExportacion != null) textoEstadoExportacion.text = "";

        if (PlayerPrefs.HasKey("ClaveSupervisorCifrada"))
        {
            claveSecreta = DescifrarTexto(PlayerPrefs.GetString("ClaveSupervisorCifrada"), "Nexo2026");
        }

        if (!string.IsNullOrEmpty(urlServidorNube) && Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(CorrutinaSincronizarClaveGlobal());
        }
    }

    private IEnumerator CorrutinaSincronizarClaveGlobal()
    {
        using (UnityWebRequest peticion = UnityWebRequest.Get(urlServidorNube + "?accion=obtenerClave"))
        {
            yield return peticion.SendWebRequest();

            if (peticion.result == UnityWebRequest.Result.Success && !string.IsNullOrEmpty(peticion.downloadHandler.text))
            {
                string claveDescargada = peticion.downloadHandler.text.Trim();
                if (claveDescargada.Length >= 4)
                {
                    claveSecreta = claveDescargada;
                    PlayerPrefs.SetString("ClaveSupervisorCifrada", CifrarTexto(claveSecreta));
                    PlayerPrefs.Save();
                }
            }
        }
    }

    public void BotonCambiarContraseñaGlobal()
    {
        if (inputNuevaClaveGlobal == null || string.IsNullOrWhiteSpace(inputNuevaClaveGlobal.text))
        {
            MostrarConfirmacionTemporal("Escribe una contraseña válida.");
            return;
        }

        claveSecreta = inputNuevaClaveGlobal.text.Trim();
        PlayerPrefs.SetString("ClaveSupervisorCifrada", CifrarTexto(claveSecreta));
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(urlServidorNube) && Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(CorrutinaSubirNuevaClaveGlobal(claveSecreta));
        }
        else
        {
            MostrarConfirmacionTemporal("¡Contraseña actualizada localmente!");
        }

        inputNuevaClaveGlobal.text = "";
    }

    private IEnumerator CorrutinaSubirNuevaClaveGlobal(string nuevaClave)
    {
        if (textoConfirmacionClave != null)
            textoConfirmacionClave.text = "Actualizando contraseña en la nube...";

        WWWForm paquete = new WWWForm();
        paquete.AddField("accion", "cambiarClave");
        paquete.AddField("nuevaClave", nuevaClave);

        using (UnityWebRequest peticion = UnityWebRequest.Post(urlServidorNube, paquete))
        {
            yield return peticion.SendWebRequest();

            if (peticion.result == UnityWebRequest.Result.Success)
            {
                if (scriptAudio != null) scriptAudio.ReproducirAcierto();
                MostrarConfirmacionTemporal("¡Contraseña global actualizada!");
            }
            else
            {
                MostrarConfirmacionTemporal("Actualizada en este equipo (sin conexión).");
            }
        }
    }

    private void MostrarConfirmacionTemporal(string mensaje)
    {
        if (textoConfirmacionClave == null) return;

        if (corrutinaTextoConfirmacion != null)
            StopCoroutine(corrutinaTextoConfirmacion);

        corrutinaTextoConfirmacion = StartCoroutine(CorrutinaLimpiarConfirmacion(mensaje));
    }

    private IEnumerator CorrutinaLimpiarConfirmacion(string mensaje)
    {
        textoConfirmacionClave.text = mensaje;
        yield return new WaitForSeconds(3f);
        textoConfirmacionClave.text = "";
    }

    public void GuardarEvaluacionJugador(string nombreModulo, int promedio, int segundosUsados, string estadoCorto, string diagnosticoLargo, string normasFalladas)
    {
        GuardarEvaluacionJugador(nombreModulo, promedio, segundosUsados, 0, estadoCorto, diagnosticoLargo, normasFalladas);
    }

    public void GuardarEvaluacionJugador(string nombreModulo, int promedio, int segundosUsados, int clicsTurno, string estadoCorto, string diagnosticoLargo, string normasFalladas)
    {
        string codigoEmpleado = "COLAB-ANON";
        if (inputNombreJugador != null && !string.IsNullOrEmpty(inputNombreJugador.text))
        {
            codigoEmpleado = inputNombreJugador.text.Trim().Replace("|", "-").Replace(";", ",");
        }

        string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string brechasLimpias = string.IsNullOrEmpty(normasFalladas) ? "Ninguna" : normasFalladas.Replace("|", "-").Replace(";", ",");

        string lineaCompacta = fechaActual + " | " + codigoEmpleado + " | " + promedio + "% | " + segundosUsados + "s | " + clicsTurno + " clics | " + estadoCorto + " | " + brechasLimpias;

#if !UNITY_WEBGL
        string historialAnterior = LeerYDescifrarArchivoLocal();
        string historialActualizado = historialAnterior + lineaCompacta + "\n";
        string textoCifrado = CifrarTexto(historialActualizado);

        try
        {
            PlayerPrefs.SetString("RespaldoHistorialCifrado", textoCifrado);
            PlayerPrefs.Save();
        }
        catch (Exception errorPrefs)
        {
            Debug.LogWarning("No se pudo guardar el respaldo en PlayerPrefs: " + errorPrefs.Message);
        }

        try
        {
            string carpeta = Path.GetDirectoryName(rutaArchivoHistorial);
            if (!string.IsNullOrEmpty(carpeta) && !Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            File.WriteAllText(rutaArchivoHistorial, textoCifrado);
        }
        catch (Exception errorDat)
        {
            Debug.LogWarning("No se pudo guardar el archivo .dat local (permisos o bloqueo): " + errorDat.Message);
        }

        try
        {
            string carpetaCsv = Path.GetDirectoryName(rutaArchivoCSV);
            if (!string.IsNullOrEmpty(carpetaCsv) && !Directory.Exists(carpetaCsv))
                Directory.CreateDirectory(carpetaCsv);

            UTF8Encoding utf8ConTildes = new UTF8Encoding(true);
            if (!File.Exists(rutaArchivoCSV))
            {
                File.WriteAllText(rutaArchivoCSV, "Fecha;Colaborador;Evaluacion;Efectividad;TiempoSeg;Clics;Estado;Brechas\n", utf8ConTildes);
            }

            string filaExcel = fechaActual + ";" + codigoEmpleado + ";" + nombreModulo + ";" + promedio + "%;" + segundosUsados + ";" + clicsTurno + ";" + estadoCorto + ";" + brechasLimpias + "\n";
            File.AppendAllText(rutaArchivoCSV, filaExcel, utf8ConTildes);
            Debug.Log("CSV local guardado en: " + rutaArchivoCSV);
        }
        catch (Exception errorCsv)
        {
            Debug.LogWarning("No se pudo guardar el archivo .csv local (puede estar abierto en Excel): " + errorCsv.Message);
        }
#endif

        if (!string.IsNullOrEmpty(urlServidorNube) && Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(CorrutinaEnviarReporteNube(fechaActual, codigoEmpleado, nombreModulo, promedio + "%", estadoCorto, lineaCompacta));
        }
    }

    private IEnumerator CorrutinaEnviarReporteNube(string fecha, string empleado, string modulo, string puntaje, string diagnostico, string lineaCompacta)
    {
        WWWForm paqueteDatos = new WWWForm();
        paqueteDatos.AddField("accion", "guardar");
        paqueteDatos.AddField("fecha", fecha);
        paqueteDatos.AddField("empleado", empleado);
        paqueteDatos.AddField("modulo", modulo);
        paqueteDatos.AddField("puntaje", puntaje);
        paqueteDatos.AddField("diagnostico", diagnostico);
        paqueteDatos.AddField("bloqueCompleto", lineaCompacta);

        using (UnityWebRequest peticionWeb = UnityWebRequest.Post(urlServidorNube, paqueteDatos))
        {
            yield return peticionWeb.SendWebRequest();
        }
    }

    private IEnumerator CorrutinaDescargarHistorialNube()
    {
        textoPantallaHistorial.text = "Conectando con el servidor de NexoBank...\nCalculando indicadores del equipo...";

        using (UnityWebRequest peticionWeb = UnityWebRequest.Get(urlServidorNube + "?accion=historial"))
        {
            yield return peticionWeb.SendWebRequest();

            if (peticionWeb.result == UnityWebRequest.Result.Success && !string.IsNullOrEmpty(peticionWeb.downloadHandler.text))
            {
                ProcesarYMostrarDashboard(peticionWeb.downloadHandler.text);
            }
            else
            {
                ProcesarYMostrarDashboard(LeerYDescifrarArchivoLocal());
            }
        }
    }

    private void ProcesarYMostrarDashboard(string textoCrudo)
    {
        ultimoHistorialCargado = textoCrudo;

        if (string.IsNullOrEmpty(textoCrudo))
        {
            if (textoKpiEvaluados != null) textoKpiEvaluados.text = "Evaluados: 0";
            if (textoKpiPromedio != null) textoKpiPromedio.text = "Promedio: 0%";
            if (textoKpiBrecha != null) textoKpiBrecha.text = "Mayor brecha: Ninguna";
            textoPantallaHistorial.text = "Aún no hay turnos registrados en NexoBank.";
            return;
        }

        string[] lineas = textoCrudo.Split('\n');
        int totalEvaluados = 0;
        int sumaPuntajes = 0;

        int fallosHabeas = 0;
        int fallosSarlaft = 0;
        int fallosToken = 0;
        int fallosDigital = 0;

        string tablaLimpia = "FECHA | COLABORADOR | EFECTIVIDAD | TIEMPO | CLICS | ESTADO | BRECHAS\n";
        tablaLimpia += "-----------------------------------------------------------------------------\n";

        for (int i = 0; i < lineas.Length; i++)
        {
            string linea = lineas[i].Trim();
            if (string.IsNullOrEmpty(linea)) continue;

            string[] partes = linea.Split('|');
            if (partes.Length >= 6)
            {
                totalEvaluados++;
                tablaLimpia += linea + "\n";

                string textoPorcentaje = partes[2].Replace("%", "").Trim();
                int puntajeNumero = 0;
                if (int.TryParse(textoPorcentaje, out puntajeNumero))
                {
                    sumaPuntajes += puntajeNumero;
                }

                string brechas = (partes.Length >= 7) ? partes[6] : partes[5];
                if (brechas.Contains("Habeas")) fallosHabeas++;
                if (brechas.Contains("SARLAFT")) fallosSarlaft++;
                if (brechas.Contains("Token")) fallosToken++;
                if (brechas.Contains("Digital")) fallosDigital++;
            }
        }

        int promedioEquipo = (totalEvaluados > 0) ? (sumaPuntajes / totalEvaluados) : 0;

        string mayorBrecha = "Ninguna";
        int maxFallos = 0;

        if (fallosHabeas > maxFallos) { maxFallos = fallosHabeas; mayorBrecha = "Habeas Data (" + fallosHabeas + " fallos)"; }
        if (fallosSarlaft > maxFallos) { maxFallos = fallosSarlaft; mayorBrecha = "SARLAFT (" + fallosSarlaft + " fallos)"; }
        if (fallosToken > maxFallos) { maxFallos = fallosToken; mayorBrecha = "Firmas/Token (" + fallosToken + " fallos)"; }
        if (fallosDigital > maxFallos) { maxFallos = fallosDigital; mayorBrecha = "Seguridad Digital (" + fallosDigital + " fallos)"; }

        if (textoKpiEvaluados != null) textoKpiEvaluados.text = "Evaluados: " + totalEvaluados;
        if (textoKpiPromedio != null) textoKpiPromedio.text = "Promedio: " + promedioEquipo + "%";
        if (textoKpiBrecha != null) textoKpiBrecha.text = "Brecha principal: " + mayorBrecha;

        textoPantallaHistorial.text = (totalEvaluados > 0) ? tablaLimpia : "Aún no hay turnos en formato ejecutivo.";
    }

    private IEnumerator CorrutinaBorrarHistorialNube()
    {
        WWWForm formBorrar = new WWWForm();
        formBorrar.AddField("accion", "borrar");

        using (UnityWebRequest peticionWeb = UnityWebRequest.Post(urlServidorNube, formBorrar))
        {
            yield return peticionWeb.SendWebRequest();
        }
    }

    private string CifrarTexto(string textoNormal)
    {
        byte[] bytesTexto = Encoding.UTF8.GetBytes(textoNormal);
        byte[] bytesLlave = Encoding.UTF8.GetBytes(llaveSeguridadInterna);

        for (int i = 0; i < bytesTexto.Length; i++)
        {
            bytesTexto[i] = (byte)(bytesTexto[i] ^ bytesLlave[i % bytesLlave.Length]);
        }
        return Convert.ToBase64String(bytesTexto);
    }

    private string DescifrarTexto(string textoEnBase64, string valorPorDefecto = "")
    {
        try
        {
            byte[] bytesCifrados = Convert.FromBase64String(textoEnBase64);
            byte[] bytesLlave = Encoding.UTF8.GetBytes(llaveSeguridadInterna);

            for (int i = 0; i < bytesCifrados.Length; i++)
            {
                bytesCifrados[i] = (byte)(bytesCifrados[i] ^ bytesLlave[i % bytesLlave.Length]);
            }
            return Encoding.UTF8.GetString(bytesCifrados);
        }
        catch
        {
            return valorPorDefecto;
        }
    }

    private string LeerYDescifrarArchivoLocal()
    {
#if !UNITY_WEBGL
        try
        {
            if (File.Exists(rutaArchivoHistorial))
            {
                string contenidoCifrado = File.ReadAllText(rutaArchivoHistorial);
                if (!string.IsNullOrEmpty(contenidoCifrado))
                {
                    return DescifrarTexto(contenidoCifrado, "");
                }
            }
        }
        catch (Exception errorLectura)
        {
            Debug.LogWarning("No se pudo leer el archivo local (carpeta bloqueada o borrada): " + errorLectura.Message);
        }

        try
        {
            if (PlayerPrefs.HasKey("RespaldoHistorialCifrado"))
            {
                string respaldo = PlayerPrefs.GetString("RespaldoHistorialCifrado");
                if (!string.IsNullOrEmpty(respaldo))
                {
                    return DescifrarTexto(respaldo, "");
                }
            }
        }
        catch (Exception errorRespaldo)
        {
            Debug.LogWarning("No se pudo leer el respaldo en PlayerPrefs: " + errorRespaldo.Message);
        }
#endif
        return "";
    }

    public void BotonAbrirLoginSupervisor()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        inputClaveSupervisor.text = "";
        if (textoErrorClave != null) textoErrorClave.text = "";
        panelLoginSupervisor.SetActive(true);

        if (!string.IsNullOrEmpty(urlServidorNube) && Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(CorrutinaSincronizarClaveGlobal());
        }
    }

    public void BotonVerificarContraseña()
    {
        if (inputClaveSupervisor.text == claveSecreta)
        {
            if (scriptAudio != null) scriptAudio.ReproducirAcierto();

            inputClaveSupervisor.text = "";
            if (textoEstadoExportacion != null) textoEstadoExportacion.text = "";
            panelLoginSupervisor.SetActive(false);
            panelHistorialSupervisor.SetActive(true);

            bool hayInternet = (Application.internetReachability != NetworkReachability.NotReachable);

            if (!string.IsNullOrEmpty(urlServidorNube) && hayInternet)
            {
                StartCoroutine(CorrutinaDescargarHistorialNube());
            }
            else
            {
                ProcesarYMostrarDashboard(LeerYDescifrarArchivoLocal());
            }
        }
        else
        {
            if (scriptAudio != null) scriptAudio.ReproducirError();
            if (textoErrorClave != null)
            {
                textoErrorClave.text = "Acceso denegado: Contraseña de supervisor incorrecta.";
            }
        }
    }

    public void BotonAbrirConfirmarBorrado()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(true);
    }

    public void BotonCancelarBorrado()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);
    }

    public void BotonBorrarHistorial()
    {
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);

        bool huboBloqueoArchivo = false;

#if !UNITY_WEBGL
        try
        {
            if (File.Exists(rutaArchivoHistorial))
                File.Delete(rutaArchivoHistorial);
        }
        catch (Exception errorDat)
        {
            huboBloqueoArchivo = true;
            Debug.LogWarning("No se pudo borrar el archivo .dat: " + errorDat.Message);
        }

        try
        {
            if (File.Exists(rutaArchivoCSV))
                File.Delete(rutaArchivoCSV);
        }
        catch (Exception errorCsv)
        {
            huboBloqueoArchivo = true;
            Debug.LogWarning("No se pudo borrar el archivo .csv (puede estar abierto en Excel): " + errorCsv.Message);
        }
#endif

        PlayerPrefs.DeleteKey("RespaldoHistorialCifrado");
        PlayerPrefs.Save();

        if (!string.IsNullOrEmpty(urlServidorNube) && Application.internetReachability != NetworkReachability.NotReachable)
        {
            StartCoroutine(CorrutinaBorrarHistorialNube());
        }

        if (scriptAudio != null) scriptAudio.ReproducirClic();
        ProcesarYMostrarDashboard("");

        if (textoEstadoExportacion != null)
        {
            textoEstadoExportacion.text = huboBloqueoArchivo
                ? "Historial limpiado. Si tenías el Excel abierto, ciérralo para eliminar la copia local."
                : "Historial eliminado correctamente.";
        }
    }

    public void BotonCerrarPanelesSupervisor()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        inputClaveSupervisor.text = "";
        if (textoConfirmacionClave != null) textoConfirmacionClave.text = "";
        if (textoEstadoExportacion != null) textoEstadoExportacion.text = "";
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);
        panelLoginSupervisor.SetActive(false);
        panelHistorialSupervisor.SetActive(false);
    }

    public void BotonDescargarExcelCSV()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();

        bool sinInternet = (Application.internetReachability == NetworkReachability.NotReachable);

#if UNITY_WEBGL
        if (sinInternet)
        {
            if (textoEstadoExportacion != null)
                textoEstadoExportacion.text = "Sin conexión a internet. Conéctate para descargar el Excel desde la nube.";
            return;
        }

        if (!string.IsNullOrEmpty(urlDescargaExcelNube))
        {
            Application.OpenURL(urlDescargaExcelNube);
            if (textoEstadoExportacion != null)
                textoEstadoExportacion.text = "Descargando Excel (.xlsx) desde el navegador. Revisa tu carpeta de Descargas.";
        }
        else if (textoEstadoExportacion != null)
        {
            textoEstadoExportacion.text = "No hay enlace de descarga en la nube configurado.";
        }
#else
        try
        {
            string carpetaDestino = ObtenerCarpetaDescargas();
            string nombreArchivo = "Reporte_NexoBank_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".csv";
            string rutaDescargas = Path.Combine(carpetaDestino, nombreArchivo);

            if (File.Exists(rutaArchivoCSV))
            {
                File.Copy(rutaArchivoCSV, rutaDescargas, true);
                Application.OpenURL(rutaDescargas);

                if (textoEstadoExportacion != null)
                    textoEstadoExportacion.text = "Excel guardado en tu carpeta de Descargas como: " + nombreArchivo;
                return;
            }

            string datosParaExportar = LeerYDescifrarArchivoLocal();
            if (string.IsNullOrEmpty(datosParaExportar))
            {
                datosParaExportar = ultimoHistorialCargado;
            }

            if (!string.IsNullOrEmpty(datosParaExportar) && GenerarCSVDesdeHistorial(datosParaExportar, rutaDescargas))
            {
                Application.OpenURL(rutaDescargas);

                if (textoEstadoExportacion != null)
                    textoEstadoExportacion.text = "Excel recuperado y guardado en tu carpeta de Descargas como: " + nombreArchivo;
                return;
            }

            if (!string.IsNullOrEmpty(urlDescargaExcelNube))
            {
                if (sinInternet)
                {
                    if (textoEstadoExportacion != null)
                        textoEstadoExportacion.text = "Sin conexión a internet y sin turnos locales guardados para exportar.";
                }
                else
                {
                    Application.OpenURL(urlDescargaExcelNube);
                    if (textoEstadoExportacion != null)
                        textoEstadoExportacion.text = "Descargando Excel oficial desde la nube...";
                }
            }
            else if (textoEstadoExportacion != null)
            {
                textoEstadoExportacion.text = "Aún no hay turnos locales registrados para exportar.";
            }
        }
        catch (Exception errorExcel)
        {
            Debug.LogWarning("Error al exportar Excel local: " + errorExcel.Message);

            if (!string.IsNullOrEmpty(urlDescargaExcelNube) && !sinInternet)
            {
                Application.OpenURL(urlDescargaExcelNube);
                if (textoEstadoExportacion != null)
                    textoEstadoExportacion.text = "El PC restringió el guardado local. Se inició la descarga segura desde la nube.";
            }
            else if (textoEstadoExportacion != null)
            {
                textoEstadoExportacion.text = sinInternet
                    ? "Sin permisos locales y sin conexión a internet para descargar desde la nube."
                    : "Error de permisos: cierra Excel o verifica los permisos de escritura en este equipo.";
            }
        }
#endif
    }

    public void BotonExportarInformePDF()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();

#if !UNITY_WEBGL
        string contenidoHistorial = textoPantallaHistorial.text;
        if (string.IsNullOrEmpty(contenidoHistorial)) return;

        try
        {
            string resumenKpi = (textoKpiEvaluados != null ? textoKpiEvaluados.text : "") + " | " +
                                (textoKpiPromedio != null ? textoKpiPromedio.text : "") + " | " +
                                (textoKpiBrecha != null ? textoKpiBrecha.text : "");

            string carpetaDestino = ObtenerCarpetaDescargas();
            string nombreInforme = "Informe_Oficial_NexoBank_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".html";
            string rutaInformeHTML = Path.Combine(carpetaDestino, nombreInforme);

            string plantillaInforme =
                "<html><head><meta charset='UTF-8'><title>Informe Ejecutivo - NexoBank</title>" +
                "<style>body { font-family: Arial, sans-serif; background-color: #F4F9FD; color: #0A2540; padding: 40px; }" +
                ".contenedor { background: white; padding: 30px; border-radius: 10px; border-top: 8px solid #0096D6; }" +
                ".kpi { background: #0A2540; color: white; padding: 15px; border-radius: 6px; font-weight: bold; margin-bottom: 20px; }" +
                "pre { background: #F4F9FD; padding: 20px; border-left: 4px solid #0096D6; font-size: 13px; white-space: pre-wrap; }" +
                "button { background: #0096D6; color: white; border: none; padding: 12px 24px; font-size: 16px; border-radius: 5px; cursor: pointer; margin-bottom: 15px; }" +
                "@media print { button { display: none; } }</style></head><body><div class='contenedor'>" +
                "<button onclick='window.print()'>Descargar / Guardar como PDF</button>" +
                "<h1>NEXOBANK - INFORME EJECUTIVO DE CAPACITACIÓN</h1>" +
                "<p>Fecha de reporte: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "</p>" +
                "<div class='kpi'>" + resumenKpi + "</div>" +
                "<pre>" + contenidoHistorial + "</pre></div></body></html>";

            File.WriteAllText(rutaInformeHTML, plantillaInforme, new UTF8Encoding(true));
            Application.OpenURL(rutaInformeHTML);

            if (textoEstadoExportacion != null)
                textoEstadoExportacion.text = "Informe HTML/PDF guardado en tu carpeta de Descargas: " + nombreInforme;
        }
        catch (Exception errorPdf)
        {
            Debug.LogWarning("Error al exportar informe PDF/HTML: " + errorPdf.Message);
            if (textoEstadoExportacion != null)
                textoEstadoExportacion.text = "No se pudo guardar el informe en este equipo (verifica permisos de escritura).";
        }
#endif
    }

    private bool GenerarCSVDesdeHistorial(string textoHistorial, string rutaDestino)
    {
        UTF8Encoding utf8ConTildes = new UTF8Encoding(true);
        string contenidoCSV = "Fecha;Colaborador;Efectividad;Tiempo;Clics;Estado;Brechas\n";
        int filasValidas = 0;

        string[] lineas = textoHistorial.Split('\n');
        for (int i = 0; i < lineas.Length; i++)
        {
            string linea = lineas[i].Trim();
            if (string.IsNullOrEmpty(linea)) continue;

            string[] partes = linea.Split('|');
            if (partes.Length >= 7)
            {
                contenidoCSV += partes[0].Trim() + ";" + partes[1].Trim() + ";" + partes[2].Trim() + ";" +
                                partes[3].Trim() + ";" + partes[4].Trim() + ";" + partes[5].Trim() + ";" + partes[6].Trim() + "\n";
                filasValidas++;
            }
            else if (partes.Length >= 6)
            {
                contenidoCSV += partes[0].Trim() + ";" + partes[1].Trim() + ";" + partes[2].Trim() + ";" +
                                partes[3].Trim() + ";0 clics;" + partes[4].Trim() + ";" + partes[5].Trim() + "\n";
                filasValidas++;
            }
        }

        if (filasValidas == 0) return false;

        File.WriteAllText(rutaDestino, contenidoCSV, utf8ConTildes);
        return true;
    }

    private string ObtenerCarpetaDescargas()
    {
        string carpetaDescargas = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");

        if (Directory.Exists(carpetaDescargas))
        {
            return carpetaDescargas;
        }

        return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    }
}