using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private RespawnSystem respawnSystem;

    public int CurrentHealth { get; private set; }

    private void Start()
    {
        CurrentHealth = maxHealth;
        GameManager.Instance.UpdateHpUI(CurrentHealth);
    }

    public void TakeVoidDamage()
    {
        if (GameManager.Instance.IsGameOver || GameManager.Instance.IsLevelComplete)
        {
            return;
        }

        CurrentHealth = Mathf.Max(CurrentHealth - 1, 0);
        GameManager.Instance.UpdateHpUI(CurrentHealth);

        if (CurrentHealth <= 0)
        {
            GameManager.Instance.HandleGameOver();
            return;
        }

        respawnSystem.RespawnPlayer(transform);
    }
}
