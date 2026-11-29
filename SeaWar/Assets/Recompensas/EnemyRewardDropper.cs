using UnityEngine;

public class EnemyRewardDropper : MonoBehaviour
{
    [Header("Probabilidad y Cantidad")]
    [Range(0f, 1f)]
    public float dropChance = 1f;
    public int minDrops = 1;
    public int maxDrops = 2;

    [Header("Posición en el agua")]
    [Tooltip("Radio alrededor del barco donde aparecerán las cajas/barriles")]
    public float scatterRadius = 4f;
    [Tooltip("Opcional: arrastra aquí el objeto Water o UserShip para usar su altura Y")]
    public Transform waterReference;
    [Tooltip("Ajuste extra en Y sobre la altura de referencia")]
    public float spawnHeightOffset = 0f;
    [Tooltip("Altura Y usada si no asignas Water Reference")]
    public float waterSurfaceY = 0f;

    [Header("Prefabs de Recompensa (Desde carpeta Project)")]
    public GameObject[] rewardPrefabs;

    private ShipStats shipStats;
    private bool hasDropped = false;

    private void Awake()
    {
        shipStats = GetComponent<ShipStats>();
    }

    private void OnEnable()
    {
        if (shipStats != null)
            shipStats.OnShipDestroyed += DropRewards;
    }

    private void OnDisable()
    {
        if (shipStats != null)
            shipStats.OnShipDestroyed -= DropRewards;
    }

    private void DropRewards(ShipStats deadShip)
    {
        if (hasDropped || rewardPrefabs == null || rewardPrefabs.Length == 0)
            return;

        if (Random.value > dropChance)
            return;

        hasDropped = true;
        int amountToDrop = Random.Range(minDrops, maxDrops + 1);

        float baseSurfaceY = waterReference != null ? waterReference.position.y : waterSurfaceY;
        float finalY = baseSurfaceY + spawnHeightOffset;

        for (int i = 0; i < amountToDrop; i++)
        {
            GameObject selectedPrefab = rewardPrefabs[Random.Range(0, rewardPrefabs.Length)];
            if (selectedPrefab == null) continue;

            Vector2 randomOffset = Random.insideUnitCircle * scatterRadius;
            Vector3 spawnPosition = new Vector3(
                transform.position.x + randomOffset.x,
                finalY,
                transform.position.z + randomOffset.y
            );

            Instantiate(selectedPrefab, spawnPosition, selectedPrefab.transform.rotation);
        }
    }
}