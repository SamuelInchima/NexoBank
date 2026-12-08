using UnityEngine;

public class RespiracionClienteUI : MonoBehaviour
{
    public float velocidad = 2.5f;
    public float intensidad = 0.025f;
    private Vector3 escalaBase;

    void Start()
    {
        escalaBase = transform.localScale;
    }

    void Update()
    {
        float pulso = 1f + Mathf.Sin(Time.time * velocidad) * intensidad;
        transform.localScale = new Vector3(escalaBase.x, escalaBase.y * pulso, escalaBase.z);
    }
}