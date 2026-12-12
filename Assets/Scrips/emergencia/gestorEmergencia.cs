using System;
using UnityEngine;
using UnityEngine.Events;

public class GestorEmergencia : MonoBehaviour
{
    [SerializeField] bool iniciarAutomaticamente = false;
    [SerializeField] float segundosAntesDeEmpezar = 5f;
    [SerializeField] UnityEvent alIniciarEmergencia;

    void Start()
    {
        if (iniciarAutomaticamente)
        {
            Invoke(nameof(IniciarEmergencia), segundosAntesDeEmpezar);
        }
    }

    public void IniciarEmergencia()
    {
        Debug.Log("!Empezo la emergencia!");
        alIniciarEmergencia.Invoke();
    }
}