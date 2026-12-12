using UnityEngine;

public class PuertaDoble : MonoBehaviour
{
    [Header("Bisagras")]
    public Transform bisagraIzquierda;
    public Transform bisagraDerecha;

    [Header("Configuración de Giro")]
    public bool bloqueada = false;
    public float anguloIzquierda = 90f;
    public float anguloDerecha = -90f;
    public float velocidadGiro = 240f;

    private bool abierta = false;
    private Quaternion cerradaIzq, abiertaIzq;
    private Quaternion cerradaDer, abiertaDer;

    void Start()
    {
        if (bisagraIzquierda != null)
        {
            cerradaIzq = bisagraIzquierda.localRotation;
            abiertaIzq = cerradaIzq * Quaternion.Euler(0f, anguloIzquierda, 0f);
        }

        if (bisagraDerecha != null)
        {
            cerradaDer = bisagraDerecha.localRotation;
            abiertaDer = cerradaDer * Quaternion.Euler(0f, anguloDerecha, 0f);
        }
    }

    void Update()
    {
        if (bisagraIzquierda != null)
        {
            Quaternion objIzq = abierta ? abiertaIzq : cerradaIzq;
            bisagraIzquierda.localRotation = Quaternion.RotateTowards(
                bisagraIzquierda.localRotation, objIzq, velocidadGiro * Time.deltaTime);
        }

        if (bisagraDerecha != null)
        {
            Quaternion objDer = abierta ? abiertaDer : cerradaDer;
            bisagraDerecha.localRotation = Quaternion.RotateTowards(
                bisagraDerecha.localRotation, objDer, velocidadGiro * Time.deltaTime);
        }
    }

    public void AlternarPuerta()
    {
        if (bloqueada) return;
        abierta = !abierta;
        foreach (UnityEngine.AI.NavMeshObstacle obs in GetComponentsInChildren<UnityEngine.AI.NavMeshObstacle>())
{
        obs.enabled = !abierta; // Si está abierta, apaga el obstáculo; si se cierra, lo vuelve a encender
}
    }
    

    public void Desbloquear()
    {
        bloqueada = false;
    }
    public string ObtenerTextoAccion()
    {
        if (bloqueada) return "Puerta bloqueada";
        return abierta ? "Presione [E] para cerrar" : "Presione [E] para abrir";
    }
}