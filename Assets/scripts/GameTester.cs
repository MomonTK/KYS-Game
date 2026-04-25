using UnityEngine;

public class GameTester : MonoBehaviour
{
    [Header("Kéo các món đồ test vào đây")]
    public WeaponData testWeapon1; // Kéo file AK47 hoặc Glock vào
    public ArmorData testArmor;    // Kéo Giáp vào
    public ItemData testFood;      // Kéo Máu vào
    public AttachmentData testAttachment;      // Kéo Máu vào

    private void Update()
    {
        // Bấm nút T để thêm đồ vào kho
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (InventoryManager.Instance != null)
            {
                if (testWeapon1 != null) InventoryManager.Instance.AddItem(testWeapon1);
                if (testArmor != null) InventoryManager.Instance.AddItem(testArmor);
                if (testFood != null) InventoryManager.Instance.AddItem(testFood);
                if (testAttachment != null) InventoryManager.Instance.AddItem(testAttachment);

                Debug.Log("Đã thêm đồ test vào kho!");
            }
        }
    }
}