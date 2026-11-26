using UnityEngine;

public class ShipPartPickup : MonoBehaviour
{
    [SerializeField] private ShipPartType shipPartType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (TryGetComponent<PlayerAttack>(out PlayerAttack player))
            {
                player.Inventory.AddShipPart(shipPartType);
            }
            Destroy(gameObject);
        }
    }
}
