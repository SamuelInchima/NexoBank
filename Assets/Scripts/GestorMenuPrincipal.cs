using UnityEngine;
using TMPro;

public class GestorMenuPrincipal : MonoBehaviour
{
    [Header("Paneles Principales")]
    public GameObject panelMenuPrincipal;
    public GameObject panelIngresoTurno;
    public GameObject panelEscritorioTurno;
    public GameObject panelInstrucciones;
    public GameObject panelOpciones;

    [Header("Validación de Nombre o Código")]
    public TMP_InputField inputNombreColaborador;
    public TextMeshProUGUI textoAvisoNombre;

    [Header("Conexión con otros Scripts")]
    public GestorTurnoEscritorio scriptTurno;
    public GestorAudio scriptAudio;

    void Start()
    {
        panelMenuPrincipal.SetActive(true);
        panelIngresoTurno.SetActive(false);
        panelEscritorioTurno.SetActive(false);
        panelInstrucciones.SetActive(false);
        panelOpciones.SetActive(false);

        if (textoAvisoNombre != null) textoAvisoNombre.text = "";
    }

    public void BotonJugar()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        if (textoAvisoNombre != null) textoAvisoNombre.text = "";
        panelMenuPrincipal.SetActive(false);
        panelIngresoTurno.SetActive(true);
    }

    public void BotonIniciarTurno()
    {
        if (inputNombreColaborador != null && string.IsNullOrWhiteSpace(inputNombreColaborador.text))
        {
            if (scriptAudio != null) scriptAudio.ReproducirError();
            if (textoAvisoNombre != null)
                textoAvisoNombre.text = "Digita tu nombre o código de colaborador para iniciar.";
            return;
        }

        if (textoAvisoNombre != null) textoAvisoNombre.text = "";

        if (scriptAudio != null)
        {
            scriptAudio.ReproducirClic();
            scriptAudio.CambiarMusica(scriptAudio.musicaTurno);
        }
        panelIngresoTurno.SetActive(false);
        panelEscritorioTurno.SetActive(true);
        scriptTurno.IniciarTurno();
    }

    public void BotonInstrucciones()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        panelMenuPrincipal.SetActive(false);
        panelInstrucciones.SetActive(true);
    }

    public void BotonOpciones()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        panelMenuPrincipal.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void BotonVolverMenu()
    {
        if (scriptAudio != null)
        {
            scriptAudio.ReproducirClic();
            scriptAudio.CambiarMusica(scriptAudio.musicaMenu);
        }
        panelIngresoTurno.SetActive(false);
        panelEscritorioTurno.SetActive(false);
        panelInstrucciones.SetActive(false);
        panelOpciones.SetActive(false);
        panelMenuPrincipal.SetActive(true);
    }

    public void BotonSalir()
    {
        Debug.Log("Saliendo de NexoBank...");
        Application.Quit();
    }
}