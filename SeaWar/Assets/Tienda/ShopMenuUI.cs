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

    [Header("Referencias")]
    public ShopManager shopManager;
    public CoinWallet wallet;
    public ShipStats playerStats;
    public CannonShooter playerShooter;

    [Header("UI de la Tienda (Estado)")]
    public TMP_Text coinsValueText;
    public TMP_Text propulsionValueText;
    public TMP_Text ammoValueText;
    public TMP_Text healthValueText;
    public TMP_Text feedbackText;

    [Header("Botones")]
    public Button buyPropulsionButton;
    public Button buyAmmoButton;
    public Button buyHealthButton;

    [Header("Reparación de casco")]
    public int hullRepairCost = 25;
    public float hullHealAmount = 35f;

    [Header("Reparación de propulsión")]
    public int propulsionRepairCost = 25;
    public float propulsionHealAmount = 35f;

    [Header("Munición (respaldo si no hay ShopManager)")]
    public int fallbackAmmoCost = 20;
    public int fallbackAmmoAmount = 15;

    private bool isShopOpen = false;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        ResolveReferences();
        if (shopPanel != null) shopPanel.SetActive(false);
        isShopOpen = false;
    }

    private void OnEnable()
    {
        ResolveReferences();
        SubscribeEvents();
        RefreshUI();
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void SubscribeEvents()
    {
        if (wallet != null)
        {
            wallet.OnCoinsChanged -= HandleCoinsChanged;
            wallet.OnCoinsChanged += HandleCoinsChanged;
        }
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= HandleStatsChanged;
            playerStats.OnHealthChanged += HandleStatsChanged;
            playerStats.OnPropulsionChanged -= HandleStatsChanged;
            playerStats.OnPropulsionChanged += HandleStatsChanged;
        }
        if (shopManager != null)
        {
            shopManager.OnShopUpdated -= HandleShopUpdated;
            shopManager.OnShopUpdated += HandleShopUpdated;
        }
    }

    private void UnsubscribeEvents()
    {
        if (wallet != null) wallet.OnCoinsChanged -= HandleCoinsChanged;
        if (playerStats != null)
        {
            playerStats.OnHealthChanged -= HandleStatsChanged;
            playerStats.OnPropulsionChanged -= HandleStatsChanged;
        }
        if (shopManager != null) shopManager.OnShopUpdated -= HandleShopUpdated;
    }

    private void Update()
    {
        if (!WasShopKeyPressed()) return;
        if (!isShopOpen && IsAnyBlockingPanelActive()) return;
        ToggleShop();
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
        if (shopManager == null) shopManager = ShopManager.Instance;
        if (wallet == null) wallet = FindFirstObjectByType<CoinWallet>();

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

        if (shopManager != null)
        {
            if (wallet == null) wallet = shopManager.coinWallet;
            if (playerShooter == null) playerShooter = shopManager.playerCannon;
        }
    }

    private void HandleCoinsChanged(int _) { if (isShopOpen) RefreshUI(); }
    private void HandleStatsChanged(float _, float __) { if (isShopOpen) RefreshUI(); }
    private void HandleShopUpdated() { if (isShopOpen) RefreshUI(); }

    public void ToggleShop()
    {
        if (isShopOpen) CloseShop();
        else OpenShop();
    }

    public void OpenShop()
    {
        if (isShopOpen) return;
        ResolveReferences();
        SubscribeEvents();

        isShopOpen = true;
        previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;

        if (shopPanel != null) shopPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SetFeedback("");
        RefreshUI();
    }

    public void CloseShop()
    {
        if (!isShopOpen) return;
        isShopOpen = false;

        if (shopPanel != null) shopPanel.SetActive(false);
        if (hudPanel != null) hudPanel.SetActive(true);

        if (pausePanel == null || !pausePanel.activeInHierarchy)
            Time.timeScale = previousTimeScale;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
    }

    public void BuyHullRepair()
    {
        ResolveReferences();
        if (wallet == null || playerStats == null) return;

        if (playerStats.currentHealth >= playerStats.maxHealth)
        {
            SetFeedback("Casco al máximo");
            return;
        }
        if (!wallet.TrySpendCoins(hullRepairCost))
        {
            SetFeedback("Monedas insuficientes");
            return;
        }

        playerStats.Heal(hullHealAmount);
        SetFeedback($"Casco reparado (+{hullHealAmount:0})");
        RefreshUI();
    }

    public void BuyPropulsionUpgrade()
    {
        ResolveReferences();
        if (wallet == null || playerStats == null) return;

        if (playerStats.currentPropulsion >= playerStats.maxPropulsion)
        {
            SetFeedback("Propulsión al 100%");
            return;
        }
        if (!wallet.TrySpendCoins(propulsionRepairCost))
        {
            SetFeedback("Monedas insuficientes");
            return;
        }

        playerStats.RepairPropulsion(propulsionHealAmount);
        SetFeedback($"Propulsión reparada (+{propulsionHealAmount:0}%)");
        RefreshUI();
    }

    public void BuyAmmo()
    {
        ResolveReferences();
        CannonShooter shooter = shopManager != null && shopManager.playerCannon != null
            ? shopManager.playerCannon
            : playerShooter;

        if (shopManager != null)
        {
            int beforeAmmo = shooter != null ? shooter.currentAmmo : 0;
            shopManager.BuyAmmoPack();
            int afterAmmo = shooter != null ? shooter.currentAmmo : 0;
            SetFeedback(afterAmmo > beforeAmmo
                ? "Munición recargada"
                : "Munición llena o sin monedas");
            RefreshUI();
            return;
        }

        if (wallet == null || shooter == null) return;
        if (!wallet.TrySpendCoins(fallbackAmmoCost))
        {
            SetFeedback("Monedas insuficientes");
            return;
        }

        shooter.AddAmmo(fallbackAmmoAmount);
        SetFeedback($"Munición recargada (+{fallbackAmmoAmount})");
        RefreshUI();
    }

    private void SetFeedback(string message)
    {
        if (feedbackText != null)
            feedbackText.text = message;
    }

    private void RefreshUI()
    {
        int currentCoins = wallet != null ? wallet.Coins : 0;

        if (coinsValueText != null)
            coinsValueText.text = $"{currentCoins}";

        if (healthValueText != null)
            healthValueText.text = playerStats != null
                ? $"{playerStats.currentHealth:0}/{playerStats.maxHealth:0}"
                : "-";

        if (propulsionValueText != null)
            propulsionValueText.text = playerStats != null
                ? $"{Mathf.RoundToInt(playerStats.PropulsionRatio * 100f)}%"
                : "-";

        CannonShooter shooter = shopManager != null && shopManager.playerCannon != null
            ? shopManager.playerCannon
            : playerShooter;

        if (ammoValueText != null)
            ammoValueText.text = shooter != null
                ? (shooter.useAmmoLimit ? $"{shooter.currentAmmo}/{shooter.maxAmmo}" : $"{shooter.currentAmmo}")
                : "-";

        if (buyHealthButton != null)
            buyHealthButton.interactable = wallet != null && playerStats != null &&
                                           currentCoins >= hullRepairCost &&
                                           playerStats.currentHealth < playerStats.maxHealth;

        if (buyPropulsionButton != null)
            buyPropulsionButton.interactable = wallet != null && playerStats != null &&
                                               currentCoins >= propulsionRepairCost &&
                                               playerStats.currentPropulsion < playerStats.maxPropulsion;

        if (buyAmmoButton != null)
        {
            int ammoCost = shopManager != null ? shopManager.ammoPackCost : fallbackAmmoCost;
            bool hasSpace = shooter != null && (!shooter.useAmmoLimit || shooter.currentAmmo < shooter.maxAmmo);
            buyAmmoButton.interactable = wallet != null && shooter != null &&
                                         currentCoins >= ammoCost && hasSpace;
        }
    }
}