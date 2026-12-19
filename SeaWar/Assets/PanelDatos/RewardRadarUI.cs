using System.Collections.Generic;
using UnityEngine;

public class RewardRadarUI : MonoBehaviour
{
    [Header("Referencias de Escena y UI")]
    [Tooltip("Barco del jugador (UserShip)")]
    public Transform playerShip;
    [Tooltip("Contenedor RectTransform del radar en el Canvas")]
    public RectTransform radarArea;
    [Tooltip("Prefab UI (Image / RectTransform) para cada recompensa")]
    public RectTransform rewardBlipPrefab;

    [Header("Ajustes del Radar")]
    [Tooltip("Distancia máxima en el mundo que muestra el radar")]
    public float radarRange = 150f;
    [Tooltip("Si es true, arriba en el radar apunta hacia donde mira UserShip")]
    public bool rotateWithPlayer = true;
    [Tooltip("Si es true, mantiene los iconos dentro del radio del radar; si es false, los oculta fuera de rango")]
    public bool clampToEdge = true;
    [Tooltip("Intervalo en segundos para refrescar la lista de recompensas")]
    public float refreshRewardsInterval = 0.5f;

    private readonly List<RadarRewardMarker> trackedRewards = new List<RadarRewardMarker>();
    private readonly List<RectTransform> rewardBlips = new List<RectTransform>();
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

        RefreshRewardList();
    }

    private void Update()
    {
        if (playerShip == null || radarArea == null || rewardBlipPrefab == null)
            return;

        refreshTimer += Time.deltaTime;
        if (refreshTimer >= refreshRewardsInterval)
        {
            refreshTimer = 0f;
            RefreshRewardList();
        }

        SyncBlipCount();
        UpdateBlips();
    }

    private void RefreshRewardList()
    {
        trackedRewards.Clear();
        RadarRewardMarker[] allMarkers = FindObjectsByType<RadarRewardMarker>(FindObjectsSortMode.None);

        foreach (RadarRewardMarker marker in allMarkers)
        {
            if (marker != null && marker.gameObject.activeInHierarchy)
            {
                trackedRewards.Add(marker);
            }
        }
    }

    private void SyncBlipCount()
    {
        while (rewardBlips.Count < trackedRewards.Count)
        {
            RectTransform blip = Instantiate(rewardBlipPrefab, radarArea);
            blip.gameObject.SetActive(true);
            rewardBlips.Add(blip);
        }

        while (rewardBlips.Count > trackedRewards.Count)
        {
            int lastIndex = rewardBlips.Count - 1;
            if (rewardBlips[lastIndex] != null)
            {
                Destroy(rewardBlips[lastIndex].gameObject);
            }
            rewardBlips.RemoveAt(lastIndex);
        }
    }

    private void UpdateBlips()
    {
        float radius = (radarArea.rect.width * 0.5f) - (rewardBlipPrefab.rect.width * 0.5f);
        if (radius <= 0f) radius = radarArea.rect.width * 0.5f;

        float playerYaw = rotateWithPlayer ? -playerShip.eulerAngles.y : 0f;
        Quaternion yawRotation = Quaternion.Euler(0f, playerYaw, 0f);

        for (int i = 0; i < trackedRewards.Count; i++)
        {
            RadarRewardMarker reward = trackedRewards[i];
            RectTransform blip = rewardBlips[i];

            if (reward == null || !reward.gameObject.activeInHierarchy)
            {
                blip.gameObject.SetActive(false);
                continue;
            }

            Vector3 deltaWorld = reward.transform.position - playerShip.position;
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