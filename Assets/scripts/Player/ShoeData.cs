using UnityEngine;

[CreateAssetMenu(fileName = "New Shoe", menuName = "Inventory/Shoe")]
public class ShoeData : ItemData
{
    [Header("Hình ảnh Giày (In-game)")]
    // Hình này sẽ đè lên hình chân gốc
    public Sprite legSprite;

    [Header("Chỉ số Giày")]
    public float moveSpeedBonus;

    public void OnValidate()
    {
        // SỬ DỤNG ĐÚNG LOẠI BOOTS CỦA BẠN
        itemType = ItemType.Boots;
    }
}