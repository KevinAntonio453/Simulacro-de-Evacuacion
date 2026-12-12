using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class ControladorfirstPerson : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Transform camara;
    [SerializeField] InputActionReference accionMover;
    [SerializeField] InputActionReference accionMirar;
    [SerializeField] InputActionReference accionCorrer;
    [SerializeField] InputActionReference accionSaltar;

    [Header("Velocidades y Salto")]
    [SerializeField] float velocidadCaminar = 3.2f;
    [SerializeField] float velocidadCorrer = 5.4f;
    [SerializeField] float alturaSalto = 1.2f;
    [SerializeField] float gravedad = -20f;

    [Header("Mirada")]
    [SerializeField] float sensibilidad = 0.12f;
    [SerializeField] float limiteVertical = 85f;

    CharacterController controlador;
    float velocidadVertical;
    float giroVertical;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();

        if (camara != null)
        {
            camara.localPosition = new Vector3(0f, camara.localPosition.y, 0f);
            Camera cam = camara.GetComponent<Camera>();
            if (cam != null)
            {
                cam.nearClipPlane = 0.05f;
            }
        }
    }

    void OnEnable()
    {
        if (accionCorrer != null) accionCorrer.action.Enable();
        if (accionMirar != null) accionMirar.action.Enable();
        if (accionMover != null) accionMover.action.Enable();
        if (accionSaltar != null) accionSaltar.action.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        if (accionCorrer != null) accionCorrer.action.Disable();
        if (accionMirar != null) accionMirar.action.Disable();
        if (accionMover != null) accionMover.action.Disable();
        if (accionSaltar != null) accionSaltar.action.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        Mirar();
        Mover();
    }

    void Mirar()
    {
        Vector2 raton = accionMirar.action.ReadValue<Vector2>() * sensibilidad;

        transform.Rotate(0f, raton.x, 0f);
        giroVertical = Mathf.Clamp(giroVertical - raton.y, -limiteVertical, limiteVertical);

        camara.localRotation = Quaternion.Euler(giroVertical, 0f, 0f);
    }

    void Mover()
    {
        Vector2 entrada = accionMover.action.ReadValue<Vector2>();
        float velocidad = (accionCorrer != null && accionCorrer.action.IsPressed()) ? velocidadCorrer : velocidadCaminar;

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;
        Vector3 movimiento = Vector3.ClampMagnitude(direccion, 1f) * velocidad;

        if (controlador.isGrounded && velocidadVertical < 0f)
        {
            velocidadVertical = -2f;
        }

        bool pulsoSalto = (accionSaltar != null && accionSaltar.action.WasPressedThisFrame())
                          || (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame);

        if (controlador.isGrounded && pulsoSalto)
        {
            Saltar();
        }

        velocidadVertical += gravedad * Time.deltaTime;
        movimiento.y = velocidadVertical;

        controlador.Move(movimiento * Time.deltaTime);
    }

    void Saltar()
    {
        velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
    }

    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
        velocidadVertical = 0f;
    }
}