using UnityEngine;
using UnityEngine.EventSystems; // Cần thư viện này để bắt sự kiện chuột

public class DropZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI References")]
    public GameObject highlightOverlay; // Kéo cái Panel trắng mờ vào đây

    // 1. KHI CÓ MỘT VẬT THỂ ĐƯỢC THẢ VÀO ĐÂY
    public void OnDrop(PointerEventData eventData)
    {
        // Lấy script kéo thả từ vật phẩm đang được thả xuống
        InventoryDragDrop draggedItem = eventData.pointerDrag.GetComponent<InventoryDragDrop>();

        if (draggedItem != null)
        {
            // Lấy thông tin Slot của vật phẩm đó
            InventorySlot itemSlot = draggedItem.GetComponent<InventorySlot>();

            if (itemSlot != null)
            {
                // Gọi Manager xóa vật phẩm tại vị trí Index đó
                InventoryManager.Instance.RemoveItem(itemSlot.slotIndex);

                // (Sau này ta sẽ thay dòng RemoveItem bằng code: 
                // "Tạo ra một vật phẩm 3D rơi trên mặt đất" ở đây)
            }
        }

        // Tắt highlight sau khi thả xong
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
    }

    // 2. KHI CHUỘT (ĐANG KÉO ĐỒ) ĐI VÀO VÙNG NÀY
    public void OnPointerEnter(PointerEventData eventData)
    {
        // Chỉ hiện highlight nếu người chơi đang thực sự kéo một cái gì đó
        if (eventData.dragging)
        {
            if (highlightOverlay != null) highlightOverlay.SetActive(true);
        }
    }

    // 3. KHI CHUỘT ĐI RA KHỎI VÙNG NÀY
    public void OnPointerExit(PointerEventData eventData)
    {
        if (highlightOverlay != null) highlightOverlay.SetActive(false);
    }
}