using TMPro;
using UnityEngine;

public class MissileDisplay : MonoBehaviour
{
    public MissileLauncher playerMissiles;
    public TextMeshProUGUI missileText;

    void Start()
    {
        if (missileText == null)
            missileText = GetComponent<TextMeshProUGUI>();

        if (playerMissiles == null)
        {
            foreach (ShipStats ship in FindObjectsByType<ShipStats>(FindObjectsSortMode.None))
            {
                if (ship.isPlayer)
                {
                    playerMissiles = ship.GetComponentInChildren<MissileLauncher>();
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (playerMissiles != null && missileText != null)
        {
            missileText.text = playerMissiles.RemainingMissiles.ToString();
        }
    }
}