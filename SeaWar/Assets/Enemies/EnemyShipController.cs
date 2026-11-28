using UnityEngine;

public class EnemyShipController : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody rb;
    public Transform playerTarget;
    public CannonShooter cannonShooter;

    [Header("Navegación y Giro")]
    public float moveForce = 400f;
    public float maxSpeed = 10f;
    public float turnTorque = 1200f;
    public float maxAngularVelocity = 2f;

    [Header("Distancias y Detección")]
    public float detectionRange = 180f;
    public float preferredDistance = 55f;
    public float stopBuffer = 8f;

    [Header("Combate / Disparo")]
    public float fireRange = 95f;
    public float aimAngleTolerance = 18f;

    private ShipStats myStats;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (cannonShooter == null)
            cannonShooter = GetComponentInChildren<CannonShooter>();

        myStats = GetComponent<ShipStats>();
    }

    private void Start()
    {
        if (rb != null)
            rb.maxAngularVelocity = maxAngularVelocity;

        if (playerTarget == null)
            FindPlayer();
    }

    private void FindPlayer()
    {
        ShipStats[] allStats = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
        for (int i = 0; i < allStats.Length; i++)
        {
            if (allStats[i] != null && allStats[i].isPlayer)
            {
                playerTarget = allStats[i].transform;
                break;
            }
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;
        if (myStats != null && myStats.currentHealth <= 0f) return;

        if (playerTarget == null)
        {
            FindPlayer();
            return;
        }

        Vector3 toPlayer = playerTarget.position - transform.position;
        toPlayer.y = 0f;

        float distance = toPlayer.magnitude;
        if (distance > detectionRange || distance < 0.01f) return;

        Vector3 desiredDir = toPlayer.normalized;

        // 1. Giro hacia el jugador en el plano horizontal (eje Y)
        float angleToTarget = Vector3.SignedAngle(transform.forward, desiredDir, Vector3.up);
        float turnInput = Mathf.Clamp(angleToTarget / 30f, -1f, 1f);
        rb.AddRelativeTorque(new Vector3(0f, turnInput * turnTorque, 0f), ForceMode.Force);

        // 2. Avance o retroceso suave según distancia preferida
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float moveInput = 0f;

        if (distance > preferredDistance + stopBuffer)
        {
            moveInput = 1f;
        }
        else if (distance < preferredDistance - stopBuffer)
        {
            moveInput = -0.5f;
        }

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            bool canMove = (moveInput > 0f && forwardSpeed < maxSpeed) ||
                           (moveInput < 0f && forwardSpeed > -maxSpeed * 0.5f);

            if (canMove)
            {
                rb.AddRelativeForce(Vector3.forward * (moveInput * moveForce), ForceMode.Force);
            }
        }

        // 3. Disparo cuando el jugador está a alcance y el barco está encarado
        if (cannonShooter != null && distance <= fireRange && Mathf.Abs(angleToTarget) <= aimAngleTolerance)
        {
            cannonShooter.TryFire();
        }
    }
}