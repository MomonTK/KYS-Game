using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AttachmentSlot : InventorySlot, IDropHandler
{
    [Header("Cấu hình Phụ Kiện")]
    public AttachmentType acceptType;
    public EquipmentSlot parentWeaponSlot;
    public InventoryItem currentAttachmentItem;

    [Header("UI Highlight")]
    public GameObject highlightOverlay; // Kéo cái Panel xanh mờ vào đây

    public override void Setup(InventoryItem item, InventoryManager manager)
    {
        currentAttachmentItem = item;
        base.Setup(item, manager);

        if (bottomBar != null)
        {
            bottomBar.SetActive(false);
            RectTransform iconRect = iconImage.GetComponent<RectTransform>();
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
        }
    }

    public override void ClearSlot()
    {
        currentAttachmentItem = null;
        base.ClearSlot();
        if (bottomBar != null) bottomBar.SetActive(false);
        // Đảm bảo tắt highlight khi reset
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
    }

    // --- TÍNH NĂNG HIGHLIGHT (Khi chuột đi vào ô này) ---
    public override void OnPointerEnter(PointerEventData eventData)
    {
        // Kiểm tra: Đang kéo đồ & Đồ đó là Phụ Kiện & Đúng loại ô này cần
        if (InventoryDragDrop.itemBeingDragged != null)
        {
            InventorySlot draggedSlot = InventoryDragDrop.itemBeingDragged.GetComponent<InventorySlot>();
            if (draggedSlot != null)
            {
                InventoryItem item = InventoryManager.Instance.inventory[draggedSlot.slotIndex];
                if (item != null && item.data is AttachmentData)
                {
                    AttachmentData attData = (AttachmentData)item.data;
                    if (attData.attachmentType == acceptType)
                    {
                        SetHighlight(true);
                    }
                }
            }
        }

        base.OnPointerEnter(eventData); // Giữ logic Tooltip cũ
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        SetHighlight(false);
        base.OnPointerExit(eventData);
    }

    // Hàm Public để ô Súng cha có thể gọi (PUBG Style)
    public void SetHighlight(bool isOn)
    {
        if (highlightOverlay != null) highlightOverlay.SetActive(isOn);
    }
    // ----------------------------------------------------

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;
        InventoryDragDrop draggedItem = eventData.pointerDrag.GetComponent<InventoryDragDrop>();
        if (draggedItem == null) return;

        InventorySlot sourceSlot = draggedItem.GetComponent<InventorySlot>();
        if (sourceSlot is AttachmentSlot) { draggedItem.ResetIconPosition(); return; }

        int sourceIndex = sourceSlot.slotIndex;
        if (sourceIndex < 0 || sourceIndex >= InventoryManager.Instance.inventory.Length) return;

        InventoryItem itemComing = InventoryManager.Instance.inventory[sourceIndex];

        if (itemComing == null || itemComing.data == null) { draggedItem.ResetIconPosition(); return; }
        if (!(itemComing.data is AttachmentData)) { draggedItem.ResetIconPosition(); return; }

        AttachmentData attData = (AttachmentData)itemComing.data;
        if (attData.attachmentType != acceptType) { draggedItem.ResetIconPosition(); return; }

        draggedItem.ResetIconPosition();

        InventoryItem oldItem = currentAttachmentItem;
        InventoryItem newItem = itemComing;

        this.Setup(newItem, InventoryManager.Instance);

        if (oldItem != null) InventoryManager.Instance.inventory[sourceIndex] = oldItem;
        else InventoryManager.Instance.inventory[sourceIndex] = null;

        InventoryManager.Instance.UpdateUI();
    }
}