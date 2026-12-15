using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ShipController : MonoBehaviour
{
    public Rigidbody rb;
    public ShipStats shipStats;

    public float velocidad = 500f;
    public float velocidadRotacion = 15f;
    public float maxAngularVelocity = 2f;

    void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if (shipStats == null)
        {
            shipStats = GetComponent<ShipStats>();
        }
    }

    void Start()
    {
        rb.maxAngularVelocity = maxAngularVelocity;
    }

    void FixedUpdate()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null) return;

        float moveVertical = 0f;
        float turnHorizontal = 0f;

        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) moveVertical = 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) moveVertical = -1f;

        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) turnHorizontal = -1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) turnHorizontal = 1f;

        float multVelocidad = shipStats != null ? shipStats.CurrentSpeedMultiplier : 1f;
        float multGiro = shipStats != null ? shipStats.CurrentTurnMultiplier : 1f;

        // 1. Avance y retroceso afectado por la propulsión
        float velocidadEfectiva = velocidad * multVelocidad;
        float traslacion = moveVertical * velocidadEfectiva * Time.fixedDeltaTime;
        rb.AddRelativeForce(new Vector3(0f, 0f, traslacion), ForceMode.Force);

        // 2. Efecto timón en marcha afectado por la propulsión
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float factorGiro = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 3f);

        float rotacionEfectiva = velocidadRotacion * multGiro;
        float rotacion = turnHorizontal * rotacionEfectiva * factorGiro;
        rb.AddRelativeTorque(new Vector3(0f, rotacion, 0f), ForceMode.Force);
    }
}