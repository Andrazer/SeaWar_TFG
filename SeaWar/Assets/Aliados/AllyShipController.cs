using UnityEngine;

public class AllyShipController : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody rb;
    public Transform escortAnchor;
    [Tooltip("Opcional: fuerza un objetivo hostil concreto si se asigna")]
    public Transform overrideTarget;
    public CannonShooter cannonShooter;

    [Header("Detección y Zona")]
    public float enemySearchRadius = 400f;
    public float targetRefreshInterval = 0.5f;
    public float detectionRange = 400f;
    public float preferredDistance = 35f;
    public float stopBuffer = 8f;

    [Header("Navegación y Giro")]
    public float moveForce = 400f;
    public float maxSpeed = 10f;
    public float turnTorque = 1200f;
    public float maxAngularVelocity = 2f;

    [Header("Combate / Disparo")]
    public float fireRange = 160f;
    public float aimAngleTolerance = 25f;
    public bool canFire = true;

    [Header("Depuración")]
    public bool debugLogs = false;

    private ShipStats myStats;
    private Transform currentTarget;
    private bool currentTargetIsHostile;
    private float nextTargetRefreshTime;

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
        {
            rb.isKinematic = false;
            rb.WakeUp();
            rb.maxAngularVelocity = maxAngularVelocity;
        }

        if (cannonShooter != null)
        {
            cannonShooter.requirePlayerInput = false;
            cannonShooter.useAmmoLimit = false;
        }

        if (escortAnchor == null)
            FindPlayerAnchor();

        RefreshTarget(force: true);
    }

    private void FindPlayerAnchor()
    {
        ShipStats[] allStats = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
        for (int i = 0; i < allStats.Length; i++)
        {
            if (allStats[i] != null && allStats[i].isPlayer)
            {
                escortAnchor = allStats[i].transform;
                break;
            }
        }
    }

    private void RefreshTarget(bool force = false)
    {
        if (!force && Time.time < nextTargetRefreshTime) return;
        nextTargetRefreshTime = Time.time + targetRefreshInterval;

        if (overrideTarget != null)
        {
            currentTarget = overrideTarget;
            currentTargetIsHostile = true;
            return;
        }

        ShipStats[] allStats = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
        Transform bestEnemy = null;
        float bestDistSqr = enemySearchRadius * enemySearchRadius;

        for (int i = 0; i < allStats.Length; i++)
        {
            ShipStats stats = allStats[i];
            if (stats == null || !stats.isActiveAndEnabled) continue;
            if (stats.isPlayer) continue;
            if (stats.transform == transform || stats.transform.IsChildOf(transform)) continue;
            if (stats.GetComponentInParent<AllyShipController>() != null) continue;

            float distSqr = (stats.transform.position - transform.position).sqrMagnitude;
            if (distSqr <= bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestEnemy = stats.transform;
            }
        }

        if (bestEnemy != null)
        {
            currentTarget = bestEnemy;
            currentTargetIsHostile = true;
            if (debugLogs) Debug.Log($"{name}: objetivo enemigo -> {bestEnemy.name}");
        }
        else
        {
            currentTarget = escortAnchor;
            currentTargetIsHostile = false;
            if (debugLogs) Debug.Log($"{name}: sin enemigos en radio, ancla -> {(escortAnchor ? escortAnchor.name : "NULL")}");
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        RefreshTarget();

        if (currentTarget == null) return;

        Vector3 toTarget = currentTarget.position - transform.position;
        toTarget.y = 0f;

        float distance = toTarget.magnitude;
        if (distance > detectionRange || distance < 0.01f) return;

        Vector3 desiredDir = toTarget.normalized;

        // 1. Giro hacia el objetivo o punto de escolta
        float angleToTarget = Vector3.SignedAngle(transform.forward, desiredDir, Vector3.up);
        float turnInput = Mathf.Clamp(angleToTarget / 30f, -1f, 1f);
        rb.AddRelativeTorque(new Vector3(0f, turnInput * turnTorque, 0f), ForceMode.Force);

        // 2. Avance o retroceso suave según distancia preferida
        float forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);
        float moveInput = 0f;

        if (distance > preferredDistance + stopBuffer)
            moveInput = 1f;
        else if (distance < preferredDistance - stopBuffer)
            moveInput = -0.5f;

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            bool canMove = (moveInput > 0f && forwardSpeed < maxSpeed) ||
                           (moveInput < 0f && forwardSpeed > -maxSpeed * 0.5f);

            if (canMove)
                rb.AddRelativeForce(Vector3.forward * (moveInput * moveForce), ForceMode.Force);
        }

        // 3. Disparo solo contra enemigos a alcance y encarados
        if (canFire && currentTargetIsHostile && cannonShooter != null &&
            distance <= fireRange && Mathf.Abs(angleToTarget) <= aimAngleTolerance)
        {
            bool fired = cannonShooter.TryFire();
            if (debugLogs && !fired)
                Debug.Log($"{name}: TryFire() devolvió false (revisa Cannon Projectile Name, Cannon Fire Point o Projectile_Manager).");
        }
    }
}