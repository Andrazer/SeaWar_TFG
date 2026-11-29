using System;
using UnityEngine;

public class ShipStats : MonoBehaviour
{
    [Header("Estadísticas de Vida")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Identificación")]
    public bool isPlayer = false;

    public event Action<float, float> OnHealthChanged;
    public event Action<ShipStats> OnShipDestroyed;

    private bool isDead = false;
    private ShipSinking shipSinking;

    void Awake()
    {
        shipSinking = GetComponent<ShipSinking>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log(gameObject.name + " ha recibido daño. Vida actual: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        Debug.Log(gameObject.name + " recuperó " + amount + " de vida. Vida actual: " + currentHealth);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log(gameObject.name + " ha sido destruido.");
        OnShipDestroyed?.Invoke(this);

        // Si el barco tiene ShipSinking, él se encargará de hundirlo y destruirlo al tocar el fondo
        if (shipSinking == null)
        {
            Destroy(gameObject);
        }
    }
}