using UnityEngine;
using UnityEngine.EventSystems;

public class CuadroSeleccionWindowsUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Rectángulo Azul de Selección")]
    public RectTransform cuadroVisual;

    private RectTransform areaFondo;
    private Vector2 puntoInicio;
    private bool seleccionando = false;

    void Awake()
    {
        areaFondo = GetComponent<RectTransform>();

        if (cuadroVisual != null)
        {
            cuadroVisual.anchorMin = new Vector2(0.5f, 0.5f);
            cuadroVisual.anchorMax = new Vector2(0.5f, 0.5f);
            cuadroVisual.pivot = new Vector2(0.5f, 0.5f);
            cuadroVisual.gameObject.SetActive(false);
        }
    }

    void OnDisable()
    {
        seleccionando = false;
        if (cuadroVisual != null)
            cuadroVisual.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || cuadroVisual == null) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(areaFondo, eventData.position, eventData.pressEventCamera, out puntoInicio);

        seleccionando = true;
        cuadroVisual.gameObject.SetActive(true);
        cuadroVisual.SetAsLastSibling();
        cuadroVisual.localPosition = new Vector3(puntoInicio.x, puntoInicio.y, 0f);
        cuadroVisual.sizeDelta = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!seleccionando || cuadroVisual == null) return;

        Vector2 puntoActual;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(areaFondo, eventData.position, eventData.pressEventCamera, out puntoActual);

        float ancho = Mathf.Abs(puntoActual.x - puntoInicio.x);
        float alto = Mathf.Abs(puntoActual.y - puntoInicio.y);

        cuadroVisual.sizeDelta = new Vector2(ancho, alto);
        cuadroVisual.localPosition = new Vector3((puntoInicio.x + puntoActual.x) * 0.5f, (puntoInicio.y + puntoActual.y) * 0.5f, 0f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        seleccionando = false;
        if (cuadroVisual != null)
            cuadroVisual.gameObject.SetActive(false);
    }
}