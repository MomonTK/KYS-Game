using UnityEngine;
using System.Collections.Generic;

public class LootChest : MonoBehaviour
{
    [Header("Cài đặt Animation & Dữ liệu")]
    public Animator anim;
    public List<InventoryItem> chestItems = new List<InventoryItem>();

    private bool playerInRange = false;
    private bool isOpen = false;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.Tab))
        {
            Debug.Log("LootChest: Đã bấm Tab! Đang xử lý...");
            if (!isOpen)
            {
                OpenChest();
            }
            else
            {
                CloseChest();
            }
        }
    }

    void OpenChest()
    {
        Debug.Log("LootChest: Gọi hàm OpenChest");
        isOpen = true;

        if (anim != null) anim.SetTrigger("open");

        // Mở UI Rương
        if (ChestUI.Instance != null)
        {
            ChestUI.Instance.Open(this);
        }

        // [SỬA] Gọi hàm chuyên dụng bên InventoryManager để tránh xung đột
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OpenInventoryForLooting();
        }
    }


    void CloseChest()
    {
        Debug.Log("LootChest: Gọi hàm CloseChest");
        isOpen = false;

        if (anim != null) anim.SetTrigger("close");

        if (ChestUI.Instance != null)
        {
            ChestUI.Instance.Close();
        }

        // [SỬA] Báo cho Inventory biết là đã loot xong
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.CloseInventoryFromLooting();
        }
    }

    // Trong LootChest.cs

    // Hàm nhận đồ từ Kho đồ chuyển sang
    public void AddItemToChest(ItemData data, int amount)
    {
        // 1. Check xem đồ có stack được không
        if (data.isStackable)
        {
            foreach (var item in chestItems)
            {
                if (item.data == data)
                {
                    item.AddToStack(amount);
                    ChestUI.Instance.RefreshUI(); // Refresh ngay
                    return;
                }
            }
        }

        // 2. Nếu không stack hoặc chưa có -> Tạo mới
        InventoryItem newItem = new InventoryItem(data, amount);
        chestItems.Add(newItem);
        ChestUI.Instance.RefreshUI(); // Refresh ngay
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("LootChest: Player đã vào vùng rương");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("LootChest: Player đã rời vùng rương");
            if (isOpen) CloseChest();
        }
    }

    public void RemoveItem(InventoryItem itemToRemove)
    {
        if (chestItems.Contains(itemToRemove))
        {
            chestItems.Remove(itemToRemove);
        }
    }
}