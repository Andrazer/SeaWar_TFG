using UnityEngine;

public enum RewardType
{
    Health,
    Ammo
}

public class FloatingPickup : MonoBehaviour
{
    [Header("Tipo de Recompensa")]
    public RewardType rewardType = RewardType.Health;
    public float amount = 25f;

    [Header("Comportamiento en Vida")]
    [Tooltip("Si está marcado, solo se recoge cuando la vida está por debajo del máximo")]
    public bool onlyWhenNotFullHealth = true;

    [Header("Flotación en el Agua")]
    public float waterHeight = 0f;
    public float floatAmplitude = 0.25f;
    public float floatFrequency = 2f;
    public float rotationSpeed = 45f;

    [Header("Feedback Opcional")]
    public AudioClip pickupSound;
    public GameObject pickupEffectPrefab;

    private float randomOffset;
    private bool collected = false;

    private void Start()
    {
        randomOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        pos.y = waterHeight + Mathf.Sin(Time.time * floatFrequency + randomOffset) * floatAmplitude;
        transform.position = pos;

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        ShipStats stats = other.GetComponentInParent<ShipStats>();
        if (stats == null || !stats.isPlayer) return;

        if (rewardType == RewardType.Health)
        {
            if (onlyWhenNotFullHealth && stats.currentHealth >= stats.maxHealth)
                return;

            stats.Heal(amount);
            ConsumePickup(stats.transform.position);
        }
        else if (rewardType == RewardType.Ammo)
        {
            // Preparado para cuando añadas límite/recarga de munición en CannonShooter
            CannonShooter shooter = other.GetComponentInParent<CannonShooter>();
            if (shooter != null)
            {
                Debug.Log($"Recompensa de munición (+{amount}) recogida por {stats.name}.");
                ConsumePickup(stats.transform.position);
            }
        }
    }

    private void ConsumePickup(Vector3 effectPos)
    {
        collected = true;

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, effectPos);
        }

        if (pickupEffectPrefab != null)
        {
            Instantiate(pickupEffectPrefab, effectPos, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}