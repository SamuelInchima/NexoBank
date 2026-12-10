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
    public GestorSupervisor scriptSupervisor;
    public GestorPadronColaboradores scriptPadron;

    void Start()
    {
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
        if (panelIngresoTurno != null) panelIngresoTurno.SetActive(false);
        if (panelEscritorioTurno != null) panelEscritorioTurno.SetActive(false);
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if (panelOpciones != null) panelOpciones.SetActive(false);
        if (scriptSupervisor != null) scriptSupervisor.BotonCerrarPanelesSupervisor();

        if (inputNombreColaborador != null)
            inputNombreColaborador.onEndEdit.AddListener(ActualizarVistaPreviaCodigo);

        if (textoAvisoNombre != null) textoAvisoNombre.text = "";
    }

    void OnDestroy()
    {
        if (inputNombreColaborador != null)
            inputNombreColaborador.onEndEdit.RemoveListener(ActualizarVistaPreviaCodigo);
    }

    private void ActualizarVistaPreviaCodigo(string valor)
    {
        if (scriptPadron == null || textoAvisoNombre == null) return;
        if (string.IsNullOrWhiteSpace(valor))
        {
            textoAvisoNombre.text = scriptPadron.ObtenerMensajeEstadoInicial();
            return;
        }
        scriptPadron.ValidarCodigo(valor, out _, out string mensaje);
        textoAvisoNombre.text = mensaje;
    }

    public void BotonJugar()
    {
        if (scriptAudio != null) scriptAudio.ReproducirClic();
        if (textoAvisoNombre != null)
            textoAvisoNombre.text = (scriptPadron != null) ? scriptPadron.ObtenerMensajeEstadoInicial() : "";
        panelMenuPrincipal.SetActive(false);
        panelIngresoTurno.SetActive(true);
    }

    public void BotonIniciarTurno()
    {
        string codigoIngresado = (inputNombreColaborador != null) ? inputNombreColaborador.text : "";

        if (scriptPadron != null)
        {
            if (!scriptPadron.IniciarSesionColaborador(codigoIngresado, out string mensajeValidacion))
            {
                if (scriptAudio != null) scriptAudio.ReproducirError();
                if (textoAvisoNombre != null) textoAvisoNombre.text = mensajeValidacion;
                return;
            }
            if (textoAvisoNombre != null) textoAvisoNombre.text = mensajeValidacion;
        }
        else if (inputNombreColaborador != null && string.IsNullOrWhiteSpace(codigoIngresado))
        {
            if (scriptAudio != null) scriptAudio.ReproducirError();
            if (textoAvisoNombre != null)
                textoAvisoNombre.text = "Digita tu nombre o código de colaborador para iniciar.";
            return;
        }
        else if (textoAvisoNombre != null)
        {
            textoAvisoNombre.text = "";
        }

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

    public void BotonVolverMenu()
    {
        if (scriptAudio != null)
        {
            scriptAudio.ReproducirClic();
            scriptAudio.CambiarMusica(scriptAudio.musicaMenu);
        }
        if (panelIngresoTurno != null) panelIngresoTurno.SetActive(false);
        if (panelEscritorioTurno != null) panelEscritorioTurno.SetActive(false);
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if (panelOpciones != null) panelOpciones.SetActive(false);
        if (scriptSupervisor != null) scriptSupervisor.BotonCerrarPanelesSupervisor();
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
    }

    public void BotonSalir()
    {
        Debug.Log("Saliendo de NexoBank...");
        Application.Quit();
    }
}