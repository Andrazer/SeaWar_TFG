using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Ajustes del Proyectil")]
    public float speed = 40f;
    public float damage = 20f;
    public float maxLifetime = 6f;
    public float waterLevel = 20f; // Altura Y de tu plano de agua

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Impulso inicial hacia adelante (eje Z local del proyectil)
        rb.linearVelocity = transform.forward * speed;
        
        // Destrucción de seguridad por tiempo
        Destroy(gameObject, maxLifetime);
    }

    void Update()
    {
        // Si cae por debajo del nivel del agua, se destruye
        if (transform.position.y <= waterLevel)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Evitar que el proyectil choque con el propio barco que lo disparó
        if (other.CompareTag("Player")) return;

        // Comprobar si impacta con un barco que tenga estadísticas
        ShipStats targetStats = other.GetComponentInParent<ShipStats>();
        if (targetStats != null)
        {
            targetStats.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Si toca el objeto del agua (si tiene Collider con Tag "Water")
        if (other.CompareTag("Water"))
        {
            Destroy(gameObject);
        }
    }
}