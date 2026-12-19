using System;
using UnityEngine;

public class CoinWallet : MonoBehaviour
{
    [SerializeField] private int coins = 0;

    public int Coins => coins;
    public event Action<int> OnCoinsChanged;

    public void AddCoins(int amount)
    {
        if (amount <= 0) return;
        coins += amount;
        OnCoinsChanged?.Invoke(coins);
    }

    public bool TrySpendCoins(int cost)
    {
        if (cost < 0) return false;
        if (coins < cost) return false;

        coins -= cost;
        OnCoinsChanged?.Invoke(coins);
        return true;
    }
}