using UnityEngine;
using System.Collections;

public class LlamadaVishingUI : MonoBehaviour
{
    [Header("Elementos de la Llamada")]
    public GameObject panelTapaLlamada;
    public AudioSource reproductorLlamada;
    public GestorAudio scriptAudio;
    public GestorTurnoEscritorio scriptTurno;

    [Header("Audios de la Llamada")]
    public AudioClip sonidoTimbre;
    public AudioClip sonidoContestar;
    public AudioClip audioVozVishing;

    private bool yaContestada = false;

    void OnEnable()
    {
        yaContestada = false;
        if (panelTapaLlamada != null) panelTapaLlamada.SetActive(true);

        if (reproductorLlamada != null && sonidoTimbre != null)
        {
            reproductorLlamada.Stop();
            reproductorLlamada.clip = sonidoTimbre;
            reproductorLlamada.loop = true;
            reproductorLlamada.Play();
        }
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (reproductorLlamada != null)
        {
            reproductorLlamada.Stop();
            reproductorLlamada.loop = false;
        }
    }

    public void BotonContestarLlamada()
    {
        if (yaContestada) return;
        yaContestada = true;

        if (panelTapaLlamada != null) panelTapaLlamada.SetActive(false);
        StartCoroutine(SecuenciaContestar());
    }

    IEnumerator SecuenciaContestar()
    {
        if (reproductorLlamada != null)
        {
            reproductorLlamada.Stop();
            reproductorLlamada.loop = false;
        }

        if (scriptAudio != null && scriptAudio.reproductorEfectos != null && sonidoContestar != null)
        {
            scriptAudio.reproductorEfectos.PlayOneShot(sonidoContestar);
        }

        if (scriptTurno != null)
            scriptTurno.ActualizarGuia("Paso 1: Escucha la llamada y haz clic en 2 señales de alerta.");

        yield return new WaitForSeconds(0.35f);

        if (reproductorLlamada != null && audioVozVishing != null)
        {
            reproductorLlamada.clip = audioVozVishing;
            reproductorLlamada.loop = false;
            reproductorLlamada.Play();
        }
    }
}