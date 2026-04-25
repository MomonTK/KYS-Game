using UnityEngine;

[CreateAssetMenu(fileName = "New Attachment", menuName = "Inventory/Attachment")]
public class AttachmentData : ItemData
{
    [Header("Loại phụ kiện")]
    public AttachmentType attachmentType; // Ví dụ: Scope, Muzzle...

    [Header("Chỉ số cộng thêm")]
    [Tooltip("Giảm độ giật (%)")]
    public float recoilReduction;

    [Tooltip("Tăng tầm nhìn/Zoom (m)")]
    public float visionBonus;

    [Tooltip("Tăng sức chứa đạn (Chỉ dùng cho Magazine)")]
    public int magazineBonus;

    [Tooltip("Giảm thời gian thay đạn (%)")]
    public float reloadSpeedBonus;

    public void OnValidate()
    {
        // Tự động gán Item Type là Attachment để phân biệt với Súng/Giáp
        itemType = ItemType.Attachment;
    }
}