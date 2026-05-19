using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [SerializeField] private int requiredCoins = 3;

    public int CurrentCoins { get; private set; }
    public int RequiredCoins => requiredCoins;

    private void Start()
    {
        CurrentCoins = 0;
        GameManager.Instance.UpdateCoinUI(CurrentCoins, requiredCoins);
    }

    public void AddCoin(int amount = 1)
    {
        if (amount <= 0 || GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelComplete)
        {
            return;
        }

        CurrentCoins += amount;
        GameManager.Instance.UpdateCoinUI(CurrentCoins, requiredCoins);
    }

    public bool HasRequiredCoins()
    {
        return CurrentCoins >= requiredCoins;
    }
}
