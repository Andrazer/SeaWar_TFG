using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Paulos.Projectiles;

public class CannonShooter : MonoBehaviour
{
    [Header("Nombre exacto del Prefab en Resources/Projectiles")]
    public string cannonProjectileName = "Projectile_Bullet_L";
    public Transform cannonFirePoint;

    [Header("Ajustes de Disparo")]
    public float fireCooldown = 0.5f;
    public float damageMultiplier = 1f;

    [Header("Munición")]
    public bool useAmmoLimit = true;
    public int maxAmmo = 30;
    public int currentAmmo = 30;

    [Header("Inercia del Barco")]
    public Rigidbody shipRigidbody;
    [Range(0f, 1.5f)]
    public float shipVelocityFactor = 1f;
    [Tooltip("Capa asignada a los proyectiles del jugador")]
    public LayerMask projectileLayerMask;
    [Tooltip("Radio de búsqueda para localizar el proyectil recién instanciado")]
    public float spawnSearchRadius = 2.5f;

    [Header("Audio de Disparo")]
    public AudioSource fireAudioSource;
    public AudioClip fireClip;
    [Range(0.5f, 1.5f)]
    public float minPitch = 0.95f;
    [Range(0.5f, 1.5f)]
    public float maxPitch = 1.05f;

    public event Action<int, int> OnAmmoChanged;

    private float nextFireTime = 0f;

    [Header("Control de Disparo")]
    public bool requirePlayerInput = true;

    private void Awake()
    {
        if (shipRigidbody == null)
            shipRigidbody = GetComponent<Rigidbody>();

        if (fireAudioSource == null)
            fireAudioSource = GetComponentInChildren<AudioSource>();
    }

    private void Start()
    {
        currentAmmo = Mathf.Clamp(currentAmmo, 0, maxAmmo);
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
    }

    private void Update()
    {
        if (!requirePlayerInput) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.isPressed)
        {
            TryFire();
        }
    }

    public bool TryFire()
    {
        if (Time.time < nextFireTime || !HasAmmo())
            return false;

        if (Projectile_Manager._Instance == null || cannonFirePoint == null)
            return false;

        Projectile_Manager._Instance.FireProjectileForward(
            cannonProjectileName,
            cannonFirePoint,
            transform,
            damageMultiplier
        );

        if (useAmmoLimit)
        {
            currentAmmo = Mathf.Max(0, currentAmmo - 1);
            OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        }

        ApplyForwardShipVelocityToSpawnedProjectile();
        PlayFireSound();

        nextFireTime = Time.time + fireCooldown;
        return true;
    }

    public bool HasAmmo()
    {
        return !useAmmoLimit || currentAmmo > 0;
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;

        currentAmmo = Mathf.Clamp(currentAmmo + amount, 0, maxAmmo);
        OnAmmoChanged?.Invoke(currentAmmo, maxAmmo);
        Debug.Log($"Munición añadida: +{amount}. Total: {currentAmmo}/{maxAmmo}");
    }

    private void ApplyForwardShipVelocityToSpawnedProjectile()
    {
        if (shipRigidbody == null || shipVelocityFactor <= 0f) return;

        float forwardSpeed = Vector3.Dot(shipRigidbody.linearVelocity, transform.forward);
        if (forwardSpeed <= 0f) return;

        Collider[] hits = projectileLayerMask.value != 0
            ? Physics.OverlapSphere(cannonFirePoint.position, spawnSearchRadius, projectileLayerMask)
            : Physics.OverlapSphere(cannonFirePoint.position, spawnSearchRadius);

        Rigidbody closestRb = null;
        float bestDistSqr = float.MaxValue;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i];
            if (col == null || !col.gameObject.activeInHierarchy) continue;

            float distSqr = (col.transform.position - cannonFirePoint.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                Rigidbody rb = col.attachedRigidbody != null ? col.attachedRigidbody : col.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    bestDistSqr = distSqr;
                    closestRb = rb;
                }
            }
        }

        if (closestRb != null)
        {
            closestRb.linearVelocity += transform.forward * (forwardSpeed * shipVelocityFactor);
        }
    }

    private void PlayFireSound()
    {
        if (fireAudioSource == null) return;

        fireAudioSource.pitch = UnityEngine.Random.Range(minPitch, maxPitch);

        if (fireClip != null)
            fireAudioSource.PlayOneShot(fireClip);
        else if (fireAudioSource.clip != null)
            fireAudioSource.PlayOneShot(fireAudioSource.clip);
    }
}