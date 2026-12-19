using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ShipStats))]
public class BossCoverAI : MonoBehaviour
{
    public enum BossState
    {
        Flee,
        TakeCover,
        HoldSafe
    }

    [Header("Referencias")]
    public Rigidbody rb;
    public Transform playerTarget;
    public CannonShooter cannonShooter;
    [Tooltip("Opcional. Si lo dejas vacío, detecta automáticamente los barcos enemigos vivos.")]
    public List<ShipStats> escortShips = new List<ShipStats>();
    public float escortSearchRadius = 250f;

    [Header("Movimiento (sin inercia loca)")]
    public float moveSpeed = 12f;
    public float fleeSpeedMultiplier = 1.35f;
    public float moveSmoothTime = 0.45f;
    public float turnSpeed = 3.8f;

    [Header("Huida y cobertura")]
    [Tooltip("Si no hay escoltas, huye hasta alejarse al menos esta distancia del jugador.")]
    public float safeDistanceFromPlayer = 120f;
    [Tooltip("Si el jugador se acerca más que esto al propio jefe, rompe cobertura y huye.")]
    public float panicFleeDistance = 28f;
    [Tooltip("Metros que se coloca detrás del barco enemigo respecto al jugador.")]
    public float coverOffsetBehindEscort = 22f;
    public float decisionInterval = 0.25f;

    [Header("Combate / Disparo")]
    public float fireRange = 140f;
    public float aimAngleTolerance = 25f;
    public bool shootWhileFleeing = false;

    [Header("Depuración")]
    public BossState currentState = BossState.Flee;

    private ShipStats myStats;
    private Vector3 desiredPoint;
    private Vector3 smoothVelocity;
    private float nextDecisionTime;
    private Transform activeEscort;

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody>();
        if (cannonShooter == null) cannonShooter = GetComponentInChildren<CannonShooter>();
        myStats = GetComponent<ShipStats>();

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

        desiredPoint = transform.position;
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

        if (Time.time >= nextDecisionTime)
        {
            nextDecisionTime = Time.time + decisionInterval;
            UpdateTacticalDecision();
        }

        Vector3 toDesired = desiredPoint - transform.position;
        toDesired.y = 0f;
        float distToDesired = toDesired.magnitude;

        Vector3 toPlayer = playerTarget.position - transform.position;
        toPlayer.y = 0f;
        float distToPlayer = toPlayer.magnitude;

        // 1. Movimiento suave hacia el punto táctico (nunca hacia el jugador)
        desiredPoint.y = transform.position.y;
        float speedCap = moveSpeed * (currentState == BossState.Flee ? fleeSpeedMultiplier : 1f);

        Vector3 nextPos = Vector3.SmoothDamp(
            transform.position,
            desiredPoint,
            ref smoothVelocity,
            moveSmoothTime,
            speedCap,
            Time.fixedDeltaTime
        );
        rb.MovePosition(nextPos);

        // 2. Giro
        Vector3 lookDir;
        if (currentState == BossState.Flee)
        {
            lookDir = (shootWhileFleeing || distToDesired < 2f) ? toPlayer : toDesired;
        }
        else if (currentState == BossState.TakeCover && distToDesired > 18f)
        {
            lookDir = toDesired;
        }
        else
        {
            lookDir = toPlayer;
        }

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            Quaternion nextRot = Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextRot);
        }

        // Anula inercia para evitar giros sin control
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // 3. Disparo
        bool canFireState = currentState != BossState.Flee || shootWhileFleeing;
        if (canFireState && cannonShooter != null && distToPlayer <= fireRange && toPlayer.sqrMagnitude > 0.001f)
        {
            float angleToPlayer = Vector3.Angle(transform.forward, toPlayer.normalized);
            if (angleToPlayer <= aimAngleTolerance)
            {
                cannonShooter.TryFire();
            }
        }
    }

    private void UpdateTacticalDecision()
    {
        Vector3 bossFlat = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerFlat = new Vector3(playerTarget.position.x, 0f, playerTarget.position.z);
        float distToPlayer = Vector3.Distance(bossFlat, playerFlat);

        Vector3 awayFromPlayer = bossFlat - playerFlat;
        if (awayFromPlayer.sqrMagnitude < 0.001f) awayFromPlayer = -transform.forward;
        awayFromPlayer.y = 0f;
        awayFromPlayer.Normalize();

        if (distToPlayer < panicFleeDistance)
        {
            currentState = BossState.Flee;
            activeEscort = null;
            desiredPoint = bossFlat + awayFromPlayer * 60f;
            desiredPoint.y = transform.position.y;
            return;
        }

        Vector3 coverPoint;
        Transform escort = FindBestEscort(bossFlat, playerFlat, out coverPoint);
        if (escort != null)
        {
            currentState = BossState.TakeCover;
            activeEscort = escort;
            desiredPoint = coverPoint;
            desiredPoint.y = transform.position.y;
            return;
        }

        activeEscort = null;
        if (distToPlayer < safeDistanceFromPlayer)
        {
            currentState = BossState.Flee;
            float needed = safeDistanceFromPlayer - distToPlayer + 25f;
            desiredPoint = bossFlat + awayFromPlayer * needed;
            desiredPoint.y = transform.position.y;
        }
        else
        {
            currentState = BossState.HoldSafe;
            desiredPoint = transform.position;
        }
    }

    private Transform FindBestEscort(Vector3 bossFlat, Vector3 playerFlat, out Vector3 bestTargetPos)
    {
        bestTargetPos = bossFlat;
        Transform best = null;
        float bestDist = float.MaxValue;

        List<ShipStats> pool = new List<ShipStats>();

        if (escortShips != null && escortShips.Count > 0)
        {
            for (int i = 0; i < escortShips.Count; i++)
            {
                ShipStats s = escortShips[i];
                if (IsValidEscort(s))
                    pool.Add(s);
            }
        }
        else
        {
            ShipStats[] all = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                ShipStats s = all[i];
                if (!IsValidEscort(s)) continue;

                Vector3 sFlat = new Vector3(s.transform.position.x, 0f, s.transform.position.z);
                if (Vector3.Distance(bossFlat, sFlat) <= escortSearchRadius)
                    pool.Add(s);
            }
        }

        for (int i = 0; i < pool.Count; i++)
        {
            ShipStats escort = pool[i];
            Vector3 escortFlat = new Vector3(escort.transform.position.x, 0f, escort.transform.position.z);

            Vector3 escortAway = escortFlat - playerFlat;
            if (escortAway.sqrMagnitude < 0.001f)
                escortAway = bossFlat - playerFlat;
            if (escortAway.sqrMagnitude < 0.001f)
                escortAway = Vector3.forward;
            escortAway.Normalize();

            Vector3 coverPos = escortFlat + escortAway * coverOffsetBehindEscort;
            float distToCover = Vector3.Distance(bossFlat, coverPos);

            if (distToCover < bestDist)
            {
                bestDist = distToCover;
                best = escort.transform;

                Vector3 escortToBoss = bossFlat - escortFlat;
                Vector3 escortToPlayer = -escortAway;

                if (escortToBoss.magnitude < coverOffsetBehindEscort * 1.15f &&
                    escortToBoss.sqrMagnitude > 0.01f &&
                    Vector3.Dot(escortToBoss.normalized, escortToPlayer) > 0.2f)
                {
                    Vector3 side = Vector3.Cross(Vector3.up, escortToPlayer).normalized;
                    if (Vector3.Dot(escortToBoss, side) < 0f)
                        side = -side;

                    bestTargetPos = escortFlat + side * coverOffsetBehindEscort;
                }
                else
                {
                    bestTargetPos = coverPos;
                }
            }
        }

        return best;
    }

    private bool IsValidEscort(ShipStats s)
    {
        if (s == null || s == myStats || s.isPlayer || s.currentHealth <= 0f)
            return false;

        if (s.GetComponent<AllyEscortAI>() != null || s.GetComponent<BossCoverAI>() != null)
            return false;

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = currentState == BossState.TakeCover
            ? Color.yellow
            : (currentState == BossState.Flee ? Color.red : Color.green);

        Gizmos.DrawLine(transform.position, desiredPoint);
        Gizmos.DrawSphere(desiredPoint, 3f);

        if (activeEscort != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, activeEscort.position);
        }
    }
}