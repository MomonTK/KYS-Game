using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData itemData; // Kéo file Súng/Item vào đây

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (itemData == null)
            {
                Debug.LogError("[Pickup] Lỗi: Cục đồ này chưa được gắn ItemData!");
                return;
            }

            Debug.Log($"[Pickup] Người chơi chạm vào: {itemData.itemName}");

            // Gọi hàm AddItem của Manager
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.AddItem(itemData);
                Destroy(gameObject); // Xóa cục đồ trên đất sau khi nhặt
            }
        }
    }
}