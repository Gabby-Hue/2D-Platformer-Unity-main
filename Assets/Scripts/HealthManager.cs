using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
    public int health = 3;

    public Image[] hearts;

    public Sprite fullHeart;
    public Sprite emptyHeart;

    public Transform respawnPoint;

    void Start()
    {
        UpdateHearts();
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            health--;

            UpdateHearts();

            Debug.Log("HP : " + health);

            // respawn
            collision.transform.position = respawnPoint.position;

            // mati
            if (health <= 0)
            {
                Debug.Log("GAME OVER");
            }
        }
    }
}