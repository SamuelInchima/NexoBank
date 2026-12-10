using UnityEngine;

public class GestorAudio : MonoBehaviour
{
    [Header("Componentes AudioSource (Parlantes)")]
    public AudioSource reproductorMusica;
    public AudioSource reproductorEfectos;

    [Header("Músicas de Fondo")]
    public AudioClip musicaMenu;
    public AudioClip musicaTurno;

    [Header("Efectos de Interfaz y Turno")]
    public AudioClip sonidoClic;
    public AudioClip sonidoPista;
    public AudioClip sonidoSello;
    public AudioClip sonidoPasarHoja;
    public AudioClip sonidoAcierto;
    public AudioClip sonidoError;

    [Header("Sonidos de Fin de Turno")]
    public AudioClip sonidoVictoria;
    public AudioClip sonidoDerrotaFallos;
    public AudioClip sonidoDerrotaTiempo;

    void Start()
    {
        CambiarMusica(musicaMenu);
    }

    public void CambiarMusica(AudioClip nuevaCancion)
    {
        if (nuevaCancion == null || reproductorMusica == null) return;

        if (reproductorMusica.clip == nuevaCancion && reproductorMusica.isPlaying) return;

        reproductorMusica.clip = nuevaCancion;
        reproductorMusica.loop = true;
        reproductorMusica.Play();
    }

    public void DetenerMusica()
    {
        if (reproductorMusica != null)
            reproductorMusica.Stop();
    }

    public void ReproducirClic()
    {
        if (sonidoClic != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoClic);
    }

    public void ReproducirPista()
    {
        if (sonidoPista != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoPista);
    }

    public void ReproducirSello()
    {
        if (sonidoSello != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoSello);
    }

    public void ReproducirPasarHoja()
    {
        if (sonidoPasarHoja != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoPasarHoja);
    }

    public void ReproducirAcierto()
    {
        if (sonidoAcierto != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoAcierto);
    }

    public void ReproducirError()
    {
        if (sonidoError != null && reproductorEfectos != null)
            reproductorEfectos.PlayOneShot(sonidoError);
    }

    public void ReproducirVictoria()
    {
        DetenerMusica();
        if (sonidoVictoria != null && reproductorEfectos != null)
        {
            reproductorEfectos.Stop();
            reproductorEfectos.PlayOneShot(sonidoVictoria);
        }
    }

    public void ReproducirDerrotaFallos()
    {
        DetenerMusica();
        if (sonidoDerrotaFallos != null && reproductorEfectos != null)
        {
            reproductorEfectos.Stop();
            reproductorEfectos.PlayOneShot(sonidoDerrotaFallos);
        }
    }

    public void ReproducirDerrotaTiempo()
    {
        DetenerMusica();
        if (sonidoDerrotaTiempo != null && reproductorEfectos != null)
        {
            reproductorEfectos.Stop();
            reproductorEfectos.PlayOneShot(sonidoDerrotaTiempo);
        }
    }
}