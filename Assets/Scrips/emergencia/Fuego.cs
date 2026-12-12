// >>> AGREGADO: Librerías necesarias para eventos, corrutinas y NavMesh
using System;
using System.Collections;
using UnityEngine.AI;
// <<< FIN AGREGADO
using UnityEngine;
 
// Un foco de fuego. Está apagado hasta que empieza la emergencia.
// Encendido, quema al jugador que entra en su zona.
public class Fuego : MonoBehaviour
{
    // >>> AGREGADO: Evento global para avisar a todos los fuegos al sonar la alarma
    public static event Action OnEmergenciaGlobal;
    // <<< FIN AGREGADO

    [Header("Partes del fuego")]
    [SerializeField] ParticleSystem llamas;
    [SerializeField] ParticleSystem humo;
    [SerializeField] Light luz;
    [SerializeField] AudioSource sonido;

    // >>> AGREGADO: Componentes de bloqueo de paso y configuración de retraso/crecimiento
    [Header("Bloqueo de paso")]
    [SerializeField] NavMeshObstacle obstaculoNPC; // Bloquea el camino a los NPCs
    [SerializeField] Collider bloqueadorJugador;   // Opcional: Collider SIN Is Trigger para frenar al jugador

    [Header("Temporizador y Crecimiento")]
    [SerializeField] float retrasoSegundos = 0f;
    [SerializeField] float duracionCrecimiento = 3.5f;
    [SerializeField] Vector3 escalaFinal = new Vector3(1.5f, 1.5f, 1.5f);
    // <<< FIN AGREGADO
 
    [Header("Luz")]
    [SerializeField] float intensidadLuz = 3f;
    [SerializeField] float velocidadParpadeo = 8f;
 
    // >>> AGREGADO: Control para no iniciar la corrutina dos veces
    bool iniciado;
    // <<< FIN AGREGADO
    bool encendido;
    SaludJugador jugadorDentro;   // el jugador, mientras esté dentro de la zona del fuego
 
    void Awake()
    {
        luz.enabled = false;

        // >>> AGREGADO: Mantiene el paso libre mientras el fuego aún no brota
        if (obstaculoNPC != null)
        {
            obstaculoNPC.carving = true;
            obstaculoNPC.enabled = false;
        }
        if (bloqueadorJugador != null)
        {
            bloqueadorJugador.enabled = false;
        }
        // <<< FIN AGREGADO
    }

    // >>> AGREGADO: Suscripción al aviso global de emergencia
    void OnEnable()
    {
        OnEmergenciaGlobal += IniciarConRetraso;
    }

    void OnDisable()
    {
        OnEmergenciaGlobal -= IniciarConRetraso;
    }
    // <<< FIN AGREGADO
 
    // La llama el evento "Al Iniciar Emergencia" del GestorEmergencia.
    public void Encender()
    {
        // >>> AGREGADO: En lugar de encenderse al instante, avisa a todos los focos para que cuenten su retraso
        OnEmergenciaGlobal?.Invoke();
        // <<< FIN AGREGADO
    }

    // >>> AGREGADO: Arranca la espera individual y el encendido con bloqueo de paso
    void IniciarConRetraso()
    {
        if (iniciado) return;
        iniciado = true;
        StartCoroutine(RutinaEncendido());
    }

    IEnumerator RutinaEncendido()
    {
        if (retrasoSegundos > 0f)
        {
            yield return new WaitForSeconds(retrasoSegundos);
        }

        encendido = true;
        transform.localScale = Vector3.one * 0.2f;

        llamas.Play();
        humo.Play();
        luz.enabled = true;
        sonido.Play();

        // Activa los bloqueos de paso ahora que el fuego ya está encendido
        if (obstaculoNPC != null) obstaculoNPC.enabled = true;
        if (bloqueadorJugador != null) bloqueadorJugador.enabled = true;

        // Crece gradualmente y se queda encendido hasta el final
        float t = 0f;
        Vector3 escalaInicial = transform.localScale;
        while (t < duracionCrecimiento)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, t / duracionCrecimiento);
            yield return null;
        }
        transform.localScale = escalaFinal;
    }
    // <<< FIN AGREGADO
 
    void Update()
    {
        if (!encendido)
        {
            return;
        }
 
        // PerlinNoise da números entre 0 y 1 que cambian suave: la luz titila como una llama.
        float ruido = Mathf.PerlinNoise(Time.time * velocidadParpadeo, 0f);
        luz.intensity = intensidadLuz * (0.6f + 0.4f * ruido);
 
        // Mientras el jugador siga dentro, lo mantiene en llamas.
        if (jugadorDentro != null)
        {
            jugadorDentro.Prender();
        }
    }
 
    // Unity llama a estas dos funciones cuando algo entra o sale del Box Collider con Is Trigger.
    void OnTriggerEnter(Collider otro)
    {
        SaludJugador salud = otro.GetComponent<SaludJugador>();
        if (salud != null)
        {
            jugadorDentro = salud;
        }
    }
 
    void OnTriggerExit(Collider otro)
    {
        if (otro.GetComponent<SaludJugador>() != null)
        {
            jugadorDentro = null;
        }
    }
}