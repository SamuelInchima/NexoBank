using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class ManualLibreta : MonoBehaviour
{
    public GameObject[] paginas;
    public RectTransform contenedorPaginas;
    public TextMeshProUGUI textoNumeroPagina;
    public GestorAudio gestorAudio;

    [Header("Efecto de Cuaderno")]
    public float duracionPaso = 0.35f;
    public float inclinacionHoja = 3f;
    public float intensidadSombra = 0.28f;

    private int paginaActual = 0;
    private bool animando = false;
    private Color[] coloresOriginales;

    void Awake()
    {
        coloresOriginales = new Color[paginas.Length];
        for (int i = 0; i < paginas.Length; i++)
        {
            Image img = paginas[i].GetComponent<Image>();
            coloresOriginales[i] = img != null ? img.color : Color.white;
        }
    }

    void OnEnable()
    {
        StopAllCoroutines();
        animando = false;
        paginaActual = 0;
        RestaurarTodasLasPaginas();
        MostrarSoloPagina(0);
    }

    public void BotonPaginaSiguiente()
    {
        if (animando || paginaActual >= paginas.Length - 1) return;
        StartCoroutine(AnimarCambioHoja(paginaActual + 1, true));
    }

    public void BotonPaginaAnterior()
    {
        if (animando || paginaActual <= 0) return;
        StartCoroutine(AnimarCambioHoja(paginaActual - 1, false));
    }

    IEnumerator AnimarCambioHoja(int nuevaPagina, bool haciaAdelante)
    {
        animando = true;

        if (gestorAudio != null)
            gestorAudio.ReproducirPasarHoja();

        // Hacia adelante: la página actual gira arriba y destapa la nueva abajo.
        // Hacia atrás: la página anterior se despliega arriba sobre la actual.
        int indiceSuperior = haciaAdelante ? paginaActual : nuevaPagina;
        int indiceInferior = haciaAdelante ? nuevaPagina : paginaActual;

        GameObject hojaSuperior = paginas[indiceSuperior];
        GameObject hojaInferior = paginas[indiceInferior];

        RectTransform rectSuperior = hojaSuperior.GetComponent<RectTransform>();
        RectTransform rectInferior = hojaInferior.GetComponent<RectTransform>();
        Image imgSuperior = hojaSuperior.GetComponent<Image>();
        Image imgInferior = hojaInferior.GetComponent<Image>();

        hojaInferior.SetActive(true);
        hojaSuperior.SetActive(true);

        hojaInferior.transform.SetAsFirstSibling();
        hojaSuperior.transform.SetAsLastSibling();

        rectInferior.localScale = Vector3.one;
        rectInferior.localRotation = Quaternion.identity;

        Color colorSupOrig = coloresOriginales[indiceSuperior];
        Color colorInfOrig = coloresOriginales[indiceInferior];
        Color colorSupOscuro = OscurecerColor(colorSupOrig, intensidadSombra);
        Color colorInfOscuro = OscurecerColor(colorInfOrig, intensidadSombra);

        if (textoNumeroPagina != null)
            textoNumeroPagina.text = (nuevaPagina + 1) + " / " + paginas.Length;

        float tiempo = 0f;
        while (tiempo < duracionPaso)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracionPaso);
            float suave = Mathf.SmoothStep(0f, 1f, t);

            // 1 = hoja abierta, 0 = hoja doblada contra el lomo izquierdo
            float apertura = haciaAdelante ? (1f - suave) : suave;

            // Arco sutil que simula el levantamiento de la hoja al pasarla
            float curvaArco = Mathf.Sin(t * Mathf.PI);
            float escalaY = 1f + (curvaArco * 0.03f);
            float anguloZ = curvaArco * inclinacionHoja;

            rectSuperior.localScale = new Vector3(apertura, escalaY, 1f);
            rectSuperior.localRotation = Quaternion.Euler(0f, 0f, anguloZ);

            // Sombra dinámica: la hoja que sube se oscurece y la de abajo se aclara al quedar expuesta
            if (imgSuperior != null)
                imgSuperior.color = Color.Lerp(colorSupOscuro, colorSupOrig, apertura);

            if (imgInferior != null)
                imgInferior.color = Color.Lerp(colorInfOrig, colorInfOscuro, apertura);

            yield return null;
        }

        paginaActual = nuevaPagina;
        RestaurarTodasLasPaginas();
        MostrarSoloPagina(paginaActual);
        animando = false;
    }

    void RestaurarTodasLasPaginas()
    {
        for (int i = 0; i < paginas.Length; i++)
        {
            RectTransform rt = paginas[i].GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.localScale = Vector3.one;
                rt.localRotation = Quaternion.identity;
            }

            Image img = paginas[i].GetComponent<Image>();
            if (img != null && coloresOriginales != null && i < coloresOriginales.Length)
                img.color = coloresOriginales[i];
        }
    }

    Color OscurecerColor(Color original, float cantidad)
    {
        float factor = 1f - cantidad;
        return new Color(original.r * factor, original.g * factor, original.b * factor, original.a);
    }

    void MostrarSoloPagina(int indice)
    {
        paginaActual = indice;
        for (int i = 0; i < paginas.Length; i++)
        {
            paginas[i].SetActive(i == paginaActual);
        }

        if (textoNumeroPagina != null)
            textoNumeroPagina.text = (paginaActual + 1) + " / " + paginas.Length;
    }
}