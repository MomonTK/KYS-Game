using UnityEngine;

[CreateAssetMenu(fileName = "New Consumable", menuName = "Inventory/Consumable (Máu/Thức ăn)")]
public class ConsumableData : ItemData // Đổi tên class tại đây
{
    [Header("Chỉ số hồi phục")]
    public float healthRestore;
}