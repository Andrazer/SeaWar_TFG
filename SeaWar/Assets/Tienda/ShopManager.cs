using System;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance { get; private set; }

    [Header("Referencias del jugador")]
    public CoinWallet coinWallet;
    public CannonShooter playerCannon;
    [Tooltip("Opcional. Si lo asignas, se le notifica el multiplicador de propulsión al comprar.")]
    public MonoBehaviour playerMovementScript;
    public Rigidbody playerRigidbody;

    [Header("UI de la tienda")]
    public GameObject shopPanel;
    public bool pauseTimeWhenOpen = true;

    [Header("Munición")]
    public int ammoPackCost = 20;
    public int ammoPackAmount = 15;

    [Header("Propulsión")]
    public int propulsionBaseCost = 60;
    public int propulsionCostStep = 40;
    public float propulsionMultiplierStep = 0.15f; // +15% por nivel
    public float maxPropulsionMultiplier = 2.5f;

    [Header("Estado actual")]
    public int propulsionLevel = 0;
    public float propulsionMultiplier = 1f;

    public event Action OnShopUpdated;

    private bool isOpen = false;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (shopPanel != null)
            shopPanel.SetActive(false);
    }

    private void Start()
    {
        AutoFindPlayerRefs();
        SubscribeWallet();
        OnShopUpdated?.Invoke();
    }

    private void OnDestroy()
    {
        if (coinWallet != null)
            coinWallet.OnCoinsChanged -= HandleCoinsChanged;
    }

    private void SubscribeWallet()
    {
        if (coinWallet == null) return;
        coinWallet.OnCoinsChanged -= HandleCoinsChanged;
        coinWallet.OnCoinsChanged += HandleCoinsChanged;
    }

    private void HandleCoinsChanged(int _)
    {
        OnShopUpdated?.Invoke();
    }

    private void AutoFindPlayerRefs()
    {
        if (playerCannon == null || coinWallet == null || playerRigidbody == null)
        {
            ShipStats[] all = FindObjectsByType<ShipStats>(FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].isPlayer)
                {
                    if (coinWallet == null) coinWallet = all[i].GetComponent<CoinWallet>();
                    if (playerRigidbody == null) playerRigidbody = all[i].GetComponent<Rigidbody>();
                    if (playerCannon == null) playerCannon = all[i].GetComponentInChildren<CannonShooter>();
                    break;
                }
            }
        }

        SubscribeWallet();
    }

    public void ToggleShop()
    {
        if (isOpen) CloseShop();
        else OpenShop();
    }

    public void OpenShop()
    {
        if (isOpen) return;
        AutoFindPlayerRefs();

        isOpen = true;
        if (shopPanel != null) shopPanel.SetActive(true);

        if (pauseTimeWhenOpen)
        {
            previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
        }

        OnShopUpdated?.Invoke();
    }

    public void CloseShop()
    {
        if (!isOpen) return;

        isOpen = false;
        if (shopPanel != null) shopPanel.SetActive(false);

        if (pauseTimeWhenOpen)
            Time.timeScale = previousTimeScale;
    }

    public int GetPropulsionCost() => propulsionBaseCost + propulsionLevel * propulsionCostStep;

    public bool BuyAmmoPack()
    {
        AutoFindPlayerRefs();
        if (coinWallet == null || playerCannon == null) return false;
        if (playerCannon.currentAmmo >= playerCannon.maxAmmo) return false;
        if (coinWallet.Coins < ammoPackCost) return false;

        if (!coinWallet.TrySpendCoins(ammoPackCost)) return false;

        playerCannon.AddAmmo(ammoPackAmount);
        OnShopUpdated?.Invoke();
        return true;
    }

    public bool BuyPropulsionUpgrade()
    {
        AutoFindPlayerRefs();
        int cost = GetPropulsionCost();
        if (coinWallet == null) return false;
        if (propulsionMultiplier >= maxPropulsionMultiplier) return false;
        if (coinWallet.Coins < cost) return false;

        if (!coinWallet.TrySpendCoins(cost)) return false;

        propulsionLevel++;
        propulsionMultiplier = Mathf.Min(
            maxPropulsionMultiplier,
            1f + propulsionLevel * propulsionMultiplierStep
        );

        ApplyPropulsionToPlayer();
        OnShopUpdated?.Invoke();
        return true;
    }

    private void ApplyPropulsionToPlayer()
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.SendMessage(
                "SetPropulsionMultiplier",
                propulsionMultiplier,
                SendMessageOptions.DontRequireReceiver
            );
        }
    }
}