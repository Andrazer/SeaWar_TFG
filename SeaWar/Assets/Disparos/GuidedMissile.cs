using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GuidedMissile : MonoBehaviour
{
    [Header("Vuelo y guía")]
    [SerializeField] private float speed = 120f;
    [SerializeField] private float turnSpeed = 5f;
    [SerializeField] private float lifeTime = 8f;
    [SerializeField] private float armDelay = 0.25f;
    [SerializeField] private float hitDistance = 10f;

    [Header("Agua (shader sin collider) y explosión")]
    [SerializeField] private bool detonateOnWaterHeight = true;
    [SerializeField] private float waterHeight = 0f;
    [SerializeField] private float explosionRadius = 14f;
    [SerializeField] private LayerMask damageMask;
    [SerializeField] private GameObject explosionVfxPrefab;

    private Vector3 targetPoint;
    private Transform launcherRoot;
    private float damage = 80f;
    private Rigidbody rb;
    private bool exploded;
    private float armTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Init(Vector3 target, float dmg = 80f, Transform ownerRoot = null)
    {
        targetPoint = target;
        damage = dmg;
        launcherRoot = ownerRoot;
        armTime = Time.time + armDelay;

        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.None;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        if (exploded) return;

        if (detonateOnWaterHeight && Time.time >= armTime && transform.position.y <= waterHeight)
        {
            Vector3 waterPoint = new Vector3(transform.position.x, waterHeight, transform.position.z);
            Explode(waterPoint);
            return;
        }

        Vector3 toTarget = targetPoint - transform.position;
        float distSqr = toTarget.sqrMagnitude;

        if (Time.time >= armTime && distSqr <= hitDistance * hitDistance)
        {
            Explode(transform.position);
            return;
        }

        if (distSqr > 0.01f)
        {
            Quaternion desiredRot = Quaternion.LookRotation(toTarget.normalized);
            Quaternion nextRot = Quaternion.Slerp(rb.rotation, desiredRot, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(nextRot);
            rb.linearVelocity = nextRot * Vector3.forward * speed;
        }
        else
        {
            rb.linearVelocity = transform.forward * speed;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded || Time.time < armTime) return;
        if (IsOwnShip(collision.collider.transform)) return;

        Vector3 point = collision.contactCount > 0 ? collision.GetContact(0).point : transform.position;
        Explode(point);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (exploded || Time.time < armTime) return;
        if (IsOwnShip(other.transform)) return;

        Explode(other.ClosestPoint(transform.position));
    }

    private bool IsOwnShip(Transform hitTransform)
    {
        if (launcherRoot == null) return false;
        return hitTransform == launcherRoot || hitTransform.IsChildOf(launcherRoot);
    }

    private void Explode(Vector3 point)
    {
        if (exploded) return;
        exploded = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        Collider[] hits = damageMask.value != 0
            ? Physics.OverlapSphere(point, explosionRadius, damageMask)
            : Physics.OverlapSphere(point, explosionRadius);

        for (int i = 0; i < hits.Length; i++)
        {
            ShipStats stats = hits[i].GetComponentInParent<ShipStats>();
            if (stats != null && !stats.isPlayer)
            {
                stats.TakeDamage(damage);
            }
        }

        if (explosionVfxPrefab != null)
            Instantiate(explosionVfxPrefab, point, Quaternion.identity);

        Destroy(gameObject);
    }
}