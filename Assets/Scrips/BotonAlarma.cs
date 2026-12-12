using UnityEngine;
using UnityEngine.Events;

public class BotonAlarma : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] UnityEvent alActivarAlarma;
    bool activada = false;

    public string ObtenerTextoAccion()
    {
        return activada ? "" : "Pulsa [E] para activar la alarma";
    }

    public void Interactuar()
    {
        if (activada) return;
        activada = true;
        alActivarAlarma?.Invoke();
    }
}