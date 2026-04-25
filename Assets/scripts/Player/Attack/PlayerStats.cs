using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Chỉ số nhân vật")]
    public float totalDefense;
    public float moveSpeedModifier = 1f;
    public float visionRadius = 10f;

    [Header("Trạng thái môi trường")]
    public bool isImmuneToSwamp = false; // <--- Biến mới: Có đang kháng đầm lầy không?

    [Header("Vũ khí")]
    public WeaponData currentWeapon;

    [Header("Tham chiếu Slot UI")]
    public EquipmentSlot feetSlot;    // Ô Giày (Nhớ đổi tên Slot cũ thành cái này hoặc kéo lại)
    public EquipmentSlot bodySlot;
    public EquipmentSlot weaponSlot1;
    public EquipmentSlot weaponSlot2;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void CalculateStats()
    {
        // 1. Reset tất cả về mặc định trước khi tính
        totalDefense = 0;
        moveSpeedModifier = 1f;
        visionRadius = 10f;
        currentWeapon = null;
        isImmuneToSwamp = false; // Mặc định là KHÔNG kháng

        // 2. TÍNH TOÁN GIÀY (FEET SLOT)
        if (HasItem(feetSlot))
        {
            ArmorData boots = GetItemData(feetSlot) as ArmorData;

            if (boots != null)
            {
                totalDefense += boots.defense;
                moveSpeedModifier += boots.moveSpeedBonus; // Cộng tốc chạy thường

                // KIỂM TRA Ô TÍCH "KHÁNG ĐẦM LẦY"
                if (boots.isSwampImmune)
                {
                    isImmuneToSwamp = true; // Bật chế độ "Đi xuyên bùn"
                }
            }
        }

        // 3. TÍNH GIÁP (BODY SLOT)
        if (HasItem(bodySlot))
        {
            ArmorData armor = GetItemData(bodySlot) as ArmorData;
            if (armor != null)
            {
                totalDefense += armor.defense;
                moveSpeedModifier -= armor.speedPenalty;
            }
        }

        // 4. TÍNH VŨ KHÍ
        if (HasItem(weaponSlot1))
        {
            WeaponData wp = GetItemData(weaponSlot1) as WeaponData;
            if (wp != null)
            {
                currentWeapon = wp;
                // [MỚI] Súng nặng làm chậm nhân vật
                moveSpeedModifier -= wp.weightPenalty;
                // [MỚI] Súng ngắm tăng tầm nhìn
                visionRadius += wp.visionBonus;
            }
        }
        else if (HasItem(weaponSlot2))
        {
            WeaponData wp = GetItemData(weaponSlot2) as WeaponData;
            if (wp != null)
            {
                currentWeapon = wp;
                // [MỚI] Súng nặng làm chậm nhân vật
                moveSpeedModifier -= wp.weightPenalty;
                // [MỚI] Súng ngắm tăng tầm nhìn
                visionRadius += wp.visionBonus;
            }
        }

        Debug.Log($"Đã tính Stats: Tốc độ={moveSpeedModifier}, Kháng bùn={isImmuneToSwamp}");
    }

    // --- Các hàm tiện ích giữ nguyên ---
    bool HasItem(EquipmentSlot slot)
    {
        if (slot == null || InventoryManager.Instance == null) return false;
        int index = slot.slotIndex;
        if (index < 0 || index >= InventoryManager.Instance.inventory.Length) return false;
        return InventoryManager.Instance.inventory[index] != null;
    }

    ItemData GetItemData(EquipmentSlot slot)
    {
        return InventoryManager.Instance.inventory[slot.slotIndex].data;
    }
}