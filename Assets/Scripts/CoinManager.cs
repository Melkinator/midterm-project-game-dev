using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    [Header("Coin UI")]
    [SerializeField] private TMP_Text coinText;

    private int currentCoins = 0;
    private int totalCoins = 0;

    private bool coinsBanked = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
    }

    private void Start()
    {
        UpdateCoinUI();
    }

    public void AddCoin(int amount)
    {
        currentCoins += amount;

        UpdateCoinUI();
    }

    public void BankCoins()
    {
        if (coinsBanked)
            return;

        totalCoins += currentCoins;

        PlayerPrefs.SetInt("TotalCoins", totalCoins);
        PlayerPrefs.Save();

        coinsBanked = true;
    }

    private void UpdateCoinUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + currentCoins;
        }
    }

    public int GetCurrentCoins()
    {
        return currentCoins;
    }

    public int GetTotalCoins()
    {
        return totalCoins;
    }
}