using System.Collections.Generic;
using UnityEngine;

public class PickupSpawner : MonoBehaviour
{
    [Header("Prefabs de Recompensa")]
    public GameObject[] pickupPrefabs;
    public int maxActivePickups = 5;
    public float spawnInterval = 8f;

    [Header("Área de Aparición")]
    public Vector2 areaSize = new Vector2(120f, 120f);
    public float waterHeight = 0f;

    private readonly List<GameObject> activePickups = new List<GameObject>();
    private float nextSpawnTime;

    private void Update()
    {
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
        if (chosenPrefab == null) return;

        float randomX = Random.Range(-areaSize.x * 0.5f, areaSize.x * 0.5f);
        float randomZ = Random.Range(-areaSize.y * 0.5f, areaSize.y * 0.5f);

        Vector3 spawnPos = new Vector3(
            transform.position.x + randomX,
            waterHeight,
            transform.position.z + randomZ
        );

        GameObject spawned = Instantiate(chosenPrefab, spawnPos, Quaternion.identity);

        // Sincroniza la altura del agua con la del spawner si el objeto lleva FloatingPickup
        FloatingPickup pickup = spawned.GetComponent<FloatingPickup>();
        if (pickup != null)
        {
            pickup.waterHeight = waterHeight;
        }

        activePickups.Add(spawned);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(
            new Vector3(transform.position.x, waterHeight, transform.position.z),
            new Vector3(areaSize.x, 1f, areaSize.y)
        );
    }
}