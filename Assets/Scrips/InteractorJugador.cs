using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class InteractorJugador : MonoBehaviour
{
    public Camera camaraJugador;
    public float distanciaInteraccion = 3f;
    public LayerMask capasDetectables;

    [Header("UI")]
    public TextMeshProUGUI textoInteraccion; // Arrastra el TextMeshPro del Canvas

    void Update()
    {
        Ray rayo = new Ray(camaraJugador.transform.position, camaraJugador.transform.forward);

        if (Physics.Raycast(rayo, out RaycastHit golpe, distanciaInteraccion, capasDetectables))
        {
            bool presionoE = Keyboard.current != null
                ? Keyboard.current.eKey.wasPressedThisFrame
                : Input.GetKeyDown(KeyCode.E);

            // 1. Revisar si miramos a una persona encerrada
            PersonaEvacuando persona = golpe.collider.GetComponentInParent<PersonaEvacuando>();
            if (persona != null && persona.NecesitaRescate())
            {
                if (textoInteraccion != null)
                {
                    textoInteraccion.text = persona.ObtenerTextoAccion();
                    textoInteraccion.gameObject.SetActive(true);
                }

                if (presionoE)
                {
                    persona.Rescatar();
                }
                return;
            }

            // 2. Revisar si miramos una puerta doble
            PuertaDoble puerta = golpe.collider.GetComponentInParent<PuertaDoble>();
            if (puerta != null)
            {
                if (textoInteraccion != null)
                {
                    textoInteraccion.text = puerta.ObtenerTextoAccion();
                    textoInteraccion.gameObject.SetActive(true);
                }

                if (presionoE)
                {
                    puerta.AlternarPuerta();
                }
                return;
            }

            // 3. Revisar si miramos el botón de alarma
            BotonAlarma botonAlarma = golpe.collider.GetComponentInParent<BotonAlarma>();
            if (botonAlarma != null)
            {
                string textoBoton = botonAlarma.ObtenerTextoAccion();
                if (!string.IsNullOrEmpty(textoBoton))
                {
                    if (textoInteraccion != null)
                    {
                        textoInteraccion.text = textoBoton;
                        textoInteraccion.gameObject.SetActive(true);
                    }

                    if (presionoE)
                    {
                        botonAlarma.Interactuar();
                    }
                    return;
                }
            }
        }

        if (textoInteraccion != null && textoInteraccion.gameObject.activeSelf)
        {
            textoInteraccion.gameObject.SetActive(false);
        }
    }
}