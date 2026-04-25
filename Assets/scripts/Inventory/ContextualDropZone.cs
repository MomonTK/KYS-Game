using UnityEngine;
using UnityEngine.EventSystems;

public class ContextualDropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    // Kéo cái Image highlight màu đỏ/vàng vào đây
    public GameObject highlightOverlay;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Khi kéo đồ vào vùng này -> Hiện Highlight lên
        if (eventData.dragging)
        {
            if (highlightOverlay != null) highlightOverlay.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (highlightOverlay != null) highlightOverlay.SetActive(false);

        // 1. Lấy vật đang được thả xuống (InventorySlot)
        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        // Giả sử script kéo thả của bạn tên là InventoryDragDrop hoặc InventorySlot
        // Bạn cần lấy dữ liệu Item từ nó. Ở đây tôi ví dụ cách lấy từ InventorySlot:
        InventorySlot invSlot = droppedObj.GetComponent<InventorySlot>();

        // Nếu không tìm thấy slot (có thể do cấu trúc drag của bạn khác), hãy điều chỉnh dòng này
        if (invSlot == null) return;

        ItemData itemToMove = invSlot.GetItemData(); // Bạn cần hàm lấy Data từ Slot
        int amountToMove = invSlot.GetAmount();      // Bạn cần hàm lấy Số lượng

        if (itemToMove == null) return;

        // --- LOGIC QUAN TRỌNG NHẤT ---

        // KIỂM TRA: Đang mở rương hay đang ở ngoài?
        if (InventoryManager.Instance.isLooting && ChestUI.Instance.currentChest != null)
        {
            // --- TRƯỜNG HỢP 1: CẤT VÀO RƯƠNG ---
            Debug.Log("Đang mở rương -> Chuyển đồ vào rương!");

            // 1. Thêm vào rương
            ChestUI.Instance.currentChest.AddItemToChest(itemToMove, amountToMove);

            // 2. Xóa khỏi kho đồ
            InventoryManager.Instance.RemoveItem(invSlot.slotIndex);
        }
        else
        {
            // --- TRƯỜNG HỢP 2: VỨT RA ĐẤT (Logic cũ) ---
            Debug.Log("Không mở rương -> Vứt ra đất!");

            // Gọi hàm vứt đồ cũ của bạn (Ví dụ DropItem trong Player hoặc InventoryManager)
            // InventoryManager.Instance.DropItem(itemToMove, amountToMove); 
            // Hoặc nếu bạn đã có logic Drop ở chỗ khác thì gọi nó ở đây.

            // Tạm thời tôi xóa khỏi túi để test:
            InventoryManager.Instance.RemoveItem(invSlot.slotIndex);
        }
    }
}