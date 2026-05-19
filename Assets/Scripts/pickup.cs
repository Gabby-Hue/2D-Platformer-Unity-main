using UnityEngine;

public class pickup : MonoBehaviour
{
    public enum PickupType
    {
        Coin,
        Gem,
        Health
    }

    [SerializeField] private PickupType pickupType = PickupType.Coin;
    [SerializeField] private GameObject pickupEffect;
    [SerializeField] private CoinManager coinManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (pickupType == PickupType.Coin)
        {
            coinManager.AddCoin();
        }

        if (pickupEffect != null)
        {
            Instantiate(pickupEffect, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
