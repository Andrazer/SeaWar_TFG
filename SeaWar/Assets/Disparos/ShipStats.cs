using System;
using UnityEngine;

public class ShipStats : MonoBehaviour
{
    [Header("Estadísticas de Vida")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Propulsión (Desplazamiento y Giro)")]
    public float maxPropulsion = 100f;
    public float currentPropulsion;

    [Tooltip("Cuánto resta de propulsión por cada impacto (si se usa daño fijo; si usas proporcional, se escala con el daño)")]
    public float propulsionDamagePerHit = 8f;
    public bool scalePropulsionDamageWithHit = true;
    [Tooltip("Proporción del daño de vida que pasa a propulsión si escala con el impacto (ej. 0.35 = 35%)")]
    [Range(0f, 2f)] public float propulsionDamageRatio = 0.35f;

    [Tooltip("Mínimo multiplicador de velocidad al tener la propulsión muy dañada (ej. 0.3 = 30%)")]
    [Range(0.05f, 1f)] public float minSpeedMultiplier = 0.3f;
    [Tooltip("Mínimo multiplicador de giro al tener la propulsión muy dañada (ej. 0.45 = 45%)")]
    [Range(0.05f, 1f)] public float minTurnMultiplier = 0.45f;

    [Tooltip("Bonus acumulable por mejoras de propulsión (ej. 0.1 = +10% de empuje/giro)")]
    public float propulsionUpgradeBonus = 0f;

    [Header("Identificación")]
    public bool isPlayer = false;

    public event Action<float, float> OnHealthChanged;
    public event Action<float, float> OnPropulsionChanged;
    public event Action<ShipStats> OnShipDestroyed;

    public float PropulsionRatio => maxPropulsion > 0f ? Mathf.Clamp01(currentPropulsion / maxPropulsion) : 0f;

    /// <summary>
    /// Multiplicador a aplicar sobre la velocidad lineal del barco.
    /// </summary>
    public float CurrentSpeedMultiplier
    {
        get
        {
            float baseMult = Mathf.Lerp(minSpeedMultiplier, 1f, PropulsionRatio);
            return Mathf.Max(0.05f, baseMult * (1f + propulsionUpgradeBonus));
        }
    }

    /// <summary>
    /// Multiplicador a aplicar sobre la velocidad de giro del barco.
    /// </summary>
    public float CurrentTurnMultiplier
    {
        get
        {
            float baseMult = Mathf.Lerp(minTurnMultiplier, 1f, PropulsionRatio);
            return Mathf.Max(0.05f, baseMult * (1f + propulsionUpgradeBonus * 0.75f));
        }
    }

    private bool isDead = false;
    private ShipSinking shipSinking;

    void Awake()
    {
        shipSinking = GetComponent<ShipSinking>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        currentPropulsion = maxPropulsion;

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnPropulsionChanged?.Invoke(currentPropulsion, maxPropulsion);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        float propulsionLoss = scalePropulsionDamageWithHit
            ? amount * propulsionDamageRatio
            : propulsionDamagePerHit;

        ApplyPropulsionDamage(propulsionLoss);

        Debug.Log($"{gameObject.name} recibió {amount} de daño. Vida: {currentHealth}/{maxHealth} | Propulsión: {currentPropulsion:0.#}/{maxPropulsion:0.#} (Vel x{CurrentSpeedMultiplier:0.00}, Giro x{CurrentTurnMultiplier:0.00})");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void ApplyPropulsionDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentPropulsion = Mathf.Clamp(currentPropulsion - amount, 0f, maxPropulsion);
        OnPropulsionChanged?.Invoke(currentPropulsion, maxPropulsion);
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log(gameObject.name + " recuperó " + amount + " de vida. Vida actual: " + currentHealth);
    }

    public void RepairPropulsion(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentPropulsion = Mathf.Clamp(currentPropulsion + amount, 0f, maxPropulsion);
        OnPropulsionChanged?.Invoke(currentPropulsion, maxPropulsion);
        Debug.Log($"{gameObject.name} reparó {amount} de propulsión. Propulsión actual: {currentPropulsion}/{maxPropulsion}");
    }

    public void UpgradePropulsion(float bonusIncrement, float healPropulsionAmount = 25f)
    {
        if (isDead) return;

        propulsionUpgradeBonus += Mathf.Max(0f, bonusIncrement);
        if (healPropulsionAmount > 0f)
        {
            RepairPropulsion(healPropulsionAmount);
        }
        else
        {
            OnPropulsionChanged?.Invoke(currentPropulsion, maxPropulsion);
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(gameObject.name + " ha sido destruido.");
        OnShipDestroyed?.Invoke(this);

        if (shipSinking == null)
        {
            Destroy(gameObject);
        }
    }
}