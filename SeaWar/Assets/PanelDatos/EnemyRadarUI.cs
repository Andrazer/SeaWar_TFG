using System.Collections.Generic;
using UnityEngine;

public class EnemyRadarUI : MonoBehaviour
{
    [Header("Referencias de Escena y UI")]
    [Tooltip("Barco del jugador (UserShip)")]
    public Transform playerShip;
    [Tooltip("Contenedor RectTransform del radar en el Canvas")]
    public RectTransform radarArea;
    [Tooltip("Prefab UI (Image / RectTransform) para cada enemigo")]
    public RectTransform enemyBlipPrefab;

    [Header("Ajustes del Radar")]
    [Tooltip("Distancia máxima en el mundo que muestra el radar")]
    public float radarRange = 150f;
    [Tooltip("Si es true, arriba en el radar apunta hacia donde mira UserShip")]
    public bool rotateWithPlayer = true;
    [Tooltip("Si es true, mantiene los iconos dentro del radio del radar; si es false, los oculta fuera de rango")]
    public bool clampToEdge = true;
    [Tooltip("Intervalo en segundos para refrescar la lista de barcos enemigos")]
    public float refreshEnemiesInterval = 1.0f;

    private readonly List<ShipStats> trackedEnemies = new List<ShipStats>();
    private readonly List<RectTransform> enemyBlips = new List<RectTransform>();
    private float refreshTimer = 0f;

    private void Start()
    {
        if (playerShip == null)
        {
            ShipStats[] allShips = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
            foreach (ShipStats s in allShips)
            {
                if (s.isPlayer)
                {
                    playerShip = s.transform;
                    break;
                }
            }
        }

        RefreshEnemyList();
    }

    private void Update()
    {
        if (playerShip == null || radarArea == null || enemyBlipPrefab == null)
            return;

        refreshTimer += Time.deltaTime;
        if (refreshTimer >= refreshEnemiesInterval)
        {
            refreshTimer = 0f;
            RefreshEnemyList();
        }

        SyncBlipCount();
        UpdateBlips();
    }

    private void RefreshEnemyList()
    {
        trackedEnemies.Clear();
        ShipStats[] allShips = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);

        foreach (ShipStats ship in allShips)
        {
            if (ship != null && !ship.isPlayer && ship.currentHealth > 0f && ship.gameObject.activeInHierarchy)
            {
                trackedEnemies.Add(ship);
            }
        }
    }

    private void SyncBlipCount()
    {
        while (enemyBlips.Count < trackedEnemies.Count)
        {
            RectTransform blip = Instantiate(enemyBlipPrefab, radarArea);
            blip.gameObject.SetActive(true);
            enemyBlips.Add(blip);
        }

        while (enemyBlips.Count > trackedEnemies.Count)
        {
            int lastIndex = enemyBlips.Count - 1;
            if (enemyBlips[lastIndex] != null)
            {
                Destroy(enemyBlips[lastIndex].gameObject);
            }
            enemyBlips.RemoveAt(lastIndex);
        }
    }

    private void UpdateBlips()
    {
        float radius = (radarArea.rect.width * 0.5f) - (enemyBlipPrefab.rect.width * 0.5f);
        if (radius <= 0f) radius = radarArea.rect.width * 0.5f;

        float playerYaw = rotateWithPlayer ? -playerShip.eulerAngles.y : 0f;
        Quaternion yawRotation = Quaternion.Euler(0f, playerYaw, 0f);

        for (int i = 0; i < trackedEnemies.Count; i++)
        {
            ShipStats enemy = trackedEnemies[i];
            RectTransform blip = enemyBlips[i];

            if (enemy == null || enemy.currentHealth <= 0f || !enemy.gameObject.activeInHierarchy)
            {
                blip.gameObject.SetActive(false);
                continue;
            }

            Vector3 deltaWorld = enemy.transform.position - playerShip.position;
            deltaWorld.y = 0f;

            if (rotateWithPlayer)
            {
                deltaWorld = yawRotation * deltaWorld;
            }

            // Normalizamos respecto al alcance máximo del radar
            float normX = deltaWorld.x / radarRange;
            float normZ = deltaWorld.z / radarRange;

            Vector2 radarPos = new Vector2(normX * radius, normZ * radius);
            float distFromCenter = radarPos.magnitude;

            if (distFromCenter > radius)
            {
                if (clampToEdge)
                {
                    radarPos = radarPos.normalized * radius;
                    blip.gameObject.SetActive(true);
                }
                else
                {
                    blip.gameObject.SetActive(false);
                    continue;
                }
            }
            else
            {
                blip.gameObject.SetActive(true);
            }

            blip.anchoredPosition = radarPos;
        }
    }
}