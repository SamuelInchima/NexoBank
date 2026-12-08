using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[System.Serializable]
public class DatosCasoTurno
{
    public string tituloCaso;
    public string categoriaNorma;
    public GameObject tarjetaDocumento;
    public int pistasNecesarias = 2;
    public bool debeAprobar;
    public AudioClip audioOpcional;
    [TextArea] public string feedbackAcierto;
    [TextArea] public string feedbackError;
}

public class GestorTurnoEscritorio : MonoBehaviour
{
    [Header("Casos del Turno (6)")]
    public DatosCasoTurno[] casos;
    public bool mezclarCasosAlAzar = true;
    public RectTransform contenedorCasos;

    [Header("Barra estilo Duolingo, Guía y HUD")]
    public Slider barraProgreso;
    public TextMeshProUGUI textoPistas;
    public TextMeshProUGUI textoRacha;
    public TextMeshProUGUI textoAnalisisPista;
    public TextMeshProUGUI textoGuiaPaso;
    public GameObject[] vidasVisuales;
    public GameObject barraGuiaPaso;

    [Header("Botones de Decisión (Opcionales para brillo visual)")]
    public CanvasGroup grupoBotonAprobar;
    public CanvasGroup grupoBotonReportar;
    [Range(0.1f, 1f)] public float opacidadSinPistas = 0.75f;

    [Header("Cronómetro del Turno")]
    public float tiempoTotalTurno = 180f;
    public TextMeshProUGUI textoReloj;
    public Color colorRelojNormal = Color.white;
    public Color colorRelojAlerta = new Color(0.93f, 0.26f, 0.26f);
    public AudioClip sonidoTicTacAlerta;

    [Header("Sellos y Manual")]
    public GameObject selloAprobadoVisual;
    public GameObject selloReportadoVisual;
    public GameObject panelManual;

    [Header("Franja de Feedback")]
    public GameObject franjaFeedback;
    public Image fondoFranjaFeedback;
    public TextMeshProUGUI textoFeedback;
    public Color colorAcierto = new Color(0.06f, 0.72f, 0.50f);
    public Color colorError = new Color(0.93f, 0.26f, 0.26f);

    [Header("Pantalla Final y Medallas (Opcionales)")]
    public GameObject panelResumenFinal;
    public TextMeshProUGUI textoResumenFinal;
    public GameObject medallaCeroFraude;
    public GameObject medallaGuardianNormas;
    public GameObject medallaVelocidad;

    [Header("Audio")]
    public GestorAudio scriptAudio;
    public AudioSource reproductorVoz;

    [Header("Conexión con Menú y Supervisor")]
    public GestorMenuPrincipal scriptMenu;
    public GestorSupervisor scriptSupervisor;

    private int indiceActual = 0;
    private int pistasEncontradas = 0;
    private int aciertos = 0;
    private int racha = 0;
    private int vidas = 3;
    private bool bloqueado = false;
    private bool temblando = false;
    private float tiempoRestante;
    private int ultimoSegundoAlerta = -1;
    private float tiempoSinPista = 0f;
    private bool avisoInactividadMostrado = false;
    private bool relojActivo = false;
    private bool terminoPorTiempo = false;
    private string normasFalladas = "";
    private bool falloDigital = false;
    private bool falloNormativo = false;

    void Update()
    {
        if (!relojActivo) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            relojActivo = false;
            bloqueado = true;
            terminoPorTiempo = true;
            ActualizarTextoReloj();
            MostrarResumenFinal();
            return;
        }

        ActualizarTextoReloj();

        if (!bloqueado && !avisoInactividadMostrado && pistasEncontradas == 0)
        {
            tiempoSinPista += Time.deltaTime;
            if (tiempoSinPista >= 15f)
            {
                avisoInactividadMostrado = true;
                ActualizarGuia("Tip: haz clic directamente sobre remitentes, montos, firmas o enlaces dentro del caso.");
            }
        }
    }

    public void IniciarTurno()
    {
        if (casos == null || casos.Length == 0) return;

        StopAllCoroutines();

        if (mezclarCasosAlAzar)
            MezclarCasos();

        indiceActual = 0;
        aciertos = 0;
        racha = 0;
        vidas = vidasVisuales.Length;
        temblando = false;
        terminoPorTiempo = false;
        normasFalladas = "";
        falloDigital = false;
        falloNormativo = false;
        tiempoRestante = tiempoTotalTurno;

        if (scriptAudio != null)
            scriptAudio.CambiarMusica(scriptAudio.musicaTurno);

        for (int i = 0; i < vidasVisuales.Length; i++)
            vidasVisuales[i].SetActive(true);

        if (panelManual != null) panelManual.SetActive(false);
        if (barraGuiaPaso != null) barraGuiaPaso.SetActive(false);
        if (panelResumenFinal != null) panelResumenFinal.SetActive(false);

        barraProgreso.maxValue = casos.Length;
        barraProgreso.value = 0;
        ActualizarTextoRacha();
        ActualizarTextoReloj();
        CargarCasoActual();
    }

    void MezclarCasos()
    {
        for (int i = casos.Length - 1; i > 0; i--)
        {
            int indiceAzar = Random.Range(0, i + 1);
            DatosCasoTurno temporal = casos[i];
            casos[i] = casos[indiceAzar];
            casos[indiceAzar] = temporal;
        }
    }

    void CargarCasoActual()
    {
        ultimoSegundoAlerta = -1;
        bloqueado = false;
        pistasEncontradas = 0;
        tiempoSinPista = 0f;
        avisoInactividadMostrado = false;

        selloAprobadoVisual.SetActive(false);
        selloReportadoVisual.SetActive(false);
        franjaFeedback.SetActive(false);
        if (barraGuiaPaso != null) barraGuiaPaso.SetActive(false);
        ActualizarEstadoBotonesDecision(false);

        if (contenedorCasos != null)
        {
            contenedorCasos.anchoredPosition = Vector2.zero;
            contenedorCasos.localScale = Vector3.one;
        }

        for (int i = 0; i < casos.Length; i++)
            casos[i].tarjetaDocumento.SetActive(false);

        DatosCasoTurno actual = casos[indiceActual];
        actual.tarjetaDocumento.SetActive(true);

        RectTransform rect = actual.tarjetaDocumento.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            StartCoroutine(AnimarEscala(rect, 0.85f, 1f, 0.18f));
        }

        PistaClicable[] pistas = actual.tarjetaDocumento.GetComponentsInChildren<PistaClicable>(true);
        foreach (PistaClicable p in pistas)
            p.ReiniciarPista();

        textoPistas.text = "Pistas revisadas: 0 / " + actual.pistasNecesarias;
        if (textoAnalisisPista != null)
            textoAnalisisPista.text = "Inspecciona el caso y haz clic en las " + actual.pistasNecesarias + " pistas clave.";

        if (actual.tarjetaDocumento.GetComponent<ImpresoraCasoUI>() != null)
            ActualizarGuia("Paso 1: Haz clic en 2 pistas clave (remitentes, montos, firmas o enlaces) dentro del caso (0 / " + actual.pistasNecesarias + ").");
        else if (actual.tarjetaDocumento.GetComponent<LlamadaVishingUI>() != null)
            ActualizarGuia("Paso 1: Pulsa 'Contestar Llamada' para escuchar al contacto.");
        else
            ActualizarGuia("Paso 1: Haz clic en " + actual.pistasNecesarias + " detalles clave dentro del documento (0 / " + actual.pistasNecesarias + ").");

        if (reproductorVoz != null && actual.tarjetaDocumento.GetComponent<LlamadaVishingUI>() == null)
        {
            reproductorVoz.Stop();
            if (actual.audioOpcional != null)
            {
                reproductorVoz.clip = actual.audioOpcional;
                reproductorVoz.Play();
            }
        }

        relojActivo = true;
    }

    public void ActualizarGuia(string mensaje)
    {
        if (textoGuiaPaso != null)
            textoGuiaPaso.text = mensaje;
    }

    public void RegistrarPistaEncontrada(string analisis = "")
    {
        pistasEncontradas++;
        tiempoSinPista = 0f;
        DatosCasoTurno actual = casos[indiceActual];
        textoPistas.text = "Pistas revisadas: " + pistasEncontradas + " / " + actual.pistasNecesarias;

        if (textoAnalisisPista != null && !string.IsNullOrEmpty(analisis))
            textoAnalisisPista.text = "Hallazgo: " + analisis;

        if (pistasEncontradas >= actual.pistasNecesarias)
        {
            ActualizarEstadoBotonesDecision(true);
            ActualizarGuia("Paso 2: Consulta el Manual si tienes dudas y decide: APROBAR o REPORTAR.");
        }
        else
        {
            int faltan = actual.pistasNecesarias - pistasEncontradas;
            ActualizarGuia("¡Bien! Encuentra " + faltan + " pista más dentro del documento (" + pistasEncontradas + " / " + actual.pistasNecesarias + ").");
        }

        if (scriptAudio != null)
            scriptAudio.ReproducirPista();
    }

    void ActualizarEstadoBotonesDecision(bool listos)
    {
        float alpha = listos ? 1f : opacidadSinPistas;
        if (grupoBotonAprobar != null)
        {
            grupoBotonAprobar.alpha = alpha;
            if (listos) StartCoroutine(AnimarEscala(grupoBotonAprobar.GetComponent<RectTransform>(), 1.12f, 1f, 0.18f));
        }
        if (grupoBotonReportar != null)
        {
            grupoBotonReportar.alpha = alpha;
            if (listos) StartCoroutine(AnimarEscala(grupoBotonReportar.GetComponent<RectTransform>(), 1.12f, 1f, 0.18f));
        }
    }

    public void BotonSelloAprobar()
    {
        IntentarSellar(true);
    }

    public void BotonSelloReportar()
    {
        IntentarSellar(false);
    }

    void IntentarSellar(bool eligioAprobar)
    {
        if (bloqueado) return;

        DatosCasoTurno actual = casos[indiceActual];
        if (pistasEncontradas < actual.pistasNecesarias)
        {
            textoPistas.text = "Revisa las " + actual.pistasNecesarias + " pistas antes de decidir.";
            ActualizarGuia("Primero haz clic en las " + actual.pistasNecesarias + " pistas dentro del documento para habilitar tu decisión.");
            StartCoroutine(AnimarTemblor(actual.tarjetaDocumento.GetComponent<RectTransform>()));
            return;
        }

        bloqueado = true;
        relojActivo = false;
        if (reproductorVoz != null) reproductorVoz.Stop();

        selloAprobadoVisual.SetActive(eligioAprobar);
        selloReportadoVisual.SetActive(!eligioAprobar);

        GameObject selloActivo = eligioAprobar ? selloAprobadoVisual : selloReportadoVisual;
        StartCoroutine(AnimarEscala(selloActivo.GetComponent<RectTransform>(), 2.2f, 1f, 0.16f));

        if (scriptAudio != null)
            scriptAudio.ReproducirSello();

        StartCoroutine(MostrarResultadoTrasSello(eligioAprobar));
    }

    IEnumerator MostrarResultadoTrasSello(bool eligioAprobar)
    {
        yield return new WaitForSeconds(0.55f);

        DatosCasoTurno actual = casos[indiceActual];
        bool acerto = (eligioAprobar == actual.debeAprobar);

        franjaFeedback.SetActive(true);
        ActualizarGuia("Paso 3: Lee la norma aplicada abajo y pulsa 'Siguiente' para continuar.");

        if (acerto)
        {
            aciertos++;
            racha++;
            fondoFranjaFeedback.color = colorAcierto;
            textoFeedback.text = actual.feedbackAcierto;
            if (scriptAudio != null) scriptAudio.ReproducirAcierto();
        }
        else
        {
            racha = 0;
            vidas--;
            if (vidas >= 0 && vidas < vidasVisuales.Length)
                vidasVisuales[vidas].SetActive(false);

            if (!string.IsNullOrEmpty(actual.categoriaNorma))
            {
                if (!normasFalladas.Contains(actual.categoriaNorma))
                    normasFalladas += (normasFalladas == "" ? "" : ", ") + actual.categoriaNorma;

                if (actual.categoriaNorma.Contains("Digital")) falloDigital = true;
                else falloNormativo = true;
            }

            fondoFranjaFeedback.color = colorError;
            textoFeedback.text = actual.feedbackError;
            StartCoroutine(AnimarTemblor(actual.tarjetaDocumento.GetComponent<RectTransform>()));
            if (scriptAudio != null) scriptAudio.ReproducirError();
        }

        StartCoroutine(AnimarBarraProgreso(indiceActual + 1));
        ActualizarTextoRacha();
        if (acerto && racha >= 2 && textoRacha != null)
            StartCoroutine(AnimarEscala(textoRacha.rectTransform, 1.35f, 1f, 0.22f));
    }

    public void BotonSiguienteCaso()
    {
        if (vidas <= 0 || indiceActual + 1 >= casos.Length)
        {
            MostrarResumenFinal();
        }
        else
        {
            indiceActual++;
            CargarCasoActual();
        }
    }

    void MostrarResumenFinal()
    {
        relojActivo = false;
        if (reproductorVoz != null) reproductorVoz.Stop();
        franjaFeedback.SetActive(false);
        if (barraGuiaPaso != null) barraGuiaPaso.SetActive(false);
        panelResumenFinal.SetActive(true);

        int porcentaje = (aciertos * 100) / casos.Length;
        int segundosUsados = Mathf.RoundToInt(tiempoTotalTurno - tiempoRestante);

        string tituloFinal;
        string estadoCorto;
        string estadoLargo;

        if (terminoPorTiempo)
        {
            tituloFinal = "¡TIEMPO AGOTADO!";
            estadoCorto = "Tiempo agotado";
            estadoLargo = "SE AGOTÓ EL TIEMPO — Repasa el Manual NexoBank para agilizar tus decisiones";
            if (scriptAudio != null) scriptAudio.ReproducirDerrotaTiempo();
        }
        else if (vidas <= 0 || porcentaje < 60)
        {
            tituloFinal = "TURNO DETENIDO — A REPASAR";
            estadoCorto = "Entrenamiento";
            estadoLargo = "ENTRENAMIENTO EN CURSO — Consulta el Manual NexoBank e inténtalo de nuevo";
            if (scriptAudio != null) scriptAudio.ReproducirDerrotaFallos();
        }
        else if (porcentaje >= 80)
        {
            tituloFinal = "¡TURNO COMPLETADO!";
            estadoCorto = "Completado";
            estadoLargo = "COMPLETADO — Dominio sólido de normas NexoBank";
            if (scriptAudio != null) scriptAudio.ReproducirVictoria();
        }
        else
        {
            tituloFinal = "¡TURNO COMPLETADO!";
            estadoCorto = "En progreso";
            estadoLargo = "EN PROGRESO — Buen avance, repasa el manual en los casos fallados";
            if (scriptAudio != null) scriptAudio.ReproducirVictoria();
        }

        string nombreColaborador = "Colaborador NexoBank";
        if (scriptSupervisor != null && scriptSupervisor.inputNombreJugador != null && !string.IsNullOrWhiteSpace(scriptSupervisor.inputNombreJugador.text))
        {
            nombreColaborador = scriptSupervisor.inputNombreJugador.text.Trim();
        }

        ConfigurarMedalla(medallaCeroFraude, !terminoPorTiempo && !falloDigital && aciertos >= 4);
        ConfigurarMedalla(medallaGuardianNormas, !terminoPorTiempo && !falloNormativo && aciertos >= 4);
        ConfigurarMedalla(medallaVelocidad, !terminoPorTiempo && tiempoRestante >= 60f && porcentaje >= 80);

        textoResumenFinal.text = "<b>" + tituloFinal + "</b>\n" +
                                 "Otorgado a: <b>" + nombreColaborador + "</b>\n\n" +
                                 "Efectividad: <b>" + porcentaje + "%</b> (" + aciertos + " / " + casos.Length + " casos)  |  Tiempo: " + segundosUsados + "s\n\n" +
                                 estadoLargo;

        if (scriptSupervisor != null)
        {
            scriptSupervisor.GuardarEvaluacionJugador("TURNO NEXOBANK", porcentaje, segundosUsados, estadoCorto, estadoLargo, normasFalladas);
        }
    }

    public void BotonAlternarManual()
    {
        panelManual.SetActive(!panelManual.activeSelf);
    }

    public void BotonAlternarGuia()
    {
        if (barraGuiaPaso == null) return;

        bool mostrar = !barraGuiaPaso.activeSelf;
        barraGuiaPaso.SetActive(mostrar);

        if (scriptAudio != null)
            scriptAudio.ReproducirClic();

        if (mostrar)
            StartCoroutine(AnimarEscala(barraGuiaPaso.GetComponent<RectTransform>(), 0.9f, 1f, 0.15f));
    }

    public void BotonReintentarTurno()
    {
        IniciarTurno();
    }

    public void BotonSalirAlMenu()
    {
        relojActivo = false;
        if (reproductorVoz != null) reproductorVoz.Stop();
        if (scriptMenu != null) scriptMenu.BotonVolverMenu();
    }

    void ActualizarTextoRacha()
    {
        if (textoRacha != null)
            textoRacha.text = (racha >= 2) ? "Racha x" + racha : "";
    }

    void ActualizarTextoReloj()
    {
        if (textoReloj == null) return;

        int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60f);
        textoReloj.text = minutos.ToString("00") + ":" + segundos.ToString("00");
        textoReloj.color = (tiempoRestante <= 15f) ? colorRelojAlerta : colorRelojNormal;

        if (tiempoRestante <= 15f && tiempoRestante > 0f)
        {
            int segundoActual = Mathf.CeilToInt(tiempoRestante);
            if (segundoActual != ultimoSegundoAlerta)
            {
                ultimoSegundoAlerta = segundoActual;
                StartCoroutine(AnimarEscala(textoReloj.rectTransform, 1.22f, 1f, 0.22f));

                if (scriptAudio != null && scriptAudio.reproductorEfectos != null && sonidoTicTacAlerta != null)
                    scriptAudio.reproductorEfectos.PlayOneShot(sonidoTicTacAlerta);
            }
        }
    }

    IEnumerator AnimarEscala(RectTransform objetivo, float inicio, float fin, float duracion)
    {
        if (objetivo == null) yield break;

        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float escala = Mathf.Lerp(inicio, fin, t / duracion);
            objetivo.localScale = new Vector3(escala, escala, 1f);
            yield return null;
        }
        objetivo.localScale = new Vector3(fin, fin, 1f);
    }

    IEnumerator AnimarTemblor(RectTransform objetivo)
    {
        if (objetivo == null || temblando) yield break;

        temblando = true;
        Vector2 posOriginal = objetivo.anchoredPosition;
        float t = 0f;
        while (t < 0.26f)
        {
            t += Time.deltaTime;
            float desplazamientoX = Mathf.Sin(t * 55f) * 14f;
            objetivo.anchoredPosition = new Vector2(posOriginal.x + desplazamientoX, posOriginal.y);
            yield return null;
        }
        objetivo.anchoredPosition = posOriginal;
        temblando = false;
    }

    IEnumerator AnimarBarraProgreso(float valorObjetivo)
    {
        float inicio = barraProgreso.value;
        float t = 0f;
        while (t < 0.35f)
        {
            t += Time.deltaTime;
            barraProgreso.value = Mathf.Lerp(inicio, valorObjetivo, t / 0.35f);
            yield return null;
        }
        barraProgreso.value = valorObjetivo;
    }
    void ConfigurarMedalla(GameObject medalla, bool desbloqueada)
    {
        if (medalla == null) return;

        medalla.SetActive(true);
        CanvasGroup grupo = medalla.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = medalla.AddComponent<CanvasGroup>();

        grupo.alpha = desbloqueada ? 1f : 0.25f;

        if (desbloqueada)
            StartCoroutine(AnimarEscala(medalla.GetComponent<RectTransform>(), 0.55f, 1f, 0.28f));
    }
}