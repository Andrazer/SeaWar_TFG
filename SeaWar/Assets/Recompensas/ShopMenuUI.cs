using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class ShopMenuUI : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject shopPanel;
    public GameObject hudPanel;
    public GameObject introPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject youWinPanel;

    [Header("Referencias del Jugador")]
    public CoinWallet wallet;
    public ShipStats playerStats;
    public CannonShooter playerShooter;

    [Header("UI de la Tienda")]
    public TMP_Text coinsText;
    public Button repairHullButton;
    public Button repairPropulsionButton;
    public Button buyAmmoButton;

    [Header("Costes y Cantidades")]
    public int hullRepairCost = 25;
    public float hullHealAmount = 35f;

    public int propulsionRepairCost = 25;
    public float propulsionHealAmount = 35f;

    public int ammoCost = 15;
    public int ammoAmount = 10;

    private bool isShopOpen = false;

    private void Start()
    {
        ResolveReferences();
        if (shopPanel != null) shopPanel.SetActive(false);
        isShopOpen = false;
    }

    private void OnEnable()
    {
        ResolveReferences();
        if (wallet != null)
            wallet.OnCoinsChanged += HandleCoinsChanged;
    }

    private void OnDisable()
    {
        if (wallet != null)
            wallet.OnCoinsChanged -= HandleCoinsChanged;
    }

    private void Update()
    {
        if (WasShopKeyPressed())
        {
            if (IsAnyBlockingPanelActive()) return;
            ToggleShop();
        }
    }

    private bool WasShopKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
            return true;
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.T))
            return true;
#endif
        return false;
    }

    private bool IsAnyBlockingPanelActive()
    {
        if (introPanel != null && introPanel.activeInHierarchy) return true;
        if (pausePanel != null && pausePanel.activeInHierarchy) return true;
        if (gameOverPanel != null && gameOverPanel.activeInHierarchy) return true;
        if (youWinPanel != null && youWinPanel.activeInHierarchy) return true;
        return false;
    }

    private void ResolveReferences()
    {
        if (wallet == null)
            wallet = FindFirstObjectByType<CoinWallet>();

        if (playerStats == null)
        {
            ShipStats[] ships = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
            foreach (ShipStats s in ships)
            {
                if (s != null && s.isPlayer)
                {
                    playerStats = s;
                    break;
                }
            }
        }

        if (playerShooter == null && playerStats != null)
            playerShooter = playerStats.GetComponentInChildren<CannonShooter>();
    }

    private void HandleCoinsChanged(int _)
    {
        if (isShopOpen)
            RefreshUI();
    }

    public void ToggleShop()
    {
        if (isShopOpen)
            CloseShop();
        else
            OpenShop();
    }

    public void OpenShop()
    {
        ResolveReferences();
        isShopOpen = true;

        if (shopPanel != null) shopPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);

        Time.timeScale = 0f;
        RefreshUI();
    }

    public void CloseShop()
    {
        isShopOpen = false;

        if (shopPanel != null) shopPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        Time.timeScale = 1f;
    }

    public void BuyHullRepair()
    {
        if (wallet == null || playerStats == null) return;
        if (playerStats.currentHealth >= playerStats.maxHealth) return;
        if (!wallet.TrySpendCoins(hullRepairCost)) return;

        playerStats.Heal(hullHealAmount);
        RefreshUI();
    }

    public void BuyPropulsionRepair()
    {
        if (wallet == null || playerStats == null) return;
        if (playerStats.currentPropulsion >= playerStats.maxPropulsion) return;
        if (!wallet.TrySpendCoins(propulsionRepairCost)) return;

        playerStats.currentPropulsion = Mathf.Min(
            playerStats.maxPropulsion,
            playerStats.currentPropulsion + propulsionHealAmount
        );
        RefreshUI();
    }

    public void BuyAmmo()
    {
        if (wallet == null || playerShooter == null) return;
        if (!wallet.TrySpendCoins(ammoCost)) return;

        playerShooter.AddAmmo(ammoAmount);
        RefreshUI();
    }

    private void RefreshUI()
    {
        int currentCoins = wallet != null ? wallet.Coins : 0;
        if (coinsText != null)
            coinsText.text = $"Monedas: {currentCoins}";

        if (repairHullButton != null && playerStats != null)
            repairHullButton.interactable = currentCoins >= hullRepairCost && playerStats.currentHealth < playerStats.maxHealth;

        if (repairPropulsionButton != null && playerStats != null)
            repairPropulsionButton.interactable = currentCoins >= propulsionRepairCost && playerStats.currentPropulsion < playerStats.maxPropulsion;

        if (buyAmmoButton != null && playerShooter != null)
            buyAmmoButton.interactable = currentCoins >= ammoCost;
    }
}