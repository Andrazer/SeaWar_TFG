using UnityEngine;

public class ShipSinking : MonoBehaviour
{
    [Header("Hundimiento")]
    [Tooltip("Altura Y del fondo donde desaparece el barco")]
    public float bottomY = -15f;
    public float sinkSpeed = 2.5f;
    [Tooltip("Inclinación gradual al hundirse (grados)")]
    public float sinkTiltAngle = 12f;
    public float maxSinkDuration = 8f;

    [Header("Fuego / Humo al hundirse")]
    [Tooltip("Arrastra aquí el prefab VFX_Fire_01_Big_Smoke")]
    public GameObject firePrefab;
    [Tooltip("Punto opcional sobre la cubierta; si se deja vacío, usa el centro del barco")]
    public Transform fireSpawnPoint;
    [Tooltip("Desplazamiento local respecto al punto de spawn")]
    public Vector3 fireLocalOffset = Vector3.zero;
    [Tooltip("Si es true, el fuego sigue bajando con el barco; si es false, queda en el agua")]
    public bool attachFireToShip = true;
    [Tooltip("Tiempo de vida del efecto tras instanciarse (0 = no autodestruir)")]
    public float fireLifetime = 10f;

    [Header("Audio de explosión")]
    [Tooltip("Objeto/AudioSource creado en el barco o en escena para la explosión")]
    public AudioSource explosionSource;
    [Tooltip("Clip de explosión al empezar a arder")]
    public AudioClip explosionClip;
    [Range(0f, 1f)]
    public float explosionVolume = 0.85f;
    [Tooltip("Variación ligera de tono para que no suene igual en cada barco")]
    public Vector2 pitchRange = new Vector2(0.92f, 1.08f);

    private ShipStats shipStats;
    private Rigidbody rb;
    private EnemyShipController enemyController;
    private CannonShooter cannonShooter;
    private GameObject spawnedFire;

    private bool isSinking = false;
    private float sinkTimer = 0f;

    private void Awake()
    {
        shipStats = GetComponent<ShipStats>();
        rb = GetComponent<Rigidbody>();
        enemyController = GetComponent<EnemyShipController>();
        cannonShooter = GetComponentInChildren<CannonShooter>();
    }

    private void OnEnable()
    {
        if (shipStats != null)
            shipStats.OnShipDestroyed += StartSinking;
    }

    private void OnDisable()
    {
        if (shipStats != null)
            shipStats.OnShipDestroyed -= StartSinking;
    }

    public void StartSinking(ShipStats deadShip)
    {
        if (isSinking) return;

        isSinking = true;
        sinkTimer = 0f;

        SpawnFireEffect();
        PlayExplosionSound();

        if (enemyController != null)
            enemyController.enabled = false;

        if (cannonShooter != null)
            cannonShooter.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        // Desactiva colliders para que no estorbe al caer ni siga recibiendo impactos
        Collider[] cols = GetComponentsInChildren<Collider>();
        for (int i = 0; i < cols.Length; i++)
        {
            cols[i].enabled = false;
        }
    }

    private void SpawnFireEffect()
    {
        if (firePrefab == null) return;

        Transform anchor = fireSpawnPoint != null ? fireSpawnPoint : transform;
        Transform parent = attachFireToShip ? anchor : null;

        spawnedFire = Instantiate(firePrefab, anchor.position, anchor.rotation, parent);
        spawnedFire.transform.localPosition += fireLocalOffset;
        spawnedFire.SetActive(true);

        ParticleSystem[] systems = spawnedFire.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < systems.Length; i++)
        {
            var main = systems[i].main;
            main.playOnAwake = true;
            systems[i].Play(true);
        }

        if (fireLifetime > 0f)
            Destroy(spawnedFire, fireLifetime);
    }

    private void PlayExplosionSound()
    {
        if (explosionSource == null) return;

        AudioClip clipToPlay = explosionClip != null ? explosionClip : explosionSource.clip;
        if (clipToPlay == null) return;

        float minPitch = Mathf.Min(pitchRange.x, pitchRange.y);
        float maxPitch = Mathf.Max(pitchRange.x, pitchRange.y);

        explosionSource.pitch = Mathf.Max(0.1f, Random.Range(minPitch, maxPitch));
        explosionSource.PlayOneShot(clipToPlay, explosionVolume);
    }

    private void Update()
    {
        if (!isSinking) return;

        sinkTimer += Time.deltaTime;

        // Baja de forma constante hacia el fondo
        transform.position += Vector3.down * (sinkSpeed * Time.deltaTime);

        // Pequeña inclinación progresiva para dar sensación de hundimiento
        if (Mathf.Abs(sinkTiltAngle) > 0.01f)
        {
            Quaternion targetRot = transform.rotation * Quaternion.Euler(sinkTiltAngle * Time.deltaTime * 0.5f, 0f, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 2f);
        }

        // Al llegar al fondo (o si supera el tiempo máximo por seguridad), desaparece
        if (transform.position.y <= bottomY || sinkTimer >= maxSinkDuration)
        {
            if (!attachFireToShip && spawnedFire != null)
                Destroy(spawnedFire);

            Destroy(gameObject);
        }
    }
}