using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    [SerializeField] private Transform currentSpawnPoint;

    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint != null)
        {
            currentSpawnPoint = checkpoint;
        }
    }

    public void RespawnPlayer(Transform player)
    {
        if (player == null || currentSpawnPoint == null)
        {
            return;
        }

        player.position = currentSpawnPoint.position;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
