using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    [SerializeField] private TMP_Text coinText;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;

    [Header("Level Complete")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text levelCompletePanelTitle;
    [SerializeField] private TMP_Text levelCompleteCoins;

    [Header("Settings")]
    [SerializeField] private int targetCoin = 3;

    private int coinCount = 0;
    private int gemCount = 0;
    private int totalCoins = 0;

    private bool isGameOver = false;

    private Vector3 playerPosition;

    private void Awake()
    {
        instance = this;

        Application.targetFrameRate = 60;
    }

    private void Start()
    {
        // Hide panel saat game mulai
        levelCompletePanel.SetActive(false);

        UpdateGUI();

        UIManager.instance.fadeFromBlack = true;

        playerPosition = playerController.transform.position;

        FindTotalPickups();
    }

    // =========================
    // COIN
    // =========================

    public void IncrementCoinCount()
    {
        coinCount++;

        UpdateGUI();

        // Trigger level complete
        if (coinCount >= targetCoin)
        {
            LevelComplete();
        }
    }

    public void IncrementGemCount()
    {
        gemCount++;

        UpdateGUI();
    }

    public bool CanExitLevel()
    {
        return coinCount >= targetCoin;
    }

    private void UpdateGUI()
    {
        coinText.text = coinCount.ToString();
    }

    // =========================
    // FIND TOTAL COINS
    // =========================

    public void FindTotalPickups()
    {
        totalCoins = 0;

        pickup[] pickups = GameObject.FindObjectsOfType<pickup>();

        foreach (pickup pickupObject in pickups)
        {
            if (pickupObject.pt == pickup.pickupType.coin)
            {
                totalCoins++;
            }
        }
    }

    // =========================
    // LEVEL COMPLETE
    // =========================

    public void LevelComplete()
    {
        levelCompletePanel.SetActive(true);

        levelCompletePanelTitle.text = "LEVEL COMPLETE";

        levelCompleteCoins.text =
            "COINS COLLECTED : "
            + coinCount.ToString()
            + " / "
            + totalCoins.ToString();

        // Pause game
        Time.timeScale = 0f;
    }

    // =========================
    // DEATH SYSTEM
    // =========================

    public void Death()
    {
        if (!isGameOver)
        {
            UIManager.instance.DisableMobileControls();

            UIManager.instance.fadeToBlack = true;

            playerController.gameObject.SetActive(false);

            StartCoroutine(DeathCoroutine());

            isGameOver = true;

            Debug.Log("Died");
        }
    }

    public IEnumerator DeathCoroutine()
    {
        yield return new WaitForSeconds(1f);

        playerController.transform.position = playerPosition;

        yield return new WaitForSeconds(1f);

        if (isGameOver)
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(1);
        }
    }
}