using UnityEngine;
using System.Collections;

public class EfectosTurnoUI : MonoBehaviour
{
    public void GolpeSello(RectTransform sello)
    {
        if (sello != null) StartCoroutine(AnimarEscala(sello, 3.2f, 1.8f, 0.16f));
    }

    public void EntradaTarjeta(RectTransform tarjeta)
    {
        if (tarjeta != null) StartCoroutine(AnimarEscala(tarjeta, 0.85f, 1f, 0.2f));
    }

    public void ReboteRacha(RectTransform textoRacha)
    {
        if (textoRacha != null) StartCoroutine(AnimarEscala(textoRacha, 1.35f, 1f, 0.22f));
    }

    public void TemblorError(RectTransform objetivo)
    {
        if (objetivo != null) StartCoroutine(AnimarTemblor(objetivo));
    }

    IEnumerator AnimarEscala(RectTransform objetivo, float inicio, float fin, float duracion)
    {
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
        Vector2 posOriginal = objetivo.anchoredPosition;
        float t = 0f;
        while (t < 0.28f)
        {
            t += Time.deltaTime;
            float desplazamientoX = Mathf.Sin(t * 55f) * 14f;
            objetivo.anchoredPosition = new Vector2(posOriginal.x + desplazamientoX, posOriginal.y);
            yield return null;
        }
        objetivo.anchoredPosition = posOriginal;
    }
}