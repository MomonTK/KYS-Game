using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryDropZone : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // Lấy vật đang được thả
        GameObject droppedObj = eventData.pointerDrag;
        if (droppedObj == null) return;

        // Lấy script ChestSlot từ vật đó
        ChestSlot chestSlot = droppedObj.GetComponent<ChestSlot>();

        if (chestSlot != null)
        {
            // Nếu đúng là đồ từ rương -> Lấy luôn
            chestSlot.AttemptLootItem();
            return;
        }
    }
}