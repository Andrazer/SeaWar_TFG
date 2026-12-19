using System;
using UnityEngine;

public class RadarRewardMarker : MonoBehaviour
{
    public static event Action<RadarRewardMarker> OnMarkerRegistered;
    public static event Action<RadarRewardMarker> OnMarkerUnregistered;

    [Header("Ajuste de radar")]
    public Color markerColor = new Color(1f, 0.82f, 0.15f, 1f);
    public float markerScale = 1f;
    [Tooltip("Opcional: icono específico si quieres distinguirlo de otros puntos")]
    public Sprite customIcon;

    private void OnEnable()
    {
        OnMarkerRegistered?.Invoke(this);
    }

    private void OnDisable()
    {
        OnMarkerUnregistered?.Invoke(this);
    }
}