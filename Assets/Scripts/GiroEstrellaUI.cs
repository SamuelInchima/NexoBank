using UnityEngine;

public class GiroEstrellaUI : MonoBehaviour
{
    [Header("Configuración del Giro")]
    public float velocidadGiro = 90f;
    public bool giroEstiloMoneda = false;

    void OnEnable()
    {
        transform.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (giroEstiloMoneda)
        {
            transform.Rotate(0f, velocidadGiro * Time.deltaTime, 0f);
        }
        else
        {
            transform.Rotate(0f, 0f, -velocidadGiro * Time.deltaTime);
        }
    }
}