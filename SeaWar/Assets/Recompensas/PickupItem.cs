using UnityEngine;

public enum PickupEffectType
{
    Health,
    Ammo
}

public class PickupItem : MonoBehaviour
{
    [Header("Efecto")]
    public PickupEffectType effectType = PickupEffectType.Health;
    public float amount = 25f;
    [Tooltip("Solo aplica curación si el jugador no tiene la vida al máximo")]
    public bool onlyWhenDamaged = true;

    [Header("Feedback Opcional")]
    public AudioClip pickupSound;
    public GameObject pickupEffectPrefab;

    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        ShipStats stats = other.GetComponentInParent<ShipStats>();
        if (stats == null || !stats.isPlayer) return;

        bool applied = false;

        switch (effectType)
        {
            case PickupEffectType.Health:
                if (onlyWhenDamaged && stats.currentHealth >= stats.maxHealth)
                    return;

                stats.Heal(amount);
                applied = true;
                break;

            case PickupEffectType.Ammo:
                CannonShooter shooter = other.GetComponentInParent<CannonShooter>();
                if (shooter != null)
                {
                    Debug.Log($"Munición (+{amount}) recogida por {stats.name}.");
                    applied = true;
                }
                break;
        }

        if (!applied) return;

        collected = true;

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        if (pickupEffectPrefab != null)
            Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}