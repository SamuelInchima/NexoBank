using UnityEngine;
using UnityEngine.UI;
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

    public bool EstaListaParaInspeccion => yaContestada && (panelTapaLlamada == null || !panelTapaLlamada.activeSelf);

    void OnEnable()
    {
        yaContestada = false;
        ActualizarInteraccionPistas(false);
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
        ActualizarInteraccionPistas(true);
        StartCoroutine(SecuenciaContestar());
    }

    private void ActualizarInteraccionPistas(bool habilitada)
    {
        PistaClicable[] pistas = GetComponentsInChildren<PistaClicable>(true);
        for (int i = 0; i < pistas.Length; i++)
        {
            if (pistas[i] == null) continue;
            Button btn = pistas[i].GetComponent<Button>();
            if (btn != null) btn.interactable = habilitada;
        }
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
        {
            int req = scriptTurno.ObtenerPistasNecesariasCasoActual();
            scriptTurno.ActualizarGuia("Paso 1: Escucha la llamada y haz clic en " + req + " señales de alerta (0 / " + req + ").");
        }

        yield return new WaitForSeconds(0.35f);

        if (reproductorLlamada != null && audioVozVishing != null)
        {
            reproductorLlamada.clip = audioVozVishing;
            reproductorLlamada.loop = false;
            reproductorLlamada.Play();
        }
    }
}
