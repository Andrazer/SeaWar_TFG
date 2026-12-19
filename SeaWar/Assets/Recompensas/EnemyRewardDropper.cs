using System.Collections.Generic;
using UnityEngine;

public class EnemyRewardDropper : MonoBehaviour
{
    [System.Serializable]
    public struct WeightedRewardPrefab
    {
        public string label;
        public GameObject prefab;
        [Tooltip("Peso relativo (ej.: monedas 70, vida 15, munición 15)")]
        [Min(0f)]
        public float weight;
    }

    [Header("Probabilidad y Cantidad")]
    [Range(0f, 1f)]
    public float dropChance = 1f;
    public int minDrops = 1;
    public int maxDrops = 3;

    [Header("Recompensas Ponderadas (Monedas mayoritarias)")]
    public WeightedRewardPrefab[] weightedRewards;

    [Header("Compatibilidad / Respaldo (si weightedRewards está vacío)")]
    public GameObject[] rewardPrefabs;

    [Header("Posición y Separación en el agua")]
    [Tooltip("Distancia mínima desde el barco hundido")]
    public float minScatterRadius = 4f;
    [Tooltip("Radio máximo alrededor del barco donde aparecerán las recompensas")]
    public float scatterRadius = 9f;
    [Tooltip("Distancia mínima en XZ entre cada recompensa soltada")]
    public float minSeparationBetweenDrops = 4.5f;
    [Tooltip("Opcional: arrastra aquí Water o UserShip para usar su altura Y")]
    public Transform waterReference;
    [Tooltip("Ajuste extra en Y sobre la altura de referencia")]
    public float spawnHeightOffset = 0f;
    [Tooltip("Altura Y usada si no asignas Water Reference")]
    public float waterSurfaceY = 0f;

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
        if (hasDropped)
            return;

        if (Random.value > dropChance)
            return;

        hasDropped = true;
        int amountToDrop = Random.Range(minDrops, maxDrops + 1);

        float baseSurfaceY = waterReference != null ? waterReference.position.y : waterSurfaceY;
        float finalY = baseSurfaceY + spawnHeightOffset;

        List<Vector2> spawnedXZ = new List<Vector2>();
        float safeMaxRadius = Mathf.Max(minScatterRadius + 0.5f, scatterRadius);
        float baseAngleDeg = Random.Range(0f, 360f);

        for (int i = 0; i < amountToDrop; i++)
        {
            GameObject selectedPrefab = PickRewardPrefab();
            if (selectedPrefab == null) continue;

            Vector2 chosenXZ = GetSeparatedXZ(
                transform.position.x,
                transform.position.z,
                i,
                amountToDrop,
                baseAngleDeg,
                minScatterRadius,
                safeMaxRadius,
                minSeparationBetweenDrops,
                spawnedXZ
            );

            spawnedXZ.Add(chosenXZ);

            Vector3 spawnPosition = new Vector3(chosenXZ.x, finalY, chosenXZ.y);
            GameObject spawned = Instantiate(selectedPrefab, spawnPosition, selectedPrefab.transform.rotation);

            FloatingPickup pickup = spawned.GetComponent<FloatingPickup>();
            if (pickup != null)
            {
                pickup.waterHeight = finalY;
            }
        }
    }

    private GameObject PickRewardPrefab()
    {
        if (weightedRewards != null && weightedRewards.Length > 0)
        {
            float totalWeight = 0f;
            for (int i = 0; i < weightedRewards.Length; i++)
            {
                if (weightedRewards[i].prefab != null && weightedRewards[i].weight > 0f)
                    totalWeight += weightedRewards[i].weight;
            }

            if (totalWeight > 0f)
            {
                float roll = Random.Range(0f, totalWeight);
                float cumulative = 0f;

                for (int i = 0; i < weightedRewards.Length; i++)
                {
                    if (weightedRewards[i].prefab == null || weightedRewards[i].weight <= 0f)
                        continue;

                    cumulative += weightedRewards[i].weight;
                    if (roll <= cumulative)
                        return weightedRewards[i].prefab;
                }
            }
        }

        if (rewardPrefabs != null && rewardPrefabs.Length > 0)
            return rewardPrefabs[Random.Range(0, rewardPrefabs.Length)];

        return null;
    }

    private Vector2 GetSeparatedXZ(
        float originX,
        float originZ,
        int index,
        int totalCount,
        float baseAngleDeg,
        float minR,
        float maxR,
        float minSep,
        List<Vector2> existingPoints)
    {
        Vector2 originXZ = new Vector2(originX, originZ);
        float sectorStep = totalCount > 1 ? 360f / totalCount : 360f;
        float targetAngleDeg = baseAngleDeg + index * sectorStep;

        Vector2 bestCandidate = originXZ;

        for (int attempt = 0; attempt < 25; attempt++)
        {
            float angleDeg = targetAngleDeg + Random.Range(-25f, 25f) + attempt * 19f;
            float angleRad = angleDeg * Mathf.Deg2Rad;
            float radius = Random.Range(minR, maxR);

            Vector2 candidate = new Vector2(
                originX + Mathf.Cos(angleRad) * radius,
                originZ + Mathf.Sin(angleRad) * radius
            );

            bestCandidate = candidate;

            bool tooCloseToOtherDrop = false;
            for (int j = 0; j < existingPoints.Count; j++)
            {
                if (Vector2.Distance(candidate, existingPoints[j]) < minSep)
                {
                    tooCloseToOtherDrop = true;
                    break;
                }
            }

            if (!tooCloseToOtherDrop)
                return candidate;
        }

        return bestCandidate;
    }
}