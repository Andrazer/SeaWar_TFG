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

    private ShipStats shipStats;
    private Rigidbody rb;
    private EnemyShipController enemyController;
    private CannonShooter cannonShooter;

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
            Destroy(gameObject);
        }
    }
}