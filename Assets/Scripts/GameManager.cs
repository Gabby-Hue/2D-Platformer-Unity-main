using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Managers")]
    [SerializeField] private CoinManager coinManager;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("UI")]
    [SerializeField] private TMP_Text coinCounterText;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text finishMessageText;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject gameOverPanel;

    public bool IsGameOver { get; private set; }
    public bool IsLevelComplete { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (finishMessageText != null) finishMessageText.gameObject.SetActive(false);

        UpdateCoinUI(coinManager.CurrentCoins, coinManager.RequiredCoins);
        UpdateHpUI(playerHealth.CurrentHealth);
    }

    public void UpdateCoinUI(int currentCoins, int requiredCoins)
    {
        if (coinCounterText != null)
        {
            coinCounterText.text = $"Coins: {currentCoins}/{requiredCoins}";
        }
    }

    public void UpdateHpUI(int currentHp)
    {
        if (hpText != null)
        {
            hpText.text = $"HP: {currentHp}";
        }
    }

    public void ShowFinishLockedMessage(string message)
    {
        if (finishMessageText == null || IsGameOver || IsLevelComplete)
        {
            return;
        }

        finishMessageText.text = message;
        finishMessageText.gameObject.SetActive(true);
        CancelInvoke(nameof(HideFinishLockedMessage));
        Invoke(nameof(HideFinishLockedMessage), 1.5f);
    }

    private void HideFinishLockedMessage()
    {
        if (finishMessageText != null)
        {
            finishMessageText.gameObject.SetActive(false);
        }
    }

    public void HandleLevelComplete()
    {
        if (IsGameOver || IsLevelComplete)
        {
            return;
        }

        IsLevelComplete = true;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void HandleGameOver()
    {
        if (IsGameOver || IsLevelComplete)
        {
            return;
        }

        IsGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
