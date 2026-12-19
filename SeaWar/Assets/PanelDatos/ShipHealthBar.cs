using UnityEngine;
using UnityEngine.UI;

public class ShipHealthBar : MonoBehaviour
{
    [Header("Objetivo")]
    public ShipStats targetShip;

    [Header("Elementos UI")]
    public GameObject barVisualRoot; // Asigna aquí el Canvas o el padre de la barra (NO el objeto del script si va a ocultarse)
    public Slider healthSlider;
    public Image fillImage;

    [Header("Colores por bando")]
    public bool applyFactionColors = true;
    public Color playerColor = new Color(0.2f, 0.85f, 0.35f);
    public Color enemyColor = new Color(0.9f, 0.25f, 0.25f);
    public Color bossColor = new Color(0.95f, 0.65f, 0.1f);
    public bool isBoss = false;

    [Header("Barra flotante opcional")]
    public bool followTarget = true;
    public Vector3 worldOffset = new Vector3(0f, 7f, 0f);
    public bool faceCamera = true;
    public bool hideWhenDead = true;
    public bool hideWhenFull = false;

    private Camera mainCam;

    private void Awake()
    {
        if (targetShip == null)
            targetShip = GetComponentInParent<ShipStats>();

        if (barVisualRoot == null && healthSlider != null)
            barVisualRoot = healthSlider.gameObject;

        mainCam = Camera.main;
        ApplyFactionColor();
    }

    private void OnEnable() => Subscribe();
    private void Start() => Subscribe();
    private void OnDisable() => Unsubscribe();

    private void LateUpdate()
    {
        if (targetShip == null) return;

        if (followTarget)
            transform.position = targetShip.transform.position + worldOffset;

        if (faceCamera)
        {
            if (mainCam == null) mainCam = Camera.main;
            if (mainCam != null)
            {
                Vector3 dir = transform.position - mainCam.transform.position;
                if (dir.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.LookRotation(dir);
            }
        }
    }

    private void Subscribe()
    {
        if (targetShip == null) return;

        Unsubscribe();
        targetShip.OnHealthChanged += UpdateBar;
        targetShip.OnShipDestroyed += HandleShipDestroyed;
        ApplyFactionColor();
        UpdateBar(targetShip.currentHealth, targetShip.maxHealth);
    }

    private void Unsubscribe()
    {
        if (targetShip == null) return;

        targetShip.OnHealthChanged -= UpdateBar;
        targetShip.OnShipDestroyed -= HandleShipDestroyed;
    }

    private void ApplyFactionColor()
    {
        if (!applyFactionColors || fillImage == null || targetShip == null) return;

        if (isBoss) fillImage.color = bossColor;
        else if (targetShip.isPlayer) fillImage.color = playerColor;
        else fillImage.color = enemyColor;
    }

    private void HandleShipDestroyed(ShipStats deadShip)
    {
        UpdateBar(0f, targetShip != null ? targetShip.maxHealth : 1f);
        SetVisualActive(!hideWhenDead);
    }

    public void UpdateBar(float current, float max)
    {
        float ratio = max > 0f ? Mathf.Clamp01(current / max) : 0f;

        if (healthSlider != null)
        {
            healthSlider.maxValue = max;
            healthSlider.value = current;
        }

        if (fillImage != null)
            fillImage.fillAmount = ratio;

        if (hideWhenDead && current <= 0f)
        {
            SetVisualActive(false);
            return;
        }

        if (hideWhenFull && current >= max)
        {
            SetVisualActive(false);
            return;
        }

        SetVisualActive(true);
    }

    private void SetVisualActive(bool active)
    {
        if (barVisualRoot != null && barVisualRoot.activeSelf != active)
            barVisualRoot.SetActive(active);
    }
}