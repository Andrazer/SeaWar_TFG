using TMPro;
using UnityEngine;

public class PropulsionDisplay : MonoBehaviour
{
    public ShipStats playerStats;
    public TextMeshProUGUI propulsionText;

    [Tooltip("Si está activo, muestra el % de integridad de propulsión (PropulsionRatio). Si no, el multiplicador de ShopManager.")]
    public bool showRatioPercentage = true;

    void Start()
    {
        if (propulsionText == null)
            propulsionText = GetComponent<TextMeshProUGUI>();

        if (playerStats == null)
        {
            foreach (ShipStats ship in FindObjectsByType<ShipStats>(FindObjectsSortMode.None))
            {
                if (ship.isPlayer)
                {
                    playerStats = ship;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (propulsionText == null) return;

        if (showRatioPercentage && playerStats != null)
        {
            propulsionText.text = $"{Mathf.RoundToInt(playerStats.PropulsionRatio * 100f)}%";
        }
        else if (ShopManager.Instance != null)
        {
            propulsionText.text = $"x{ShopManager.Instance.propulsionMultiplier:0.00}";
        }
    }
}