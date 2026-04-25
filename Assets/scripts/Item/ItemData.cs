using UnityEngine;

// Định nghĩa các loại đồ khớp với các ô trên màn hình
public enum ItemType
{
    Resource,   // Nguyên liệu (Gỗ, Sắt...) - Không lắp vào đâu cả
    Consumable, // Máu, Thức ăn -> Lắp vào ô "Hồi máu"

    // --- CÁC LOẠI TRANG BỊ ---
    Weapon,     // Súng chính (AK, Shotgun...)
    Melee,      // Cận chiến (Dao, Rìu...) -> Lắp ô "Cận chiến"
    Boots,     // 
    Armor,      // Giáp
    Backpack,   // Balo

    Trap,       // Bẫy (Chông, Mìn...) -> Lắp ô "Bẫy tự chế"
    Grenade,     // Bom/Lựu đạn -> Lắp ô "Bom"

    Attachment
}

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Thông tin chung")]
    public string itemName;
    public Sprite icon;
    public Sprite categoryIcon;
    public ItemType itemType;
    public bool isStackable;
    [TextArea] public string description;
    public float weight;
}