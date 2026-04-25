using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class EquipmentSlot : InventorySlot, IDropHandler
{
    [Header("Quy định loại đồ")]
    public ItemType allowedType;

    [Header("Các ô phụ kiện con")]
    public List<AttachmentSlot> childAttachmentSlots;

    [Header("UI Highlight")]
    public GameObject highlightOverlay;

    private void Start()
    {
        HideAllAttachmentSlots();
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
    }

    public override void Setup(InventoryItem item, InventoryManager manager)
    {
        base.Setup(item, manager);

        if (bottomBar != null) { bottomBar.SetActive(false); RectTransform r = iconImage.GetComponent<RectTransform>(); r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero; }
        if (PlayerStats.Instance != null) PlayerStats.Instance.CalculateStats();
        if (item.data is WeaponData) UpdateAttachmentVisibility((WeaponData)item.data);

    }

    public override void ClearSlot()
    {
        HideAllAttachmentSlots();
        // LƯU Ý: Không gọi UnequipAllAttachments ở đây để tránh vòng lặp vô tận
        base.ClearSlot();
        if (PlayerStats.Instance != null) PlayerStats.Instance.CalculateStats();
        if (highlightOverlay != null) highlightOverlay.SetActive(false);

        
    }

    // Sửa dòng này: Thêm tham số bool refreshUI = true
    public void UnequipAllAttachments(bool refreshUI = true)
    {
        if (childAttachmentSlots == null) return;
        foreach (var slot in childAttachmentSlots)
        {
            if (slot.gameObject.activeSelf && slot.currentAttachmentItem != null && slot.currentAttachmentItem.data != null)
            {
                // Truyền tiếp tham số refreshUI vào đây
                // Nếu Manager bảo "Im lặng" (false), thì hàm này cũng chuyển false đi
                bool success = InventoryManager.Instance.AddToFirstEmptySlot(slot.currentAttachmentItem, refreshUI);

                if (success) slot.ClearSlot();
            }
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("--- BẮT ĐẦU SỰ KIỆN ONDROP TẠI EQUIPMENT SLOT ---");

        if (eventData.pointerDrag == null) return;
        InventoryDragDrop draggedItem = eventData.pointerDrag.GetComponent<InventoryDragDrop>();
        if (draggedItem == null) return;

        InventorySlot oldSlot = draggedItem.GetComponent<InventorySlot>();
        if (oldSlot == null) return;

        // Log vị trí
        Debug.Log($"[Drop] Kéo từ Slot Index: {oldSlot.slotIndex} -> Vào Slot Index: {slotIndex}");

        if (oldSlot is AttachmentSlot)
        {
            Debug.Log("[Drop] Bị chặn: Không cho kéo từ AttachmentSlot.");
            draggedItem.ResetIconPosition();
            return;
        }

        int oldIndex = oldSlot.slotIndex;
        if (oldIndex < 0 || oldIndex >= InventoryManager.Instance.inventory.Length)
        {
            Debug.LogError($"[Drop] Lỗi Index: {oldIndex} nằm ngoài mảng Inventory!");
            return;
        }

        InventoryItem itemComing = InventoryManager.Instance.inventory[oldIndex];

        // 1. Kiểm tra null
        if (itemComing == null || itemComing.data == null)
        {
            Debug.Log("[Drop] Lỗi: Item kéo đến bị Null hoặc Data Null.");
            draggedItem.ResetIconPosition();
            return;
        }

        Debug.Log($"[Drop] Item đang kéo đến: {itemComing.data.itemName} (Loại: {itemComing.data.itemType})");
        Debug.Log($"[Drop] Ô này yêu cầu loại: {allowedType}");

        // 2. Kiểm tra đúng loại Súng
        if (itemComing.data.itemType != allowedType)
        {
            Debug.LogWarning("[Drop] Sai loại! Hủy bỏ.");
            draggedItem.ResetIconPosition();
            return;
        }

        // 3. THỰC HIỆN TRÁO ĐỔI
        Debug.Log("[Drop] Hợp lệ. Chuẩn bị gọi SwapItems...");

        draggedItem.ResetIconPosition();

        // Gọi Swap
        InventoryManager.Instance.SwapItems(oldIndex, slotIndex);

        if (PlayerStats.Instance != null) PlayerStats.Instance.CalculateStats();

        Debug.Log("--- KẾT THÚC ONDROP ---");
    }

    // --- CÁC HÀM HIỂN THỊ GIỮ NGUYÊN ---
    private void HideAllAttachmentSlots()
    {
        if (childAttachmentSlots == null) return;
        foreach (var slot in childAttachmentSlots) slot.gameObject.SetActive(false);
    }

    private void UpdateAttachmentVisibility(WeaponData weaponData)
    {
        if (childAttachmentSlots == null) return;
        foreach (var slot in childAttachmentSlots)
        {
            bool isSupported = weaponData.supportedAttachments.Contains(slot.acceptType);
            slot.gameObject.SetActive(isSupported);
        }
    }

    // --- HIGHLIGHT THÔNG MINH ---
    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (InventoryDragDrop.itemBeingDragged != null)
        {
            InventorySlot draggedSlot = InventoryDragDrop.itemBeingDragged.GetComponent<InventorySlot>();
            if (draggedSlot != null)
            {
                InventoryItem item = InventoryManager.Instance.inventory[draggedSlot.slotIndex];
                if (item != null && item.data != null)
                {
                    if (item.data.itemType == allowedType)
                    {
                        if (highlightOverlay != null) highlightOverlay.SetActive(true);
                    }
                    else if (item.data is AttachmentData)
                    {
                        HighlightMatchingChildSlot(((AttachmentData)item.data).attachmentType, true);
                    }
                }
            }
        }
        base.OnPointerEnter(eventData);
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
        HighlightMatchingChildSlot(AttachmentType.None, false);
        base.OnPointerExit(eventData);
    }

    private void HighlightMatchingChildSlot(AttachmentType type, bool isOn)
    {
        if (childAttachmentSlots == null) return;
        foreach (var slot in childAttachmentSlots)
        {
            if (!isOn) { slot.SetHighlight(false); continue; }
            if (slot.gameObject.activeSelf && slot.acceptType == type) slot.SetHighlight(true);
        }
    }
}