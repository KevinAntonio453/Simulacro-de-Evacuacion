using UnityEngine;

public class ZonaSegura : MonoBehaviour
{
    [SerializeField] ControladorSimulacro controlador;

    void OnTriggerEnter(Collider otro)
    {
        VerificarJugador(otro);
    }

    void OnTriggerStay(Collider otro)
    {
        VerificarJugador(otro);
    }

    void VerificarJugador(Collider otro)
    {
        if (otro.GetComponentInParent<SaludJugador>() != null || otro.CompareTag("Player"))
        {
            if (controlador != null)
            {
                controlador.LlegarAZonaSegura();
            }
        }
    }
}