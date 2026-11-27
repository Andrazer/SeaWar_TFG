using UnityEngine;
using UnityEngine.UI;

public class ShipHealthBar : MonoBehaviour
{
    [Header("Objetivo")]
    public ShipStats targetShip;

    [Header("Elementos UI (asigna Slider o Fill Image)")]
    public Slider healthSlider;
    public Image fillImage;

    [Header("Barra flotante opcional")]
    public bool faceCamera = false;
    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Start()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        if (targetShip != null)
        {
            targetShip.OnHealthChanged -= UpdateBar;
        }
    }

    private void LateUpdate()
    {
        if (faceCamera && mainCam != null)
        {
            transform.LookAt(transform.position + mainCam.transform.forward);
        }
    }

    private void Subscribe()
    {
        if (targetShip == null) return;

        targetShip.OnHealthChanged -= UpdateBar;
        targetShip.OnHealthChanged += UpdateBar;
        UpdateBar(targetShip.currentHealth, targetShip.maxHealth);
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
        {
            fillImage.fillAmount = ratio;
        }
    }
}