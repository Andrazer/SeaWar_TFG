using UnityEngine;
using Paulos.Projectiles;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Projectile_Controller))]
public class WaterHeightDetonator : MonoBehaviour
{
    [Header("Water Level")]
    [SerializeField] private float waterHeight = 20f;
    [Tooltip("Margen opcional por si el punto pivote de la bala no está en su centro.")]
    [SerializeField] private float heightOffset = 0f;

    private Rigidbody rb;
    private Projectile_Controller projectileController;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        projectileController = GetComponent<Projectile_Controller>();
    }

    private void FixedUpdate()
    {
        if (projectileController == null || !projectileController.isFired || rb == null)
            return;

        if (rb.linearVelocity.y <= 0f && transform.position.y <= waterHeight + heightOffset)
        {
            projectileController.Detonate(null);
        }
    }
}