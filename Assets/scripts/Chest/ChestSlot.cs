using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class ChestSlot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI Display")]
    public Image iconImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI qtyText;

    // Dữ liệu nội bộ
    public InventoryItem myItem { get; private set; }
    private LootChest myChest;

    // Biến cho Drag Drop
    public GameObject ghostIcon;
    private Canvas mainCanvas;
    private CanvasGroup canvasGroup;

    private void Start()
    {
        // Tìm Canvas cha để vẽ icon bay bay
        mainCanvas = GetComponentInParent<Canvas>();
    }

    public void Setup(InventoryItem item, LootChest chest)
    {
        myItem = item;
        myChest = chest;

        if (item.data != null)
        {
            iconImage.sprite = item.data.icon;
            nameText.text = item.data.itemName;
            qtyText.text = "x" + item.stackSize;
        }
    }

    // --- 1. CLICK CHUỘT PHẢI ĐỂ LẤY NHANH ---
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            AttemptLootItem();
        }
    }

    // --- 2. KÉO THẢ (DRAG AND DROP) ---

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Tạo một icon ảo (Ghost Icon) bay theo chuột
        ghostIcon = new GameObject("GhostIcon");
        ghostIcon.transform.SetParent(mainCanvas.transform);
        ghostIcon.transform.SetAsLastSibling(); // Vẽ đè lên trên cùng

        // Thêm ảnh vào icon ảo
        Image img = ghostIcon.AddComponent<Image>();
        img.sprite = iconImage.sprite;
        img.raycastTarget = false; // Quan trọng: Tắt Raycast để chuột nhìn xuyên qua icon xuống SlotArea bên dưới

        // Làm mờ đi chút cho đẹp
        CanvasGroup group = ghostIcon.AddComponent<CanvasGroup>();
        group.alpha = 0.6f;

        // Chỉnh kích thước
        RectTransform rect = ghostIcon.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(50, 50); // Kích thước icon khi kéo
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghostIcon != null)
        {
            // Di chuyển icon theo chuột
            ghostIcon.transform.position = Input.mousePosition;
        }
    }

    // Trong ChestSlot.cs

    private void OnDisable()
    {
        // Khi Slot bị tắt (do đóng rương), tự hủy icon ảo nếu còn
        DestroyGhostIcon();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        
            Destroy(ghostIcon);
        
    }

    void DestroyGhostIcon()
    {
        if (ghostIcon != null)
        {
            Destroy(ghostIcon);
            ghostIcon = null;
        }
    }

    // --- HÀM XỬ LÝ LẤY ĐỒ CHUNG ---
    public void AttemptLootItem()
    {
        if (InventoryManager.Instance == null) return;

        // [MỚI] Xóa icon ảo ngay lập tức trước khi UI bị refresh
        DestroyGhostIcon();

        // Gọi hàm AddItem với 2 tham số (Data và Số lượng)
        // [LƯU Ý] Đảm bảo bạn đã sửa InventoryManager như hướng dẫn ở trên
        bool added = InventoryManager.Instance.AddItem(myItem.data, myItem.stackSize);

        if (added)
        {
            myChest.RemoveItem(myItem);
            ChestUI.Instance.RefreshUI();
            Debug.Log("Đã lấy: " + myItem.data.itemName);
        }
        else
        {
            Debug.Log("Kho đồ đầy!");
        }
    }
}