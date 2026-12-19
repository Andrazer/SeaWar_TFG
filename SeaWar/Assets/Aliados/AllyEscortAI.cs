using UnityEngine;

[RequireComponent(typeof(ShipStats))]
public class AllyEscortAI : MonoBehaviour
{
    [Header("Referencias")]
    public Rigidbody rb;
    public Transform playerTarget;
    public CannonShooter cannonShooter;

    [Header("Espera y activación en zona")]
    [Tooltip("Si está activo, el aliado espera en su posición inicial hasta que el jugador se acerque.")]
    public bool waitUntilPlayerArrives = true;
    [Tooltip("Distancia al jugador (o al punto de espera) para activar el acompañamiento.")]
    public float activationRadius = 90f;
    [Tooltip("Opcional. Si se deja vacío, usa la posición inicial del aliado como punto de espera.")]
    public Transform waitAnchor;
    [Tooltip("Si es true, puede disparar a enemigos cercanos mientras espera; si es false, no hace nada hasta activarse.")]
    public bool shootWhileWaiting = false;
    public bool isEscortActive = false;

    [Header("Formación junto al usuario")]
    [Tooltip("Offset local respecto al jugador (ej: (-18, 0, -5) a la izquierda en paralelo)")]
    public Vector3 formationOffset = new Vector3(-18f, 0f, -5f);
    public float followSmoothTime = 0.35f;
    public float turnSpeed = 4.5f;
    public float maxFollowSpeed = 22f;

    [Header("Combate / Disparo")]
    public float aggroRange = 130f;
    public float aimAngleTolerance = 22f;
    public float targetRefreshInterval = 0.4f;
    public bool ignoreBossUntilEngaged = false;

    private ShipStats myStats;
    private Transform currentEnemy;
    private Vector3 waitPosition;
    private float nextRefreshTime;
    private Vector3 smoothVelocity;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (cannonShooter == null) cannonShooter = GetComponentInChildren<CannonShooter>();
        myStats = GetComponent<ShipStats>();

        waitPosition = waitAnchor != null ? waitAnchor.position : transform.position;
        isEscortActive = !waitUntilPlayerArrives;

        if (cannonShooter != null)
        {
            cannonShooter.requirePlayerInput = false;
            cannonShooter.useAmmoLimit = false;
        }
    }

    private void Start()
    {
        if (playerTarget == null)
            FindPlayer();
    }

    public void ActivateEscort()
    {
        isEscortActive = true;
    }

    public void ResetToWaitingZone(Transform newAnchor = null)
    {
        if (newAnchor != null)
        {
            waitAnchor = newAnchor;
            waitPosition = newAnchor.position;
        }
        isEscortActive = false;
        currentEnemy = null;
        smoothVelocity = Vector3.zero;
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

    private void Update()
    {
        if (myStats != null && myStats.currentHealth <= 0f) return;

        if (playerTarget == null)
            FindPlayer();

        if (!isEscortActive && playerTarget != null)
        {
            Vector3 anchor = waitAnchor != null ? waitAnchor.position : waitPosition;
            float distToAnchor = Vector3.Distance(
                new Vector3(playerTarget.position.x, 0f, playerTarget.position.z),
                new Vector3(anchor.x, 0f, anchor.z)
            );
            float distToAlly = Vector3.Distance(
                new Vector3(playerTarget.position.x, 0f, playerTarget.position.z),
                new Vector3(transform.position.x, 0f, transform.position.z)
            );

            if (distToAnchor <= activationRadius || distToAlly <= activationRadius)
            {
                isEscortActive = true;
            }
        }

        if (!isEscortActive && !shootWhileWaiting)
        {
            currentEnemy = null;
            return;
        }

        if (Time.time >= nextRefreshTime)
        {
            nextRefreshTime = Time.time + targetRefreshInterval;
            currentEnemy = FindNearestEnemy();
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

        // Modo espera: se queda quieto en su zona (solo dispara si shootWhileWaiting está activo)
        if (!isEscortActive)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (shootWhileWaiting && currentEnemy != null && cannonShooter != null)
            {
                Vector3 toEnemy = currentEnemy.position - transform.position;
                toEnemy.y = 0f;
                if (toEnemy.sqrMagnitude > 0.001f)
                {
                    Vector3 dir = toEnemy.normalized;
                    Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
                    rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime));

                    if (Vector3.Angle(transform.forward, dir) <= aimAngleTolerance)
                        cannonShooter.TryFire();
                }
            }
            return;
        }

        // 1. Posición en paralelo a tu lado (sin vueltas por inercia)
        Vector3 slotWorld = playerTarget.TransformPoint(formationOffset);
        slotWorld.y = transform.position.y;

        Vector3 nextPos = Vector3.SmoothDamp(
            transform.position,
            slotWorld,
            ref smoothVelocity,
            followSmoothTime,
            maxFollowSpeed,
            Time.fixedDeltaTime
        );
        rb.MovePosition(nextPos);

        // 2. Rotación: si hay enemigo cerca, lo encara; si no, copia tu rumbo
        bool hasEnemy = currentEnemy != null &&
                        Vector3.Distance(transform.position, currentEnemy.position) <= aggroRange;

        Vector3 lookDir = hasEnemy
            ? (currentEnemy.position - transform.position)
            : playerTarget.forward;
        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            Quaternion nextRot = Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextRot);
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // 3. Disparo al enemigo cuando lo tiene encarado
        if (hasEnemy && cannonShooter != null)
        {
            float angleToEnemy = Vector3.Angle(transform.forward, lookDir.normalized);
            if (angleToEnemy <= aimAngleTolerance)
            {
                cannonShooter.TryFire();
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        ShipStats[] allStats = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
        Transform best = null;
        float bestDist = aggroRange;

        for (int i = 0; i < allStats.Length; i++)
        {
            ShipStats s = allStats[i];
            if (s == null || s == myStats || s.isPlayer || s.currentHealth <= 0f)
                continue;
            if (s.GetComponent<AllyEscortAI>() != null)
                continue;
            if (ignoreBossUntilEngaged && s.GetComponent<BossCoverAI>() != null)
                continue;

            float d = Vector3.Distance(transform.position, s.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = s.transform;
            }
        }

        return best;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 anchor = waitAnchor != null ? waitAnchor.position : (Application.isPlaying ? waitPosition : transform.position);
        Gizmos.color = isEscortActive ? Color.green : Color.cyan;
        Gizmos.DrawWireSphere(anchor, activationRadius);
    }
}