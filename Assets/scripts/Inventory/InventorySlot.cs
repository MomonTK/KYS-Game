using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    // [MỚI] Biến này dùng để lưu trữ toàn bộ thông tin món đồ (Data + Số lượng)
    private InventoryItem currentUiItem;

    [Header("UI Components")]
    public Image iconImage;
    public Image typeIconImage;
    public TextMeshProUGUI amountText;
    public GameObject bottomBar;

    public int slotIndex;

    public virtual void Setup(InventoryItem item, InventoryManager manager)
    {
        // [MỚI] Lưu lại item vào biến để dùng sau này (cho hàm GetAmount)
        currentUiItem = item;

        if (item == null || item.data == null)
        {
            ClearSlot();
            return;
        }

        ItemData itemData = item.data;

        // 1. Hiện ảnh chính
        iconImage.sprite = itemData.icon;
        iconImage.gameObject.SetActive(true);

        // 2. Hiện Icon loại
        if (itemData.categoryIcon != null)
        {
            typeIconImage.sprite = itemData.categoryIcon;
            typeIconImage.gameObject.SetActive(true);
        }
        else typeIconImage.gameObject.SetActive(false);

        // 3. Xử lý BottomBar và Co giãn Icon
        if (bottomBar != null)
        {
            bottomBar.SetActive(true);
            float barHeight = bottomBar.GetComponent<RectTransform>().rect.height;
            RectTransform iconRect = iconImage.GetComponent<RectTransform>();

            iconRect.offsetMin = new Vector2(0, barHeight);
            iconRect.offsetMax = Vector2.zero;
        }

        // 4. Xử lý số lượng
        if (amountText != null)
        {
            if (item.stackSize > 1)
            {
                amountText.text = item.stackSize.ToString();
                amountText.gameObject.SetActive(true);
            }
            else amountText.gameObject.SetActive(false);
        }
    }

    // --- HÀM XỬ LÝ KHI THẢ ĐỒ VÀO Ô NÀY (ĐỂ NHẬN ĐỒ TỪ RƯƠNG) ---
    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        ChestSlot chestSlot = droppedObj.GetComponent<ChestSlot>();

        if (chestSlot != null)
        {
            chestSlot.AttemptLootItem();
            return;
        }
    }

    public virtual void ClearSlot()
    {
        // [MỚI] Xóa dữ liệu lưu trữ
        currentUiItem = null;

        iconImage.sprite = null;
        iconImage.gameObject.SetActive(false);

        if (bottomBar != null) bottomBar.SetActive(false);

        RectTransform iconRect = iconImage.GetComponent<RectTransform>();
        iconRect.offsetMin = Vector2.zero;
        iconRect.offsetMax = Vector2.zero;
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        if (currentUiItem != null && currentUiItem.data != null)
            TooltipManager.Instance.ShowTooltip(currentUiItem.data);
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        TooltipManager.Instance.HideTooltip();
    }

    // --- [ĐÃ SỬA] 2 HÀM LẤY DỮ LIỆU CHO CONTEXTUAL DROP ZONE ---
    // Giờ nó lấy từ biến currentUiItem đã được lưu ở trên
    public ItemData GetItemData()
    {
        return (currentUiItem != null) ? currentUiItem.data : null;
    }

    public int GetAmount()
    {
        return (currentUiItem != null) ? currentUiItem.stackSize : 0;
    }
}