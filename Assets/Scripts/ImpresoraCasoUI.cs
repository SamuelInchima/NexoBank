using UnityEngine;
using System.Collections;
using TMPro;

public class ImpresoraCasoUI : MonoBehaviour
{
    [Header("Elementos de la Impresora")]
    public RectTransform documentoImpreso;
    public CanvasGroup grupoDocumento;
    public GameObject botonImprimir;
    public GameObject visualImpresora;
    public TextMeshProUGUI textoEstadoImpresora;

    [Header("Ajustes de Animación")]
    public int pasosImpresion = 4;
    public float duracionPorPaso = 0.22f;
    public float pausaEntrePasos = 0.08f;
    public bool ocultarImpresoraAlTerminar = false;

    [Header("Audio")]
    public GestorAudio scriptAudio;
    public AudioClip sonidoImpresora;
    public GestorTurnoEscritorio scriptTurno;

    private Vector2 posicionFinal;
    private Vector2 posicionEscondida;
    private bool inicializado = false;
    private bool imprimiendo = false;
    private bool yaImpreso = false;

    public bool EstaListaParaInspeccion => yaImpreso && !imprimiendo;

    void Awake()
    {
        if (documentoImpreso != null)
        {
            posicionFinal = documentoImpreso.anchoredPosition;
            inicializado = true;
        }
    }

    void OnEnable()
    {
        if (!inicializado) return;

        imprimiendo = false;
        yaImpreso = false;

        float distancia = (documentoImpreso.rect.height > 10f) ? documentoImpreso.rect.height + 20f : 450f;
        posicionEscondida = posicionFinal + new Vector2(0f, distancia);
        documentoImpreso.anchoredPosition = posicionEscondida;

        if (grupoDocumento != null)
        {
            grupoDocumento.interactable = false;
            grupoDocumento.blocksRaycasts = false;
        }

        if (visualImpresora != null) visualImpresora.SetActive(true);
        if (botonImprimir != null) botonImprimir.SetActive(true);
        if (textoEstadoImpresora != null) textoEstadoImpresora.text = "1 orden pendiente";
    }

    public void BotonImprimirOrden()
    {
        if (imprimiendo || yaImpreso) return;
        StartCoroutine(AnimarImpresion());
    }

    IEnumerator AnimarImpresion()
    {
        imprimiendo = true;

        if (botonImprimir != null) botonImprimir.SetActive(false);
        if (textoEstadoImpresora != null) textoEstadoImpresora.text = "Imprimiendo orden";

        if (scriptAudio != null && scriptAudio.reproductorEfectos != null && sonidoImpresora != null)
        {
            scriptAudio.reproductorEfectos.PlayOneShot(sonidoImpresora);
        }

        for (int paso = 1; paso <= pasosImpresion; paso++)
        {
            Vector2 inicioPaso = documentoImpreso.anchoredPosition;
            float progreso = (float)paso / pasosImpresion;
            Vector2 destinoPaso = Vector2.Lerp(posicionEscondida, posicionFinal, progreso);

            float t = 0f;
            while (t < duracionPorPaso)
            {
                t += Time.deltaTime;
                documentoImpreso.anchoredPosition = Vector2.Lerp(inicioPaso, destinoPaso, t / duracionPorPaso);
                yield return null;
            }

            documentoImpreso.anchoredPosition = destinoPaso;

            if (paso < pasosImpresion)
                yield return new WaitForSeconds(pausaEntrePasos);
        }

        documentoImpreso.anchoredPosition = posicionFinal;

        if (grupoDocumento != null)
        {
            grupoDocumento.interactable = true;
            grupoDocumento.blocksRaycasts = true;
        }

        if (textoEstadoImpresora != null) textoEstadoImpresora.text = "Orden impresa";

        if (scriptTurno != null)
        {
            int req = scriptTurno.ObtenerPistasNecesariasCasoActual();
            scriptTurno.ActualizarGuia("Paso 1: Haz clic en " + req + " detalles clave dentro de la orden impresa (0 / " + req + ").");
        }

        if (ocultarImpresoraAlTerminar && visualImpresora != null)
        {
            yield return new WaitForSeconds(0.25f);
            visualImpresora.SetActive(false);
        }

        imprimiendo = false;
        yaImpreso = true;
    }
}