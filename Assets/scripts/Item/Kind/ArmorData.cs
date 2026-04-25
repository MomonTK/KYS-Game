using UnityEngine;

[CreateAssetMenu(fileName = "New Armor", menuName = "Inventory/Armor")]
public class ArmorData : ItemData
{
    [Header("Chỉ số phòng thủ")]
    public float defense;       // Giáp ảo
    public float speedPenalty;  // Trừ tốc chạy (cho Giáp nặng)

    [Header("Chỉ số Giày")]
    public float moveSpeedBonus; // Cộng tốc chạy cơ bản (Ví dụ: 0.5)

    [Header("Tính năng đặc biệt")]
    [Tooltip("Tích vào nếu giày này giúp đi nhanh trong đầm lầy")]
    public bool isSwampImmune;   // <--- Ô TÍCH BẠN CẦN (Kháng đầm lầy)

    public void OnValidate()
    {
        // Tự động gán loại là Boots hoặc Armor tùy bạn, ở đây ta chỉnh tay trong Editor cho chắc
    }
}