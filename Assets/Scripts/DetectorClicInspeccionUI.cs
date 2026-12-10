using UnityEngine;
using UnityEngine.EventSystems;

public class DetectorClicInspeccionUI : MonoBehaviour, IPointerClickHandler
{
    public GestorTurnoEscritorio gestor;
    [Range(2f, 30f)] public float umbralArrastrePixeles = 8f;

    void Awake()
    {
        if (gestor == null)
            gestor = Object.FindFirstObjectByType<GestorTurnoEscritorio>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData == null) return;
        if (eventData.button != PointerEventData.InputButton.Left) return;
        if (eventData.dragging) return;
        if (Vector2.Distance(eventData.pressPosition, eventData.position) > umbralArrastrePixeles) return;

        if (gestor == null)
            gestor = Object.FindFirstObjectByType<GestorTurnoEscritorio>();

        if (gestor != null)
            gestor.RegistrarIntentoFallidoInspeccion(eventData.position);
    }
}
