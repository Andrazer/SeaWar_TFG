using TMPro;
using UnityEngine;

public class AmmoDisplay : MonoBehaviour
{
    public CannonShooter playerCannon;
    public TextMeshProUGUI ammoText;

    void Start()
    {
        if (ammoText == null)
            ammoText = GetComponent<TextMeshProUGUI>();

        if (playerCannon == null)
        {
            foreach (ShipStats ship in FindObjectsByType<ShipStats>(FindObjectsSortMode.None))
            {
                if (ship.isPlayer)
                {
                    playerCannon = ship.GetComponentInChildren<CannonShooter>();
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (playerCannon != null && ammoText != null)
        {
            ammoText.text = playerCannon.currentAmmo.ToString();
        }
    }
}