//using Unity.VisualScripting;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class PersonaEvacuando : MonoBehaviour
{
    [SerializeField] Transform puntoEncuentro;
    [SerializeField] Transform cuerpo;
    [SerializeField] float alturaRebote = 0.12f;
    [SerializeField] float pasosPorSegundo = 3f;
    [Header("Rescate")]
    [SerializeField] bool estaEncerrada = false;
    [SerializeField] string textoInteraccion = "Presiona E para liberar";
    [SerializeField] int puntosPorRescate = 25;
    [SerializeField] string nombreEtiqueta = "";
    [SerializeField] bool mostrarEtiquetaSiempre = false;
    [SerializeField] TextMeshPro textoPuntosCabeza;

    bool emergenciaActiva = false;

    NavMeshAgent agente;
    Vector3 positionCuerpo;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        positionCuerpo = cuerpo.localPosition;
        if (estaEncerrada)
        {
            agente.isStopped = true;
        }

        ActualizarEtiquetaCabeza();
    }

    void OnValidate()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall -= ActualizarEnEditor;
        UnityEditor.EditorApplication.delayCall += ActualizarEnEditor;
#endif
    }

#if UNITY_EDITOR
    void ActualizarEnEditor()
    {
        if (this == null) return;
        ActualizarEtiquetaCabeza();
    }
#endif

    void ActualizarEtiquetaCabeza()
    {
        if (textoPuntosCabeza == null) return;

        bool visible = estaEncerrada || (mostrarEtiquetaSiempre && !string.IsNullOrWhiteSpace(nombreEtiqueta));
        textoPuntosCabeza.gameObject.SetActive(visible);
        if (!visible) return;

        if (estaEncerrada)
        {
            textoPuntosCabeza.text = string.IsNullOrWhiteSpace(nombreEtiqueta)
                ? $"+{puntosPorRescate} pts"
                : $"{nombreEtiqueta}\n+{puntosPorRescate} pts";
        }
        else
        {
            textoPuntosCabeza.text = nombreEtiqueta;
        }

        Color c = textoPuntosCabeza.color;
        c.a = 1f;
        textoPuntosCabeza.color = c;
    }

    public void Evacuar()
    {
        agente.SetDestination(puntoEncuentro.position);
        emergenciaActiva = true;
        if (estaEncerrada)
        {
            return;
        }
        agente.isStopped = false;
    }
    public void Rescatar()
    {
        if (!estaEncerrada) return;

        estaEncerrada = false;
        ControladorSimulacro controlador = FindFirstObjectByType<ControladorSimulacro>();
        if (controlador != null)
        {
            controlador.RegistrarRescate(puntosPorRescate);
        }
        if (textoPuntosCabeza != null)
        {
            StartCoroutine(AnimarPuntosRescate());
        }
        if (emergenciaActiva)
        {
            agente.ResetPath();
            Evacuar();
        }
    }

    IEnumerator AnimarPuntosRescate()
    {
        textoPuntosCabeza.gameObject.SetActive(true);
        textoPuntosCabeza.text = $"+{puntosPorRescate} pts";

        Vector3 posInicial = textoPuntosCabeza.transform.localPosition;
        Color colorInicial = textoPuntosCabeza.color;
        float duracion = 1.2f;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            textoPuntosCabeza.transform.localPosition = posInicial + Vector3.up * (0.8f * t);
            colorInicial.a = 1f - t;
            textoPuntosCabeza.color = colorInicial;
            yield return null;
        }

        textoPuntosCabeza.gameObject.SetActive(false);
    }

    public bool NecesitaRescate()
    {
        return estaEncerrada;
    }

    public string ObtenerTextoAccion()
    {
        return estaEncerrada ? textoInteraccion : "";
    }

    void Update()
    {
        float rapidez = agente.velocity.magnitude / agente.speed;
        float rebote = Mathf.Abs(Mathf.Sin(Time.time * pasosPorSegundo * Mathf.PI)) * alturaRebote * rapidez;      
        cuerpo.localPosition = positionCuerpo + Vector3.up * rebote;
    }

    void LateUpdate()
    {
        if (textoPuntosCabeza != null && textoPuntosCabeza.gameObject.activeInHierarchy && Camera.main != null)
        {
            textoPuntosCabeza.transform.rotation = Camera.main.transform.rotation;
        }
    }
}
