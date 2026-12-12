using UnityEngine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.InputSystem;
public class ControladorSimulacro : MonoBehaviour
{
    [Header("Pantallas")]
    [SerializeField] GameObject panelInicio;
    [SerializeField] GameObject mensajeFinal;        // Tu objeto "mensaje final" del HUD
    [SerializeField] TextMeshProUGUI textoResumen;   // El TextMeshPro que muestra el resultado final

    [Header("HUD en partida")]
    [SerializeField] TextMeshProUGUI textoTiempo;
    [SerializeField] TextMeshProUGUI textoObjetivos;

    [Header("Jugador (arrastra sus scripts de movimiento/cámara)")]
    [SerializeField] MonoBehaviour[] scriptsJugador;

    [Header("Reglas y Puntaje")]
    [SerializeField] float tiempoLimite = 90f;
    [SerializeField] float tiempoIdeal = 45f;      // Si tardas más de esto, resta puntos por lentitud
    [SerializeField] TextMeshProUGUI textoPuntos;
    float tiempoTranscurrido;
    bool simulacroIniciado;
    bool simulacroTerminado;
    bool alarmaActivada;    
    bool zonaSeguraAlcanzada;

    // >>> AGREGADO: Contadores de personas rescatadas y puntos acumulados
    int personasRescatadas = 0;
    int totalPersonasEncerradas = 0;
    int puntosRescates = 0;
    // <<< FIN AGREGADO

    void Start()
    {
        // Arranca pausado en la pantalla de inicio
        Time.timeScale = 0f;
        ActivarControlesJugador(false);

        if (panelInicio != null) panelInicio.SetActive(true);
        if (mensajeFinal != null) mensajeFinal.SetActive(false);

        // >>> AGREGADO: Cuenta automáticamente cuántas personas empiezan encerradas en la escena
        PersonaEvacuando[] todasLasPersonas = FindObjectsByType<PersonaEvacuando>(FindObjectsSortMode.None);
        foreach (PersonaEvacuando p in todasLasPersonas)
        {
            if (p.NecesitaRescate())
            {
                totalPersonasEncerradas++;
            }
        }
        // <<< FIN AGREGADO

        ActualizarTextoObjetivos();
        ActualizarTextoPuntos();

        if (textoTiempo != null)
        {
            textoTiempo.text = $"Tiempo: {Mathf.CeilToInt(tiempoLimite)} s";
        }
    }

    void Update()
    {
        if (!simulacroIniciado)
        {
            bool enter = Keyboard.current != null
                ? Keyboard.current.enterKey.wasPressedThisFrame
                : Input.GetKeyDown(KeyCode.Return);

            if (enter)
            {
                IniciarSimulacro();
            }
            return;
        }

        if (simulacroTerminado)
        {
            bool teclaR = Keyboard.current != null
                ? Keyboard.current.rKey.wasPressedThisFrame
                : Input.GetKeyDown(KeyCode.R);

            if (teclaR)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (!alarmaActivada) return;

        tiempoTranscurrido += Time.deltaTime;
        float restante = Mathf.Max(0f, tiempoLimite - tiempoTranscurrido);

        if (textoTiempo != null)
        {
            textoTiempo.text = $"Tiempo: {Mathf.CeilToInt(restante)} s";
        }

        if (restante <= 0f)
        {
            TerminarSimulacro(false, "Se agotó el tiempo de evacuación.");
        }
        Keyboard teclado = Keyboard.current;
    if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
    {
        Application.Quit();
}
    }

    void IniciarSimulacro()
    {
        simulacroIniciado = true;
        Time.timeScale = 1f;
        ActivarControlesJugador(true);

        if (panelInicio != null) panelInicio.SetActive(false);
    }

    public void MarcarAlarmaActivada()
    {
        alarmaActivada = true;
        ActualizarTextoObjetivos();
    }

    // >>> AGREGADO: Método que llama cada persona al ser liberada con E
    public void RegistrarRescate(int puntosGanados)
    {
        personasRescatadas++;
        puntosRescates += puntosGanados;
        ActualizarTextoObjetivos();
        ActualizarTextoPuntos();
    }
    // <<< FIN AGREGADO
void ActualizarTextoPuntos()
    {
        if (textoPuntos != null)
        {
            textoPuntos.text = $"Puntos: {puntosRescates}";
        }
    }
    public void LlegarAZonaSegura()
    {
        if (simulacroTerminado || !simulacroIniciado || !alarmaActivada) return;

        zonaSeguraAlcanzada = true;
        ActualizarTextoObjetivos();
        TerminarSimulacro(true, "Llegaste a la zona segura.");
    }

    public void JugadorEliminado()
    {
        if (simulacroTerminado || !simulacroIniciado) return;
        TerminarSimulacro(false, "No lograste sobrevivir al incendio.");
    }

    void ActualizarTextoObjetivos()
    {
        if (textoObjetivos == null) return;

        string checkAlarma = alarmaActivada ? "[x]" : "[ ]";
        string checkSalida = zonaSeguraAlcanzada ? "[x]" : "[ ]";
        // >>> AGREGADO: Muestra progreso de rescates en el HUD
        string checkRescates = (totalPersonasEncerradas > 0 && personasRescatadas >= totalPersonasEncerradas) ? "[x]" : "[ ]";

        textoObjetivos.text =
            $"OBJETIVOS\n" +
            $"{checkAlarma} Activa la alarma\n" +
            $"{checkRescates} Rescata atrapados ({personasRescatadas}/{totalPersonasEncerradas})\n" +
            $"{checkSalida} Llega a la zona segura";
        // <<< FIN AGREGADO
    }

    void TerminarSimulacro(bool victoria, string motivo)
    {
        simulacroTerminado = true;
        Time.timeScale = 0f;
        ActivarControlesJugador(false);

        int objetivosCumplidos = (alarmaActivada ? 1 : 0) + (zonaSeguraAlcanzada ? 1 : 0);
        // >>> AGREGADO: Suma los puntos de rescates al puntaje base
        int puntaje = (victoria ? 100 : 0) + puntosRescates;
        string notaPenalizacion = "";
        string notaRescates = personasRescatadas > 0
            ? $"\n<color=#6BFF8E>+{puntosRescates} Personas rescatadas ({personasRescatadas}/{totalPersonasEncerradas})</color>"
            : "";
        // <<< FIN AGREGADO

        if (victoria && tiempoTranscurrido > tiempoIdeal)
        {
            puntaje -= 10;
            notaPenalizacion = "\n<color=#FF6B6B>-10 Evacuación lenta</color>";
        }

        string titulo = victoria
            ? "<size=150%><color=#6BFF8E><b>EVACUACIÓN EXITOSA</b></color></size>"
            : "<size=150%><color=#FF5C5C><b>EVACUACIÓN FALLIDA</b></color></size>";

        if (textoResumen != null)
        {
            textoResumen.text =
                $"{titulo}\n\n" +
                $"{motivo}\n\n" +
                $"Tiempo: {tiempoTranscurrido:F1} s\n" +
                $"Objetivos: {objetivosCumplidos} de 2\n" +
                $"Puntaje: {puntaje}" +
                $"{notaRescates}" +
                $"{notaPenalizacion}\n\n" +
                $"Pulsa R para reiniciar";
        }

        if (mensajeFinal != null) mensajeFinal.SetActive(true);
    }

    void ActivarControlesJugador(bool estado)
    {
        if (scriptsJugador == null) return;
        foreach (var script in scriptsJugador)
        {
            if (script != null) script.enabled = estado;
        }
    }
}