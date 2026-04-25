using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Inventory/Weapon")]
public class WeaponData : ItemData
{
    // ... (Giữ nguyên các biến cũ) ...
    [Header("Cấu hình Slot Phụ Kiện")]
    public List<AttachmentType> supportedAttachments;

    [Header("Chỉ số chiến đấu Gốc")]
    public float damage;
    public float fireRate;
    public float range;
    public bool isMelee;

    [Header("Chỉ số Súng (Đạn dược)")]
    public int magazineSize;          // Dung lượng băng đạn (Ví dụ: 30 viên)
    public float reloadTime;          // Thời gian nạp đạn (Ví dụ: 2s)
    public ItemData requiredAmmoItem; // [QUAN TRỌNG] Item đạn cần thiết trong Balo (Ví dụ: Hộp đạn 7.62mm)

    [Header("Đặc tính Súng (Sniper/Heavy)")]
    public float recoilStrength = 0.2f;
    public int penetrationAmount = 1; // 1 = không xuyên, 2 = xuyên 1 người, 999 = xuyên tất cả
    public float weightPenalty = 0f;  // Trọng lượng: Trừ vào tốc độ di chuyển (Ví dụ: 0.2 làm chậm 20%)
    public float visionBonus = 0f;    // Tầm nhìn cộng thêm (Ví dụ: +15 cho Sniper)

    [Header("Visual & Audio")]
    public GameObject bulletPrefab;   // Prefab viên đạn riêng cho súng này
    public AudioClip shootSound;
    public AudioClip reloadSound;     // Âm thanh nạp đạn
    public AudioClip emptySound;      // Âm thanh "tạch tạch" khi hết đạn

    [Header("Hình ảnh hiển thị trên tay")]
    public Sprite inGameSprite;

    public void OnValidate()
    {
        itemType = ItemType.Weapon;
    }
}