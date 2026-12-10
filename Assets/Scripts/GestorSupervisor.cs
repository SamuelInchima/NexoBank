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
    public GestorPadronColaboradores scriptPadron;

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

    [Header("Confirmación de Borrado")]
    public GameObject panelConfirmarBorrado;

    [Header("Servidor en la Nube y Excel")]
    public bool habilitarSincronizacionNube = false;
    public string urlServidorNube = "";
    public string urlDescargaExcelNube = "";
    public string carpetaRedCompartidaOpcional = "";

    [Header("Conexión con Sonidos")]
    public GestorAudio scriptAudio;

    private string rutaArchivoHistorial;
    private string rutaArchivoCSV;
    private readonly string llaveSeguridadInterna = "ClaveCifrado_NexoBank_SENA_2026";

    [Header("Botones con compatibilidad WebGL")]
    public GameObject botonExportarResultados;

    void Start()
    {
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);
#if UNITY_WEBGL
    if (botonExportarResultados != null)
    {
        botonExportarResultados.SetActive(false);
    }
#endif

#if !UNITY_WEBGL
        if (!string.IsNullOrEmpty(carpetaRedCompartidaOpcional) && Directory.Exists(carpetaRedCompartidaOpcional))
        {
            rutaArchivoHistorial = Path.Combine(carpetaRedCompartidaOpcional, "Historial_Protegido_NexoBank.dat");
            rutaArchivoCSV = Path.Combine(carpetaRedCompartidaOpcional, "Resultados_NexoBank.csv");
        }
        else
        {
            rutaArchivoHistorial = Application.persistentDataPath + "/Historial_Protegido_NexoBank.dat";
            rutaArchivoCSV = Application.persistentDataPath + "/Resultados_NexoBank.csv";
        }
#endif

        if (panelLoginSupervisor != null) panelLoginSupervisor.SetActive(false);
        if (panelHistorialSupervisor != null) panelHistorialSupervisor.SetActive(false);
        if (textoErrorClave != null) textoErrorClave.text = "";
        if (textoConfirmacionClave != null) textoConfirmacionClave.text = "";

        if (PlayerPrefs.HasKey("ClaveSupervisorCifrada"))
        {
            claveSecreta = DescifrarTexto(PlayerPrefs.GetString("ClaveSupervisorCifrada"), claveSecreta);
        }

        if (UsarNubeActiva())
        {
            StartCoroutine(CorrutinaSincronizarClaveGlobal());
        }
    }

    private bool UsarNubeActiva()
    {
        return habilitarSincronizacionNube && !string.IsNullOrEmpty(urlServidorNube);
    }

    private bool EsRespuestaNubeInvalida(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return true;
        string lower = texto.ToLowerInvariant();
        return lower.Contains("<html") || lower.Contains("<!doctype") || lower.Contains("<head") || lower.Contains("<body") || lower.Contains("<script");
    }

    private bool TieneRegistrosEjecutivosValidos(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return false;
        string[] lineas = texto.Split('\n');
        for (int i = 0; i < lineas.Length; i++)
        {
            string l = lineas[i].Trim();
            if (string.IsNullOrEmpty(l)) continue;
            if (l.Split('|').Length >= 6) return true;
        }
        return false;
    }

    private void AbrirRutaLocal(string ruta)
    {
#if !UNITY_WEBGL
        if (string.IsNullOrEmpty(ruta)) return;
        string uri = new Uri(Path.GetFullPath(ruta)).AbsoluteUri;
        Application.OpenURL(uri);
#endif
    }

    private IEnumerator CorrutinaSincronizarClaveGlobal()
    {
        using (UnityWebRequest peticion = UnityWebRequest.Get(urlServidorNube + "?accion=obtenerClave"))
        {
            yield return peticion.SendWebRequest();

            if (peticion.result == UnityWebRequest.Result.Success && peticion.downloadHandler != null)
            {
                string claveDescargada = peticion.downloadHandler.text != null ? peticion.downloadHandler.text.Trim() : "";
                if (!EsRespuestaNubeInvalida(claveDescargada)
                    && !claveDescargada.Contains("\n")
                    && !claveDescargada.Contains("<")
                    && claveDescargada.Length >= 4
                    && claveDescargada.Length <= 64)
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
        if (inputNuevaClaveGlobal == null || string.IsNullOrEmpty(inputNuevaClaveGlobal.text))
        {
            if (textoConfirmacionClave != null)
                textoConfirmacionClave.text = "Escribe una contraseña válida.";
            return;
        }

        claveSecreta = inputNuevaClaveGlobal.text.Trim();
        PlayerPrefs.SetString("ClaveSupervisorCifrada", CifrarTexto(claveSecreta));
        PlayerPrefs.Save();

        if (UsarNubeActiva())
        {
            StartCoroutine(CorrutinaSubirNuevaClaveGlobal(claveSecreta));
        }
        else if (textoConfirmacionClave != null)
        {
            textoConfirmacionClave.text = "¡Contraseña actualizada localmente!";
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
                if (textoConfirmacionClave != null)
                    textoConfirmacionClave.text = "¡Contraseña global actualizada!";
            }
            else if (textoConfirmacionClave != null)
            {
                textoConfirmacionClave.text = "Actualizada en este equipo (sin conexión).";
            }
        }
    }

    public void GuardarEvaluacionJugador(string nombreModulo, int promedio, int segundosUsados, string estadoCorto, string diagnosticoLargo, string normasFalladas, int falsosNegativosCriticos = 0, int falsosPositivosOperativos = 0)
    {
        string codigoEmpleado = "COLAB-ANON";
        if (scriptPadron != null && scriptPadron.TieneSesionActiva && !string.IsNullOrEmpty(scriptPadron.EtiquetaReporte))
        {
            codigoEmpleado = scriptPadron.EtiquetaReporte.Trim().Replace("|", "-").Replace(";", ",");
        }
        else if (inputNombreJugador != null && !string.IsNullOrEmpty(inputNombreJugador.text))
        {
            codigoEmpleado = inputNombreJugador.text.Trim().Replace("|", "-").Replace(";", ",");
        }

        string fechaActual = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string brechasLimpias = string.IsNullOrEmpty(normasFalladas) ? "Ninguna" : normasFalladas.Replace("|", "-").Replace(";", ",");

        string lineaCompacta = fechaActual + " | " + codigoEmpleado + " | " + promedio + "% | " + segundosUsados + "s | " + estadoCorto + " | " + brechasLimpias + " | BrechasCriticas: " + falsosNegativosCriticos + " (FP: " + falsosPositivosOperativos + ")";

#if !UNITY_WEBGL
        string historialAnterior = LeerYDescifrarArchivoLocal();
        string historialActualizado = historialAnterior + lineaCompacta + "\n";
        File.WriteAllText(rutaArchivoHistorial, CifrarTexto(historialActualizado));

        UTF8Encoding utf8ConTildes = new UTF8Encoding(true);
        if (!File.Exists(rutaArchivoCSV))
        {
            File.WriteAllText(rutaArchivoCSV, "Fecha;Colaborador;Evaluacion;Efectividad;TiempoSeg;Estado;Brechas;BrechasCriticas;FalsosPositivos\n", utf8ConTildes);
        }

        string filaExcel = fechaActual + ";" + codigoEmpleado + ";" + nombreModulo + ";" + promedio + "%;" + segundosUsados + ";" + estadoCorto + ";" + brechasLimpias + ";" + falsosNegativosCriticos + ";" + falsosPositivosOperativos + "\n";
        File.AppendAllText(rutaArchivoCSV, filaExcel, utf8ConTildes);
#endif

        if (UsarNubeActiva())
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
        if (textoPantallaHistorial != null)
            textoPantallaHistorial.text = "Conectando con el servidor de NexoBank...\nCalculando indicadores del equipo...";

        using (UnityWebRequest peticionWeb = UnityWebRequest.Get(urlServidorNube + "?accion=historial"))
        {
            yield return peticionWeb.SendWebRequest();

            string respuesta = (peticionWeb.downloadHandler != null) ? peticionWeb.downloadHandler.text : "";
            if (peticionWeb.result == UnityWebRequest.Result.Success
                && !EsRespuestaNubeInvalida(respuesta)
                && TieneRegistrosEjecutivosValidos(respuesta))
            {
                ProcesarYMostrarDashboard(respuesta);
            }
            else
            {
                ProcesarYMostrarDashboard(LeerYDescifrarArchivoLocal());
            }
        }
    }

    private void ProcesarYMostrarDashboard(string textoCrudo)
    {
        if (string.IsNullOrEmpty(textoCrudo))
        {
            if (textoKpiEvaluados != null) textoKpiEvaluados.text = "Evaluados: 0\nHab: 0 | Cond: 0 | No: 0";
            if (textoKpiPromedio != null) textoKpiPromedio.text = "Promedio: 0%";
            if (textoKpiBrecha != null) textoKpiBrecha.text = "Mayor brecha: Ninguna";
            textoPantallaHistorial.text = "Aún no hay turnos registrados en NexoBank.";
            return;
        }

        string[] lineas = textoCrudo.Split('\n');
        int totalEvaluados = 0;
        int totalHabilitados = 0;
        int totalCondicionados = 0;
        int totalNoHabilitados = 0;
        int sumaPuntajes = 0;

        int fallosHabeas = 0;
        int fallosSarlaft = 0;
        int fallosToken = 0;
        int fallosDigital = 0;

        string tablaLimpia = "FECHA | COLABORADOR | EFECTIVIDAD | TIEMPO | ESTADO | BRECHAS | RIESGO\n";
        tablaLimpia += " ----------------------------------------------------------------------\n";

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

                string estadoFila = partes[4].Trim().ToLowerInvariant();
                if (estadoFila.Contains("condicionado"))
                {
                    totalCondicionados++;
                }
                else if (estadoFila == "habilitado" || estadoFila == "completado")
                {
                    totalHabilitados++;
                }
                else
                {
                    totalNoHabilitados++;
                }

                string brechas = partes[5];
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

        if (textoKpiEvaluados != null)
            textoKpiEvaluados.text = "Evaluados: " + totalEvaluados + "\nHab: " + totalHabilitados + " | Cond: " + totalCondicionados + " | No: " + totalNoHabilitados;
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
        if (!File.Exists(rutaArchivoHistorial)) return "";
        return DescifrarTexto(File.ReadAllText(rutaArchivoHistorial), "");
#else
        return "";
#endif
    }

    public void BotonAbrirLoginSupervisor()
    {
        if (inputClaveSupervisor != null) inputClaveSupervisor.text = "";
        if (textoErrorClave != null) textoErrorClave.text = "";
        if (panelLoginSupervisor != null) panelLoginSupervisor.SetActive(true);

        if (UsarNubeActiva())
        {
            StartCoroutine(CorrutinaSincronizarClaveGlobal());
        }
    }

    public void BotonVerificarContraseña()
    {
        if (inputClaveSupervisor == null) return;

        if (inputClaveSupervisor.text == claveSecreta)
        {
            if (scriptAudio != null) scriptAudio.ReproducirAcierto();

            inputClaveSupervisor.text = "";
            if (panelLoginSupervisor != null) panelLoginSupervisor.SetActive(false);
            if (panelHistorialSupervisor != null) panelHistorialSupervisor.SetActive(true);

            if (UsarNubeActiva())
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

#if !UNITY_WEBGL
        if (File.Exists(rutaArchivoHistorial)) File.Delete(rutaArchivoHistorial);
        if (File.Exists(rutaArchivoCSV)) File.Delete(rutaArchivoCSV);
#endif

        if (UsarNubeActiva())
        {
            StartCoroutine(CorrutinaBorrarHistorialNube());
        }

        if (scriptAudio != null) scriptAudio.ReproducirClic();
        ProcesarYMostrarDashboard("");
    }

    public void BotonCerrarPanelesSupervisor()
    {
        if (panelConfirmarBorrado != null) panelConfirmarBorrado.SetActive(false);
        if (inputClaveSupervisor != null) inputClaveSupervisor.text = "";
        if (panelLoginSupervisor != null) panelLoginSupervisor.SetActive(false);
        if (panelHistorialSupervisor != null) panelHistorialSupervisor.SetActive(false);
    }

    public void BotonDescargarExcelCSV()
    {
#if UNITY_WEBGL
        if (!string.IsNullOrEmpty(urlDescargaExcelNube))
        {
            Application.OpenURL(urlDescargaExcelNube);
        }
#else
        if (File.Exists(rutaArchivoCSV))
        {
            AbrirRutaLocal(rutaArchivoCSV);
        }
        else if (!string.IsNullOrEmpty(urlDescargaExcelNube))
        {
            Application.OpenURL(urlDescargaExcelNube);
        }
#endif
    }

    public void BotonExportarInformePDF()
    {
#if !UNITY_WEBGL
        if (textoPantallaHistorial == null) return;
        string contenidoHistorial = textoPantallaHistorial.text;
        if (string.IsNullOrEmpty(contenidoHistorial)) return;

        string resumenKpi = (textoKpiEvaluados != null ? textoKpiEvaluados.text : "") + " | " +
                            (textoKpiPromedio != null ? textoKpiPromedio.text : "") + " | " +
                            (textoKpiBrecha != null ? textoKpiBrecha.text : "");

        string rutaInformeHTML = Application.persistentDataPath + "/Informe_Oficial_NexoBank.html";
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

        File.WriteAllText(rutaInformeHTML, plantillaInforme);
        AbrirRutaLocal(rutaInformeHTML);
#endif
    }
}