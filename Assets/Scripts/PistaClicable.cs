using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PistaClicable : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject marcaVisual;
    public GestorTurnoEscritorio gestor;
    public string textoAnalisis;
    public bool esPistaClave = true;

    [Header("Segmentación y Contexto (Opcional)")]
    public string etiquetaZona = "";
    public bool consumeIntentoSiEsContexto = false;
    public Image imagenZona;
    public Image imagenBorde;
    public Image imagenMarcaVisual;
    public TextMeshProUGUI textoEtiquetaOpcional;

    [Header("Estilos Visuales")]
    public Color colorFondoReposo = new Color(0f, 0.59f, 0.84f, 0.06f);
    public Color colorBordeReposo = new Color(0f, 0.59f, 0.84f, 0.45f);
    public Color colorFondoHover = new Color(0f, 0.59f, 0.84f, 0.16f);
    public Color colorBordeHover = new Color(0f, 0.72f, 0.96f, 0.95f);
    public Color colorMarcaClave = new Color(0.98f, 0.86f, 0.18f, 0.24f);
    public Color colorBordeClave = new Color(0.96f, 0.62f, 0.04f, 0.95f);
    public Color colorMarcaContexto = new Color(0.38f, 0.55f, 0.68f, 0.20f);
    public Color colorBordeContexto = new Color(0.28f, 0.52f, 0.70f, 0.88f);
    public Color colorBordeAsistencia = new Color(0.96f, 0.62f, 0.04f, 0.95f);

    private bool yaEncontrada = false;
    private bool punteroEncima = false;
    private bool asistenciaActiva = false;
    private Coroutine corrutinaPulso;
    private Coroutine corrutinaAsistencia;

    public bool YaEncontrada => yaEncontrada;
    public bool AsistenciaActiva => asistenciaActiva;

    void Awake()
    {
        ResolverReferencias();
        ActualizarEstiloVisual();
    }

    void OnDisable()
    {
        punteroEncima = false;
        transform.localScale = Vector3.one;
    }

    private void ResolverReferencias()
    {
        if (imagenZona == null)
            imagenZona = GetComponent<Image>();

        if (imagenBorde == null)
        {
            Transform trBorde = transform.Find("Borde_Visual");
            if (trBorde != null)
                imagenBorde = trBorde.GetComponent<Image>();
        }

        if (imagenBorde != null)
        {
            imagenBorde.raycastTarget = false;
            imagenBorde.type = Image.Type.Sliced;
            imagenBorde.fillCenter = false;
        }

        if (imagenMarcaVisual == null && marcaVisual != null)
            imagenMarcaVisual = marcaVisual.GetComponent<Image>();
    }

    private bool ContenedorListoParaInspeccion()
    {
        ImpresoraCasoUI imp = GetComponentInParent<ImpresoraCasoUI>();
        if (imp != null && !imp.EstaListaParaInspeccion)
            return false;

        LlamadaVishingUI llam = GetComponentInParent<LlamadaVishingUI>();
        if (llam != null && !llam.EstaListaParaInspeccion)
            return false;

        if (gestor != null && !gestor.CasoActualListoParaInspeccion())
            return false;

        return true;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!ContenedorListoParaInspeccion()) return;
        punteroEncima = true;
        ActualizarEstiloVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        punteroEncima = false;
        ActualizarEstiloVisual();
    }

    public void AlHacerClicEnPista()
    {
        if (!ContenedorListoParaInspeccion()) return;

        ResolverReferencias();

        if (yaEncontrada)
        {
            if (gestor != null)
                gestor.NotificarPistaYaRevisada(textoAnalisis, esPistaClave, etiquetaZona);

            IniciarPulsoBreve();
            return;
        }

        yaEncontrada = true;
        DetenerAsistencia();

        if (marcaVisual != null)
            marcaVisual.SetActive(true);

        ActualizarEstiloVisual();
        IniciarPulsoBreve();

        if (gestor != null)
            gestor.RegistrarPistaEncontrada(textoAnalisis, esPistaClave, consumeIntentoSiEsContexto, etiquetaZona);
    }

    public void ActivarGuiaAsistencia()
    {
        if (yaEncontrada || !esPistaClave) return;

        ResolverReferencias();
        asistenciaActiva = true;

        if (corrutinaAsistencia != null)
            StopCoroutine(corrutinaAsistencia);

        if (gameObject.activeInHierarchy)
            corrutinaAsistencia = StartCoroutine(CorrutinaPulsoAsistencia());
        else
            ActualizarEstiloVisual();
    }

    public void ReiniciarPista()
    {
        ResolverReferencias();
        StopAllCoroutines();
        corrutinaPulso = null;
        corrutinaAsistencia = null;

        yaEncontrada = false;
        punteroEncima = false;
        asistenciaActiva = false;
        transform.localScale = Vector3.one;

        if (marcaVisual != null)
            marcaVisual.SetActive(false);

        ActualizarEstiloVisual();
    }

    private void DetenerAsistencia()
    {
        asistenciaActiva = false;
        if (corrutinaAsistencia != null)
        {
            StopCoroutine(corrutinaAsistencia);
            corrutinaAsistencia = null;
        }
    }

    private void ActualizarEstiloVisual()
    {
        if (textoEtiquetaOpcional != null)
        {
            bool mostrarEtiqueta = !string.IsNullOrEmpty(etiquetaZona) && (punteroEncima || yaEncontrada);
            textoEtiquetaOpcional.gameObject.SetActive(mostrarEtiqueta);
            if (mostrarEtiqueta)
                textoEtiquetaOpcional.text = etiquetaZona;
        }

        if (yaEncontrada)
        {
            if (imagenMarcaVisual != null)
                imagenMarcaVisual.color = esPistaClave ? colorMarcaClave : colorMarcaContexto;

            if (imagenZona != null)
            {
                Color cBase = punteroEncima ? colorFondoHover : colorFondoReposo;
                imagenZona.color = new Color(cBase.r, cBase.g, cBase.b, punteroEncima ? 0.08f : 0.02f);
            }

            if (imagenBorde != null)
                imagenBorde.color = esPistaClave ? colorBordeClave : colorBordeContexto;

            return;
        }

        if (imagenZona != null)
            imagenZona.color = punteroEncima ? colorFondoHover : colorFondoReposo;

        if (imagenBorde != null)
        {
            if (punteroEncima)
                imagenBorde.color = colorBordeHover;
            else if (asistenciaActiva)
                imagenBorde.color = colorBordeAsistencia;
            else
                imagenBorde.color = colorBordeReposo;
        }
    }

    private void IniciarPulsoBreve()
    {
        if (!gameObject.activeInHierarchy) return;
        if (corrutinaPulso != null)
            StopCoroutine(corrutinaPulso);
        corrutinaPulso = StartCoroutine(CorrutinaPulsoBreve());
    }

    private IEnumerator CorrutinaPulsoBreve()
    {
        float duracionMitad = 0.08f;
        float t = 0f;
        while (t < duracionMitad)
        {
            t += Time.deltaTime;
            float s = Mathf.Lerp(1f, 1.035f, t / duracionMitad);
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        t = 0f;
        while (t < duracionMitad)
        {
            t += Time.deltaTime;
            float s = Mathf.Lerp(1.035f, 1f, t / duracionMitad);
            transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }

        transform.localScale = Vector3.one;
        corrutinaPulso = null;
    }

    private IEnumerator CorrutinaPulsoAsistencia()
    {
        while (asistenciaActiva && !yaEncontrada)
        {
            if (!punteroEncima)
            {
                float onda = 0.5f + 0.5f * Mathf.Sin(Time.time * 5.5f);
                if (imagenBorde != null)
                    imagenBorde.color = Color.Lerp(colorBordeReposo, colorBordeAsistencia, onda);

                if (imagenZona != null)
                    imagenZona.color = new Color(colorBordeAsistencia.r, colorBordeAsistencia.g, colorBordeAsistencia.b, Mathf.Lerp(0.05f, 0.15f, onda));
            }
            yield return null;
        }

        corrutinaAsistencia = null;
        ActualizarEstiloVisual();
    }
}
