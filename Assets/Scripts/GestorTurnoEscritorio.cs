using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class DatosCasoTurno
{
    public string tituloCaso;
    public string categoriaNorma;
    [Range(1, 3)] public int nivelDificultad = 1;
    public GameObject tarjetaDocumento;
    public int pistasNecesarias = 2;
    public int maxFallosInspeccion = 0;
    public bool debeAprobar;
    public AudioClip audioOpcional;
    [Header("Impaciencia Cliente (Opcional)")]
    public Image imagenClienteOpcional;
    public Sprite spriteClienteNormal;
    public Sprite spriteClienteImpaciente;
    public float umbralImpacienciaSegundos = 22f;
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
    public Color colorExplosionEstrella = new Color(0.96f, 0.62f, 0.04f);
    public GameObject barraGuiaPaso;

    [Header("Intentos de Inspección y Estrellas")]
    public int maxFallosInspeccionPorDefecto = 3;
    public bool penalizarEstrellaAlAgotarIntentos = true;
    public bool permitirDerrotaPorInspeccion = false;
    public TextMeshProUGUI textoIntentosInspeccionOpcional;
    [Range(0.1f, 0.6f)] public float alphaEstrellaApagada = 0.24f;
    public Color colorEstrellaApagada = new Color(0.55f, 0.65f, 0.75f, 0.24f);

    [Header("Botones de Decisión (Opcionales para brillo visual)")]
    public CanvasGroup grupoBotonAprobar;
    public CanvasGroup grupoBotonReportar;
    [Range(0.1f, 1f)] public float opacidadSinPistas = 0.75f;

    [Header("Cronómetro del Turno")]
    public float tiempoTotalTurno = 210f;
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
    public GestorPadronColaboradores scriptPadron;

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
    private int falsosNegativosCriticos = 0;
    private int falsosPositivosOperativos = 0;
    private float tiempoEnCasoActual = 0f;
    private bool impacienciaActivada = false;
    private int fallosInspeccionCaso = 0;
    private int totalFallosInspeccionTurno = 0;
    private bool penalizacionInspeccionAplicada = false;
    private Color[] coloresOriginalesEstrellas;
    private readonly Dictionary<string, int> casosPorNorma = new Dictionary<string, int>();
    private readonly Dictionary<string, int> aciertosPorNorma = new Dictionary<string, int>();
    private readonly List<GameObject> fragmentosExplosionActivos = new List<GameObject>();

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

        if (!bloqueado)
        {
            tiempoEnCasoActual += Time.deltaTime;
            if (!impacienciaActivada && casos != null && indiceActual >= 0 && indiceActual < casos.Length)
            {
                DatosCasoTurno actual = casos[indiceActual];
                if (actual != null && actual.imagenClienteOpcional != null && actual.spriteClienteImpaciente != null
                    && actual.umbralImpacienciaSegundos > 0f && tiempoEnCasoActual >= actual.umbralImpacienciaSegundos)
                {
                    impacienciaActivada = true;
                    actual.imagenClienteOpcional.sprite = actual.spriteClienteImpaciente;
                }
            }
        }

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

    public int ObtenerPistasNecesariasCasoActual()
    {
        if (casos == null || indiceActual < 0 || indiceActual >= casos.Length || casos[indiceActual] == null)
            return 2;
        return Mathf.Max(1, casos[indiceActual].pistasNecesarias);
    }

    public int ObtenerMaxFallosInspeccionCasoActual()
    {
        if (casos != null && indiceActual >= 0 && indiceActual < casos.Length && casos[indiceActual] != null
            && casos[indiceActual].maxFallosInspeccion > 0)
        {
            return casos[indiceActual].maxFallosInspeccion;
        }
        return Mathf.Max(1, maxFallosInspeccionPorDefecto);
    }

    public int ObtenerIntentosRestantesCasoActual()
    {
        return Mathf.Max(0, ObtenerMaxFallosInspeccionCasoActual() - fallosInspeccionCaso);
    }

    public int ObtenerFallosInspeccionCasoActual() => fallosInspeccionCaso;
    public int ObtenerVidasActuales() => vidas;
    public int ObtenerPistasEncontradasCasoActual() => pistasEncontradas;

    public bool CasoActualListoParaInspeccion()
    {
        if (bloqueado || !relojActivo) return false;
        if (casos == null || indiceActual < 0 || indiceActual >= casos.Length) return false;

        DatosCasoTurno actual = casos[indiceActual];
        if (actual == null || actual.tarjetaDocumento == null || !actual.tarjetaDocumento.activeInHierarchy)
            return false;

        ImpresoraCasoUI imp = actual.tarjetaDocumento.GetComponent<ImpresoraCasoUI>();
        if (imp != null && !imp.EstaListaParaInspeccion)
            return false;

        LlamadaVishingUI llam = actual.tarjetaDocumento.GetComponent<LlamadaVishingUI>();
        if (llam != null && !llam.EstaListaParaInspeccion)
            return false;

        return true;
    }

    private void AsegurarCacheEstrellas()
    {
        if (vidasVisuales == null) return;
        if (coloresOriginalesEstrellas != null && coloresOriginalesEstrellas.Length == vidasVisuales.Length)
            return;

        coloresOriginalesEstrellas = new Color[vidasVisuales.Length];
        for (int i = 0; i < vidasVisuales.Length; i++)
        {
            Color c = Color.white;
            if (vidasVisuales[i] != null)
            {
                Image img = vidasVisuales[i].GetComponent<Image>();
                if (img != null)
                {
                    c = new Color(img.color.r, img.color.g, img.color.b, 1f);
                    img.raycastTarget = false;
                }
            }
            coloresOriginalesEstrellas[i] = c;
        }
    }

    private void ConfigurarEstadoVisualEstrella(int indice, bool activa)
    {
        if (vidasVisuales == null || indice < 0 || indice >= vidasVisuales.Length) return;
        GameObject estrellaObj = vidasVisuales[indice];
        if (estrellaObj == null) return;

        AsegurarCacheEstrellas();
        estrellaObj.SetActive(true);

        Image img = estrellaObj.GetComponent<Image>();
        GiroEstrellaUI giro = estrellaObj.GetComponent<GiroEstrellaUI>();

        if (activa)
        {
            if (giro != null) giro.enabled = true;
            if (img != null)
            {
                img.color = coloresOriginalesEstrellas[indice];
                img.raycastTarget = false;
            }
        }
        else
        {
            if (giro != null) giro.enabled = false;
            estrellaObj.transform.localRotation = Quaternion.identity;
            if (img != null)
            {
                img.color = new Color(colorEstrellaApagada.r, colorEstrellaApagada.g, colorEstrellaApagada.b, alphaEstrellaApagada);
                img.raycastTarget = false;
            }
        }
    }

    private void PerderUnaEstrella()
    {
        if (vidas <= 0) return;
        vidas--;
        if (vidasVisuales != null && vidas >= 0 && vidas < vidasVisuales.Length && vidasVisuales[vidas] != null)
        {
            StartCoroutine(EfectoExplosionEstrella(vidasVisuales[vidas].transform));
            ConfigurarEstadoVisualEstrella(vidas, false);
        }
    }

    public void IniciarTurno()
    {
        if (casos == null || casos.Length == 0) return;

        StopAllCoroutines();
        LimpiarFragmentosExplosion();

        PrepararOrdenCasosPorTramos();

        indiceActual = 0;
        aciertos = 0;
        racha = 0;
        vidas = vidasVisuales.Length;
        temblando = false;
        terminoPorTiempo = false;
        normasFalladas = "";
        falloDigital = false;
        falloNormativo = false;
        falsosNegativosCriticos = 0;
        falsosPositivosOperativos = 0;
        totalFallosInspeccionTurno = 0;
        casosPorNorma.Clear();
        aciertosPorNorma.Clear();
        tiempoRestante = tiempoTotalTurno;

        if (scriptAudio != null)
            scriptAudio.CambiarMusica(scriptAudio.musicaTurno);

        AsegurarCacheEstrellas();
        for (int i = 0; i < vidasVisuales.Length; i++)
            ConfigurarEstadoVisualEstrella(i, true);

        if (panelManual != null) panelManual.SetActive(false);
        if (barraGuiaPaso != null) barraGuiaPaso.SetActive(false);
        if (panelResumenFinal != null) panelResumenFinal.SetActive(false);

        barraProgreso.maxValue = casos.Length;
        barraProgreso.value = 0;
        ActualizarTextoRacha();
        ActualizarTextoReloj();
        CargarCasoActual();
    }

    void PrepararOrdenCasosPorTramos()
    {
        List<DatosCasoTurno> tramo1 = new List<DatosCasoTurno>();
        List<DatosCasoTurno> tramo2 = new List<DatosCasoTurno>();
        List<DatosCasoTurno> tramo3 = new List<DatosCasoTurno>();

        for (int i = 0; i < casos.Length; i++)
        {
            DatosCasoTurno c = casos[i];
            if (c == null) continue;
            int nivel = Mathf.Clamp(c.nivelDificultad, 1, 3);
            if (nivel == 1) tramo1.Add(c);
            else if (nivel == 2) tramo2.Add(c);
            else tramo3.Add(c);
        }

        if (mezclarCasosAlAzar)
        {
            MezclarLista(tramo1);
            MezclarLista(tramo2);
            MezclarLista(tramo3);
        }

        List<DatosCasoTurno> ordenados = new List<DatosCasoTurno>(casos.Length);
        ordenados.AddRange(tramo1);
        ordenados.AddRange(tramo2);
        ordenados.AddRange(tramo3);
        casos = ordenados.ToArray();
    }

    private void MezclarLista(List<DatosCasoTurno> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int indiceAzar = Random.Range(0, i + 1);
            DatosCasoTurno temporal = lista[i];
            lista[i] = lista[indiceAzar];
            lista[indiceAzar] = temporal;
        }
    }

    void CargarCasoActual()
    {
        ultimoSegundoAlerta = -1;
        bloqueado = false;
        pistasEncontradas = 0;
        fallosInspeccionCaso = 0;
        penalizacionInspeccionAplicada = false;
        tiempoSinPista = 0f;
        tiempoEnCasoActual = 0f;
        impacienciaActivada = false;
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

        if (actual.imagenClienteOpcional != null && actual.spriteClienteNormal != null)
        {
            actual.imagenClienteOpcional.sprite = actual.spriteClienteNormal;
        }

        RectTransform rect = actual.tarjetaDocumento.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            StartCoroutine(AnimarEscala(rect, 0.85f, 1f, 0.18f));
        }

        PistaClicable[] pistas = actual.tarjetaDocumento.GetComponentsInChildren<PistaClicable>(true);
        foreach (PistaClicable p in pistas)
            p.ReiniciarPista();

        ActualizarTextoPistasEIntentos();
        if (textoAnalisisPista != null)
            textoAnalisisPista.text = "Inspecciona las zonas demarcadas y haz clic en las " + actual.pistasNecesarias + " pistas clave (cada intento en falso cuenta).";

        if (actual.tarjetaDocumento.GetComponent<ImpresoraCasoUI>() != null)
            ActualizarGuia("Paso 1: Pulsa 'Imprimir' para emitir la orden física y revisar sus " + actual.pistasNecesarias + " pistas clave.");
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

    private void ActualizarTextoPistasEIntentos()
    {
        int necesarias = ObtenerPistasNecesariasCasoActual();
        int maxIntentos = ObtenerMaxFallosInspeccionCasoActual();
        int restantes = ObtenerIntentosRestantesCasoActual();

        if (textoIntentosInspeccionOpcional != null)
        {
            if (textoPistas != null)
                textoPistas.text = "Pistas revisadas: " + pistasEncontradas + " / " + necesarias;
            textoIntentosInspeccionOpcional.text = "Intentos: " + restantes + " / " + maxIntentos;
        }
        else if (textoPistas != null)
        {
            string hex = restantes <= 0 ? "#FF8A8A" : (restantes == 1 ? "#FFD166" : "#D6F4FF");
            textoPistas.text = "Pistas: " + pistasEncontradas + " / " + necesarias +
                               "\n<size=60%><color=" + hex + ">Intentos: " + restantes + " / " + maxIntentos + "</color></size>";
        }
    }

    public void ActualizarGuia(string mensaje)
    {
        if (textoGuiaPaso != null)
            textoGuiaPaso.text = mensaje;
    }

    public void RegistrarPistaEncontrada(string analisis = "", bool esPistaClave = true, bool consumeIntentoSiContexto = false, string etiquetaZona = "")
    {
        tiempoSinPista = 0f;
        DatosCasoTurno actual = casos[indiceActual];
        string prefijoZona = string.IsNullOrEmpty(etiquetaZona) ? "" : ("[" + etiquetaZona + "] ");

        if (!esPistaClave)
        {
            if (scriptAudio != null)
                scriptAudio.ReproducirClic();

            if (consumeIntentoSiContexto)
            {
                ProcesarFalloInspeccion("Dato contextual: " + prefijoZona + analisis);
            }
            else
            {
                if (textoAnalisisPista != null && !string.IsNullOrEmpty(analisis))
                    textoAnalisisPista.text = "Contexto (no suma pista clave ni gasta intento): " + prefijoZona + analisis;

                int pendientes = Mathf.Max(0, actual.pistasNecesarias - pistasEncontradas);
                ActualizarGuia("Dato contextual revisado. Aún debes hallar " + pendientes + " pista(s) clave para decidir.");
            }
            return;
        }

        if (textoAnalisisPista != null && !string.IsNullOrEmpty(analisis))
            textoAnalisisPista.text = "Hallazgo: " + prefijoZona + analisis;

        if (scriptAudio != null)
            scriptAudio.ReproducirPista();

        pistasEncontradas++;
        ActualizarTextoPistasEIntentos();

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
    }

    public void NotificarPistaYaRevisada(string analisis, bool esPistaClave, string etiquetaZona = "")
    {
        tiempoSinPista = 0f;
        if (scriptAudio != null)
            scriptAudio.ReproducirClic();

        string prefijoZona = string.IsNullOrEmpty(etiquetaZona) ? "" : ("[" + etiquetaZona + "] ");
        string etiquetaTipo = esPistaClave ? "Pista ya registrada: " : "Contexto ya revisado: ";
        if (textoAnalisisPista != null && !string.IsNullOrEmpty(analisis))
            textoAnalisisPista.text = etiquetaTipo + prefijoZona + analisis;
    }

    public void RegistrarIntentoFallidoInspeccion(Vector2 posicionPantalla)
    {
        ProcesarFalloInspeccion(null);
    }

    private void ProcesarFalloInspeccion(string detalleOpcional)
    {
        if (!CasoActualListoParaInspeccion()) return;
        if (panelManual != null && panelManual.activeSelf) return;

        DatosCasoTurno actual = casos[indiceActual];
        if (pistasEncontradas >= actual.pistasNecesarias) return;

        if (penalizacionInspeccionAplicada)
        {
            if (scriptAudio != null) scriptAudio.ReproducirClic();
            if (textoAnalisisPista != null)
                textoAnalisisPista.text = "Intentos agotados en este caso: haz clic en las zonas resaltadas en ámbar para completar las pistas.";
            return;
        }

        fallosInspeccionCaso++;
        totalFallosInspeccionTurno++;
        tiempoSinPista = 0f;

        int maxIntentos = ObtenerMaxFallosInspeccionCasoActual();
        int restantes = ObtenerIntentosRestantesCasoActual();
        ActualizarTextoPistasEIntentos();

        if (restantes > 0)
        {
            if (scriptAudio != null) scriptAudio.ReproducirClic();
            if (textoPistas != null)
                StartCoroutine(AnimarEscala(textoPistas.rectTransform, 1.10f, 1f, 0.14f));

            string aviso = (restantes == 1)
                ? "¡Atención! Zona sin hallazgo clave. Cada intento cuenta: te queda 1 último intento."
                : ("Zona sin hallazgo clave. Cada intento cuenta: te quedan " + restantes + " de " + maxIntentos + " intentos.");

            if (textoAnalisisPista != null)
                textoAnalisisPista.text = string.IsNullOrEmpty(detalleOpcional) ? aviso : (detalleOpcional + " (" + aviso + ")");

            ActualizarGuia(aviso);
            return;
        }

        penalizacionInspeccionAplicada = true;
        bool descontar = penalizarEstrellaAlAgotarIntentos && (vidas > 1 || permitirDerrotaPorInspeccion);
        if (descontar)
            PerderUnaEstrella();

        if (scriptAudio != null) scriptAudio.ReproducirError();
        StartCoroutine(AnimarTemblor(actual.tarjetaDocumento.GetComponent<RectTransform>()));

        if (descontar && vidas <= 0 && permitirDerrotaPorInspeccion)
        {
            bloqueado = true;
            relojActivo = false;
            MostrarResumenFinal();
            return;
        }

        PistaClicable[] pistas = actual.tarjetaDocumento.GetComponentsInChildren<PistaClicable>(true);
        for (int i = 0; i < pistas.Length; i++)
        {
            if (pistas[i] != null && pistas[i].esPistaClave && !pistas[i].YaEncontrada)
                pistas[i].ActivarGuiaAsistencia();
        }

        string msgAgotado = descontar
            ? "Límite de intentos alcanzado (-1 estrella). Se resaltaron las pistas clave pendientes para continuar."
            : "Límite de intentos alcanzado (última estrella protegida). Se resaltaron las pistas clave pendientes para continuar.";

        if (textoAnalisisPista != null)
            textoAnalisisPista.text = msgAgotado;
        ActualizarGuia(msgAgotado);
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
            ActualizarTextoPistasEIntentos();
            if (textoPistas != null)
                StartCoroutine(AnimarEscala(textoPistas.rectTransform, 1.10f, 1f, 0.16f));
            if (textoAnalisisPista != null)
                textoAnalisisPista.text = "Revisa las " + actual.pistasNecesarias + " pistas clave antes de sellar tu decisión.";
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

        string normaClave = string.IsNullOrEmpty(actual.categoriaNorma) ? "General" : actual.categoriaNorma;
        if (!casosPorNorma.ContainsKey(normaClave)) casosPorNorma[normaClave] = 0;
        if (!aciertosPorNorma.ContainsKey(normaClave)) aciertosPorNorma[normaClave] = 0;
        casosPorNorma[normaClave]++;
        if (acerto) aciertosPorNorma[normaClave]++;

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
            PerderUnaEstrella();

            if (!actual.debeAprobar && eligioAprobar)
                falsosNegativosCriticos++;
            else if (actual.debeAprobar && !eligioAprobar)
                falsosPositivosOperativos++;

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
        if (terminoPorTiempo && vidasVisuales != null)
        {
            int estrellasActivas = Mathf.Min(vidas, vidasVisuales.Length);
            for (int i = 0; i < estrellasActivas; i++)
            {
                if (vidasVisuales[i] != null)
                {
                    StartCoroutine(EfectoExplosionEstrella(vidasVisuales[i].transform));
                    ConfigurarEstadoVisualEstrella(i, false);
                }
            }
            vidas = 0;
        }
        if (barraGuiaPaso != null) barraGuiaPaso.SetActive(false);
        if (panelManual != null) panelManual.SetActive(false);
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
            estadoLargo = "NO HABILITADO — Tiempo SLA agotado; repasa el Manual NexoBank para agilizar tu criterio";
            if (scriptAudio != null) scriptAudio.ReproducirDerrotaTiempo();
        }
        else if (vidas <= 0 || porcentaje < 80)
        {
            tituloFinal = "NO HABILITADO — A REPASAR";
            estadoCorto = "No habilitado";
            estadoLargo = "NO HABILITADO — Por debajo del estándar mínimo (80%) o límite de fallos";
            if (scriptAudio != null) scriptAudio.ReproducirDerrotaFallos();
        }
        else if (falsosNegativosCriticos == 0)
        {
            tituloFinal = "¡HABILITADO — ESTÁNDAR CUMPLIDO!";
            estadoCorto = "Habilitado";
            estadoLargo = "HABILITADO — Estándar mínimo bancario cumplido sin brechas críticas";
            if (scriptAudio != null) scriptAudio.ReproducirVictoria();
        }
        else
        {
            tituloFinal = "CONDICIONADO A REFUERZO";
            estadoCorto = "Condicionado";
            estadoLargo = "CONDICIONADO A REFUERZO — Cumple efectividad, pero aprobó " + falsosNegativosCriticos + " operación(es) de riesgo";
            if (scriptAudio != null) scriptAudio.ReproducirVictoria();
        }

        string nombreColaborador = "Colaborador NexoBank";
        if (scriptPadron != null && scriptPadron.TieneSesionActiva && !string.IsNullOrEmpty(scriptPadron.NombreParaCertificado))
        {
            nombreColaborador = scriptPadron.NombreParaCertificado;
        }
        else if (scriptSupervisor != null && scriptSupervisor.inputNombreJugador != null && !string.IsNullOrWhiteSpace(scriptSupervisor.inputNombreJugador.text))
        {
            nombreColaborador = scriptSupervisor.inputNombreJugador.text.Trim();
        }

        bool cumpleEstandar = !terminoPorTiempo && vidas > 0 && porcentaje >= 80;
        int minAciertosMedalla = Mathf.CeilToInt(casos.Length * 0.8f);
        ConfigurarMedalla(medallaCeroFraude, cumpleEstandar && !falloDigital && falsosNegativosCriticos == 0 && aciertos >= minAciertosMedalla);
        ConfigurarMedalla(medallaGuardianNormas, cumpleEstandar && !falloNormativo && falsosNegativosCriticos == 0 && aciertos >= minAciertosMedalla);
        ConfigurarMedalla(medallaVelocidad, cumpleEstandar && tiempoRestante >= (tiempoTotalTurno * 0.30f));

        string resumenNormas = ConstruirResumenPorNorma();
        textoResumenFinal.text = "<b>" + tituloFinal + "</b>\n" +
                                 "Colaborador: <b>" + nombreColaborador + "</b>\n\n" +
                                 "Efectividad: <b>" + porcentaje + "%</b> (" + aciertos + " / " + casos.Length + " casos)  |  Tiempo: " + segundosUsados + "s\n" +
                                 "Brechas críticas (riesgo aprobado): <b>" + falsosNegativosCriticos + "</b>  |  Falsas alarmas: " + falsosPositivosOperativos + "  |  Clics fuera de pista: " + totalFallosInspeccionTurno + "\n\n" +
                                 estadoLargo +
                                 (string.IsNullOrEmpty(resumenNormas) ? "" : "\n\n<b>Desglose por norma:</b>\n" + resumenNormas);

        if (scriptSupervisor != null)
        {
            scriptSupervisor.GuardarEvaluacionJugador("TURNO NEXOBANK", porcentaje, segundosUsados, estadoCorto, estadoLargo, normasFalladas, falsosNegativosCriticos, falsosPositivosOperativos);
        }
    }

    private string ConstruirResumenPorNorma()
    {
        if (casosPorNorma.Count == 0) return "";
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (KeyValuePair<string, int> kv in casosPorNorma)
        {
            int ok = aciertosPorNorma.ContainsKey(kv.Key) ? aciertosPorNorma[kv.Key] : 0;
            if (sb.Length > 0) sb.Append("  ·  ");
            sb.Append(kv.Key).Append(": ").Append(ok).Append("/").Append(kv.Value);
        }
        return sb.ToString();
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
        StopAllCoroutines();
        LimpiarFragmentosExplosion();
        if (reproductorVoz != null) reproductorVoz.Stop();
        if (scriptMenu != null) scriptMenu.BotonVolverMenu();
    }

    private void LimpiarFragmentosExplosion()
    {
        for (int i = 0; i < fragmentosExplosionActivos.Count; i++)
        {
            if (fragmentosExplosionActivos[i] != null)
                Destroy(fragmentosExplosionActivos[i]);
        }
        fragmentosExplosionActivos.Clear();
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

    IEnumerator EfectoExplosionEstrella(Transform estrella)
    {
        if (estrella == null) yield break;

        int cantidadFragmentos = 16;
        GameObject[] fragmentos = new GameObject[cantidadFragmentos];
        Image[] imagenesFragmentos = new Image[cantidadFragmentos];
        Vector2[] velocidades = new Vector2[cantidadFragmentos];

        Canvas canvasPrincipal = estrella.GetComponentInParent<Canvas>();
        Transform contenedor = (canvasPrincipal != null) ? canvasPrincipal.transform : estrella.root;

        Sprite spriteEstrella = null;
        Image imgOriginal = estrella.GetComponent<Image>();
        if (imgOriginal != null) spriteEstrella = imgOriginal.sprite;

        // 1. Destello central que se expande de golpe en el lugar de la estrella
        GameObject destello = new GameObject("DestelloEstrella");
        destello.transform.SetParent(contenedor, false);
        destello.transform.position = estrella.position;
        destello.transform.SetAsLastSibling();
        fragmentosExplosionActivos.Add(destello);

        Image imgDestello = destello.AddComponent<Image>();
        imgDestello.sprite = spriteEstrella;
        imgDestello.color = Color.white;
        imgDestello.raycastTarget = false;
        destello.GetComponent<RectTransform>().sizeDelta = new Vector2(80f, 80f);

        // 2. Fragmentos grandes que salen disparados en todas direcciones
        for (int i = 0; i < cantidadFragmentos; i++)
        {
            GameObject f = new GameObject("FragmentoEstrella");
            f.transform.SetParent(contenedor, false);
            f.transform.position = estrella.position;
            f.transform.SetAsLastSibling();
            fragmentosExplosionActivos.Add(f);

            Image img = f.AddComponent<Image>();
            img.sprite = spriteEstrella;
            img.color = (i % 3 == 0) ? Color.white : colorExplosionEstrella;
            img.raycastTarget = false;

            float tamano = Random.Range(26f, 44f);
            f.GetComponent<RectTransform>().sizeDelta = new Vector2(tamano, tamano);

            float angulo = (i * (360f / cantidadFragmentos) + Random.Range(-12f, 12f)) * Mathf.Deg2Rad;
            float fuerza = Random.Range(240f, 420f);
            velocidades[i] = new Vector2(Mathf.Cos(angulo), Mathf.Sin(angulo)) * fuerza;
            fragmentos[i] = f;
            imagenesFragmentos[i] = img;
        }

        float t = 0f;
        float duracion = 0.75f;

        while (t < duracion)
        {
            t += Time.deltaTime;
            float progreso = t / duracion;

            // Animación del destello central (crece rápido y se apaga al inicio)
            if (destello != null)
            {
                float progresoDestello = Mathf.Clamp01(t / 0.25f);
                float escalaDestello = Mathf.Lerp(1f, 2.6f, progresoDestello);
                destello.transform.localScale = new Vector3(escalaDestello, escalaDestello, 1f);
                imgDestello.color = new Color(1f, 1f, 1f, 1f - progresoDestello);
            }

            // Animación de los 16 fragmentos con gravedad suave
            for (int i = 0; i < cantidadFragmentos; i++)
            {
                if (fragmentos[i] != null)
                {
                    velocidades[i].y -= 450f * Time.deltaTime;
                    fragmentos[i].transform.localPosition += (Vector3)(velocidades[i] * Time.deltaTime);
                    fragmentos[i].transform.Rotate(0f, 0f, 480f * Time.deltaTime);

                    float escala = Mathf.Lerp(1.25f, 0f, progreso);
                    fragmentos[i].transform.localScale = new Vector3(escala, escala, 1f);

                    Image img = imagenesFragmentos[i];
                    img.color = new Color(img.color.r, img.color.g, img.color.b, 1f - progreso);
                }
            }
            yield return null;
        }

        if (destello != null)
        {
            fragmentosExplosionActivos.Remove(destello);
            Destroy(destello);
        }
        for (int i = 0; i < cantidadFragmentos; i++)
        {
            if (fragmentos[i] != null)
            {
                fragmentosExplosionActivos.Remove(fragmentos[i]);
                Destroy(fragmentos[i]);
            }
        }
    }
}
