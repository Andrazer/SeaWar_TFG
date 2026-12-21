using TMPro;
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    public CoinWallet playerWallet;
    public TextMeshProUGUI coinText;

    void Start()
    {
        if (coinText == null)
            coinText = GetComponent<TextMeshProUGUI>();

        if (playerWallet == null)
        {
            foreach (ShipStats ship in FindObjectsByType<ShipStats>(FindObjectsSortMode.None))
            {
                if (ship.isPlayer)
                {
                    playerWallet = ship.GetComponent<CoinWallet>();
                    if (playerWallet == null)
                        playerWallet = ship.GetComponentInChildren<CoinWallet>();
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (playerWallet != null && coinText != null)
        {
            coinText.text = playerWallet.Coins.ToString();
        }
    }
}