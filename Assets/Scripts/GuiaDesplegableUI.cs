using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GuiaDesplegableUI : MonoBehaviour
{
    [Header("Cajón y Pestaña")]
    public RectTransform panelDeslizable;
    public RectTransform botonPestana;
    public TextMeshProUGUI textoBotonPestana;
    public float duracionDeslizamiento = 0.28f;

    [Header("Pasos Interactivos (3)")]
    public GameObject[] tarjetasPasos;
    public Image[] botonesIndicadores;
    public TextMeshProUGUI textoBotonSiguiente;
    public Color colorPasoActivo = new Color(0f, 0.59f, 0.84f);
    public Color colorPasoInactivo = new Color(0.12f, 0.23f, 0.37f);

    [Header("Audio")]
    public GestorAudio scriptAudio;

    private Vector2 posicionAbierta;
    private Vector2 posicionCerrada;
    private bool inicializado = false;
    private bool estaAbierto = false;
    private int pasoActual = 0;
    private Coroutine corrutinaDeslizar;

    void Awake()
    {
        if (panelDeslizable == null)
            panelDeslizable = GetComponent<RectTransform>();

        posicionAbierta = panelDeslizable.anchoredPosition;
        float ancho = (panelDeslizable.rect.width > 50f) ? panelDeslizable.rect.width : 430f;
        posicionCerrada = new Vector2(posicionAbierta.x - ancho, posicionAbierta.y);
        inicializado = true;
    }

    void OnEnable()
    {
        if (!inicializado) return;

        if (corrutinaDeslizar != null) StopCoroutine(corrutinaDeslizar);
        estaAbierto = false;
        panelDeslizable.anchoredPosition = posicionCerrada;

        if (textoBotonPestana != null)
            textoBotonPestana.text = "? ¿Cómo jugar? >";

        MostrarPaso(0, false);
    }

    void Update()
    {
        if (!estaAbierto && botonPestana != null)
        {
            float pulso = 1f + Mathf.Sin(Time.time * 3.5f) * 0.04f;
            botonPestana.localScale = new Vector3(pulso, pulso, 1f);
        }
    }

    public void BotonAlternarGuia()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();

        estaAbierto = !estaAbierto;

        if (botonPestana != null)
            botonPestana.localScale = Vector3.one;

        if (textoBotonPestana != null)
            textoBotonPestana.text = estaAbierto ? "< Ocultar" : "? ¿Cómo jugar? >";

        if (estaAbierto)
            MostrarPaso(0, false);

        Vector2 destino = estaAbierto ? posicionAbierta : posicionCerrada;
        if (corrutinaDeslizar != null) StopCoroutine(corrutinaDeslizar);
        corrutinaDeslizar = StartCoroutine(AnimarDeslizamiento(destino));
    }

    public void BotonSeleccionarPaso(int indice)
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        MostrarPaso(indice, true);
    }

    public void BotonSiguientePaso()
    {
        if (pasoActual < tarjetasPasos.Length - 1)
        {
            if (scriptAudio != null) scriptAudio.ReproducirClic();
            MostrarPaso(pasoActual + 1, true);
        }
        else
        {
            BotonAlternarGuia();
        }
    }

    void MostrarPaso(int indice, bool animar)
    {
        if (tarjetasPasos == null || tarjetasPasos.Length == 0) return;

        pasoActual = Mathf.Clamp(indice, 0, tarjetasPasos.Length - 1);

        for (int i = 0; i < tarjetasPasos.Length; i++)
        {
            if (tarjetasPasos[i] != null)
                tarjetasPasos[i].SetActive(i == pasoActual);
        }

        if (botonesIndicadores != null)
        {
            for (int i = 0; i < botonesIndicadores.Length; i++)
            {
                if (botonesIndicadores[i] != null)
                    botonesIndicadores[i].color = (i == pasoActual) ? colorPasoActivo : colorPasoInactivo;
            }
        }

        if (textoBotonSiguiente != null)
        {
            textoBotonSiguiente.text = (pasoActual < tarjetasPasos.Length - 1) ? "Siguiente >" : "¡Entendido!";
        }

        if (animar && tarjetasPasos[pasoActual] != null)
            StartCoroutine(AnimarPopTarjeta(tarjetasPasos[pasoActual].GetComponent<RectTransform>()));
    }

    IEnumerator AnimarDeslizamiento(Vector2 destino)
    {
        Vector2 inicio = panelDeslizable.anchoredPosition;
        float t = 0f;

        while (t < duracionDeslizamiento)
        {
            t += Time.deltaTime;
            float suave = Mathf.SmoothStep(0f, 1f, t / duracionDeslizamiento);
            panelDeslizable.anchoredPosition = Vector2.Lerp(inicio, destino, suave);
            yield return null;
        }

        panelDeslizable.anchoredPosition = destino;
    }

    IEnumerator AnimarPopTarjeta(RectTransform tarjeta)
    {
        if (tarjeta == null) yield break;

        float t = 0f;
        while (t < 0.14f)
        {
            t += Time.deltaTime;
            float escala = Mathf.Lerp(0.92f, 1f, t / 0.14f);
            tarjeta.localScale = new Vector3(escala, escala, 1f);
            yield return null;
        }
        tarjeta.localScale = Vector3.one;
    }
}