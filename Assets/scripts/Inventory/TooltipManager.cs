using UnityEngine;
using TMPro;
using UnityEngine.UI; // Cần thư viện này để chỉnh Layout

public class TooltipManager : MonoBehaviour
{
    public static TooltipManager Instance;

    [Header("UI References")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI weightText;

    private RectTransform rectTransform; // Biến để chỉnh vị trí

    private void Awake()
    {
        if (Instance == null) Instance = this;
        rectTransform = tooltipPanel.GetComponent<RectTransform>();
    }

    private void Start()
    {
        tooltipPanel.SetActive(false);
    }

    private void Update()
    {
        if (tooltipPanel.activeSelf)
        {
            // Cập nhật vị trí theo chuột
            // Bạn có thể chỉnh số (15, -15) này nhỏ lại nếu thấy nó bay xa quá
            Vector2 mousePos = Input.mousePosition;
            transform.position = mousePos + new Vector2(15f, -15f);

            // LOGIC CHỐNG TRÀN MÀN HÌNH (Nâng cao)
            // Code này giúp tooltip không bị thò ra ngoài màn hình nếu chuột ở sát lề phải/dưới
            float pivotX = mousePos.x / Screen.width;
            float pivotY = mousePos.y / Screen.height;
            rectTransform.pivot = new Vector2(pivotX, pivotY);
        }
    }

    public void ShowTooltip(ItemData item)
    {
        tooltipPanel.SetActive(true);

        // 1. Gán nội dung
        nameText.text = item.itemName;
        descriptionText.text = item.description;

        string stats = "Khối lượng: " + item.weight + "kg\n";

        if (item is ConsumableData)
        {
            ConsumableData potion = (ConsumableData)item;
            stats += "Hồi máu: <color=green>+" + potion.healthRestore + "</color>";
        }
        else if (item is WeaponData)
        {
            WeaponData weapon = (WeaponData)item;
            stats += "Sát thương: <color=red>" + weapon.damage + "</color>\n";
            stats += "Tốc độ bắn: " + weapon.fireRate + "s\n";
            if (weapon.bulletPrefab != null) stats += "Đạn: " + weapon.bulletPrefab.name;
        }
        else if (item is ArmorData) // Thêm hiển thị cho Giày/Giáp
        {
            ArmorData armor = (ArmorData)item;
            if (armor.defense > 0) stats += "Giáp: " + armor.defense + "\n";
            if (armor.moveSpeedBonus > 0) stats += "Tốc chạy: +" + (armor.moveSpeedBonus * 100) + "%\n";
            if (armor.isSwampImmune) stats += "<color=yellow>★ Kháng Đầm Lầy</color>";
        }

        weightText.text = stats;

        // 2. ÉP KHUNG CO GIÃN NGAY LẬP TỨC (Fix lỗi khung bị lệch)
        // Lệnh này bắt buộc Unity tính toán lại kích thước ContentSizeFitter ngay bây giờ
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
    }

    public void HideTooltip()
    {
        tooltipPanel.SetActive(false);
    }
}