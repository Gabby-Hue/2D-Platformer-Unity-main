using UnityEngine;

public class FinishSign : MonoBehaviour
{
    [SerializeField] private CoinManager coinManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (coinManager.HasRequiredCoins())
        {
            GameManager.Instance.HandleLevelComplete();
        }
        else
        {
            GameManager.Instance.ShowFinishLockedMessage("Collect all coins first");
        }
    }
}
