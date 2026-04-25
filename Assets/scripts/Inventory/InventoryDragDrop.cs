using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryDragDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    public static InventoryDragDrop itemBeingDragged;

    [Header("UI References")]
    public Image iconImage;
    private Transform originalParent;
    private InventorySlot mySlot;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        mySlot = GetComponent<InventorySlot>();
        if (iconImage != null)
        {
            canvasGroup = iconImage.GetComponent<CanvasGroup>();
            if (canvasGroup == null) canvasGroup = iconImage.gameObject.AddComponent<CanvasGroup>();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = null;

        // Check dữ liệu trước khi kéo
        if (mySlot is AttachmentSlot)
        {
            if (((AttachmentSlot)mySlot).currentAttachmentItem == null) return;
        }
        else
        {
            if (InventoryManager.Instance.inventory[mySlot.slotIndex] == null) return;
        }

        originalParent = iconImage.transform.parent;

        if (mySlot.bottomBar != null) mySlot.bottomBar.SetActive(false);

        if (InventoryManager.Instance.inventoryPanel != null)
            iconImage.transform.SetParent(InventoryManager.Instance.inventoryPanel.transform);

        canvasGroup.blocksRaycasts = false;
        itemBeingDragged = this;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (itemBeingDragged == null) return;
        iconImage.transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (itemBeingDragged == null) return;
        ResetIconPosition();
        InventoryManager.Instance.ResetSlotColors();
    }

    // --- SỬA LỖI GỌI 2 LẦN TẠI ĐÂY ---
    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        // 1. NẾU LÀ Ô ĐẶC BIỆT (Trang bị / Phụ kiện)
        // -> Script này KHÔNG LÀM GÌ CẢ.
        // -> Hãy để Unity tự gọi hàm OnDrop của EquipmentSlot hoặc AttachmentSlot (vì chúng có IDropHandler).
        // -> Việc xóa code gọi thủ công ở đây sẽ sửa lỗi Swap 2 lần.
        if (mySlot is EquipmentSlot || mySlot is AttachmentSlot)
        {
            return;
        }

        // 2. LOGIC CHO BALO THƯỜNG (InventorySlot - Không có IDropHandler riêng)
        // -> Script này phải tự xử lý.

        InventoryDragDrop sourceDrag = eventData.pointerDrag.GetComponent<InventoryDragDrop>();
        if (sourceDrag == null) return;

        InventorySlot sourceSlot = sourceDrag.GetComponent<InventorySlot>();
        if (sourceSlot == null) return;

        // Trường hợp A: Kéo từ Phụ kiện về Balo (Tháo phụ kiện)
        if (sourceSlot is AttachmentSlot)
        {
            AttachmentSlot attachSlot = (AttachmentSlot)sourceSlot;
            InventoryItem itemToMove = attachSlot.currentAttachmentItem;

            InventoryManager.Instance.inventory[mySlot.slotIndex] = itemToMove;
            attachSlot.currentAttachmentItem = null;
            attachSlot.ClearSlot();

            InventoryManager.Instance.UpdateUI();
            sourceDrag.ResetIconPosition();
            return;
        }

        // Trường hợp B: Kéo từ Balo/Trang bị về Balo (Swap bình thường)
        if (InventoryManager.Instance.inventory[sourceSlot.slotIndex] == null)
        {
            sourceDrag.ResetIconPosition();
            return;
        }

        InventoryManager.Instance.SwapItems(sourceSlot.slotIndex, mySlot.slotIndex);
    }

    public void ResetIconPosition()
    {
        if (originalParent != null)
        {
            iconImage.transform.SetParent(originalParent);
            iconImage.transform.localPosition = Vector3.zero;
            iconImage.transform.localScale = Vector3.one;

            RectTransform rect = iconImage.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            // Setup lại UI
            if (mySlot is AttachmentSlot)
            {
                AttachmentSlot attachSlot = (AttachmentSlot)mySlot;
                if (attachSlot.currentAttachmentItem != null)
                    attachSlot.Setup(attachSlot.currentAttachmentItem, InventoryManager.Instance);
                else
                    attachSlot.ClearSlot();
            }
            else if (InventoryManager.Instance.inventory[mySlot.slotIndex] != null)
            {
                mySlot.Setup(InventoryManager.Instance.inventory[mySlot.slotIndex], InventoryManager.Instance);
            }
        }
        canvasGroup.blocksRaycasts = true;
        itemBeingDragged = null;
    }
}