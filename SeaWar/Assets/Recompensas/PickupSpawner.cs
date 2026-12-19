using System.Collections.Generic;
using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    [Header("Prefabs de Recompensa (arrastra aquí Barriles, Cajas y Monedas)")]
    public GameObject[] pickupPrefabs;
    public int maxActivePickups = 8;
    public float spawnInterval = 6f;

    [Header("Área de Aparición")]
    public Vector2 areaSize = new Vector2(120f, 120f);
    public float waterHeight = 0f;
    [Tooltip("Opcional: arrastra aquí el objeto Water para usar su altura Y automáticamente")]
    public Transform waterReference;
    [Tooltip("Distancia mínima entre pickups para que no aparezcan uno encima de otro")]
    public float minSeparation = 6f;
    public int maxSpawnAttempts = 15;

    [Header("Depuración")]
    public bool showDebugLogs = true;

    private readonly List<GameObject> activePickups = new List<GameObject>();
    private float nextSpawnTime;

    private void Start()
    {
        nextSpawnTime = Time.time + 1f; // Primer spawn al segundo de arrancar

        if (pickupPrefabs == null || pickupPrefabs.Length == 0)
        {
            Debug.LogWarning("[PickupSpawner] La lista pickupPrefabs está vacía en " + gameObject.name);
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (pickupPrefabs == null || pickupPrefabs.Length == 0) return;

        activePickups.RemoveAll(item => item == null);

        if (Time.time >= nextSpawnTime && activePickups.Count < maxActivePickups)
        {
            SpawnPickup();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnPickup()
    {
        GameObject chosenPrefab = pickupPrefabs[Random.Range(0, pickupPrefabs.Length)];
        if (chosenPrefab == null)
        {
            if (showDebugLogs)
                Debug.LogWarning("[PickupSpawner] Hay un elemento vacío (None) en pickupPrefabs.");
            return;
        }

        float finalY = waterReference != null ? waterReference.position.y : waterHeight;
        Vector3 spawnPos = FindSeparatedPosition(finalY);

        GameObject spawned = Instantiate(chosenPrefab, spawnPos, chosenPrefab.transform.rotation);

        FloatingPickup pickup = spawned.GetComponent<FloatingPickup>();
        if (pickup != null)
        {
            pickup.waterHeight = finalY;
        }

        activePickups.Add(spawned);

        if (showDebugLogs)
        {
            Debug.Log($"[PickupSpawner] Creado '{spawned.name}' en {spawnPos} (Activos: {activePickups.Count}/{maxActivePickups})");
        }
    }

    private Vector3 FindSeparatedPosition(float finalY)
    {
        Vector3 bestCandidate = GetRandomPosition(finalY);

        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            Vector3 candidate = GetRandomPosition(finalY);
            bestCandidate = candidate;

            if (!IsTooCloseToExisting(candidate))
                return candidate;
        }

        return bestCandidate;
    }

    private Vector3 GetRandomPosition(float finalY)
    {
        float randomX = Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
        float randomZ = Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);

        return new Vector3(
            transform.position.x + randomX,
            finalY,
            transform.position.z + randomZ
        );
    }

    private bool IsTooCloseToExisting(Vector3 candidate)
    {
        Vector2 candXZ = new Vector2(candidate.x, candidate.z);

        for (int i = 0; i < activePickups.Count; i++)
        {
            GameObject existing = activePickups[i];
            if (existing == null || !existing.activeInHierarchy) continue;

            Vector2 existingXZ = new Vector2(existing.transform.position.x, existing.transform.position.z);
            if (Vector2.Distance(candXZ, existingXZ) < minSeparation)
                return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        float finalY = waterReference != null ? waterReference.position.y : waterHeight;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(
            new Vector3(transform.position.x, finalY, transform.position.z),
            new Vector3(areaSize.x, 1f, areaSize.y)
        );
    }
}