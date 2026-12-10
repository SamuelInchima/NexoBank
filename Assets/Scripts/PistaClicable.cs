using UnityEngine;

public class PistaClicable : MonoBehaviour
{
    public GameObject marcaVisual;
    public GestorTurnoEscritorio gestor;
    public string textoAnalisis;
    private bool yaEncontrada = false;

    public void AlHacerClicEnPista()
    {
        if (yaEncontrada) return;

        yaEncontrada = true;
        if (marcaVisual != null) marcaVisual.SetActive(true);
        if (gestor != null) gestor.RegistrarPistaEncontrada(textoAnalisis);
    }

    public void ReiniciarPista()
    {
        yaEncontrada = false;
        if (marcaVisual != null) marcaVisual.SetActive(false);
    }
}