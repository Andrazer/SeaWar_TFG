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

    [Header("Mejora de propulsión (Tienda)")]
    public float shopPropulsionMultiplier = 1f;
    [Tooltip("Opcional: cuánto afecta la mejora de propulsión al timón (0 = nada, 0.35 = suave).")]
    public float turnUpgradeInfluence = 0.25f;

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

    public void SetPropulsionMultiplier(float mult)
    {
        shopPropulsionMultiplier = Mathf.Max(0.2f, mult);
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

        float shopMult = ShopManager.Instance != null
            ? ShopManager.Instance.propulsionMultiplier
            : shopPropulsionMultiplier;

        // 1. Avance y retroceso afectado por daño y por mejora de propulsión
        float velocidadEfectiva = velocidad * multVelocidad * shopMult;
        float traslacion = moveVertical * velocidadEfectiva * Time.fixedDeltaTime;
        rb.AddRelativeForce(new Vector3(0f, 0f, traslacion), ForceMode.Force);

        // 2. Efecto timón en marcha
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float factorGiro = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 3f);

        float shopTurnMult = 1f + (shopMult - 1f) * turnUpgradeInfluence;
        float rotacionEfectiva = velocidadRotacion * multGiro * shopTurnMult;
        float rotacion = turnHorizontal * rotacionEfectiva * factorGiro;
        rb.AddRelativeTorque(new Vector3(0f, rotacion, 0f), ForceMode.Force);
    }
}