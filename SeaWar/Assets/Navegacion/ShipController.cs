using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 500f;
    public float velocidadRotacion = 15f;
    public float maxAngularVelocity = 2f;

    void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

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

        // 1. Avance y retroceso
        float traslacion = moveVertical * velocidad * Time.fixedDeltaTime;
        rb.AddRelativeForce(new Vector3(0f, 0f, traslacion), ForceMode.Force);

        // 2. Efecto timón en marcha
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float factorGiro = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 3f);

        float rotacion = turnHorizontal * velocidadRotacion * factorGiro;
        rb.AddRelativeTorque(new Vector3(0f, rotacion, 0f), ForceMode.Force);
    }
}