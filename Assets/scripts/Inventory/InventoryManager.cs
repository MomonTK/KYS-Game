using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Cấu hình Balo")]
    public int backpackCapacity = 25;
    public GameObject slotPrefab;
    public Transform slotContainer;

    [Header("Cấu hình Trang bị")]
    public EquipmentSlot[] equipmentSlots;

    public InventoryItem[] inventory;

    [Header("UI References")]
    public GameObject inventoryPanel;
    public TMPro.TextMeshProUGUI locationText;

    // --- BIẾN THEO DÕI ---
    public int selectedWeaponIndex = 0;

    // [MỚI] Biến chứa dữ liệu súng đang cầm để Combat đọc trực tiếp (Không cần tính toán lại)
    public WeaponData currentActiveWeapon;

    private List<InventorySlot> backpackUiSlots = new List<InventorySlot>();
    public bool isOpen = false;

    // [MỚI] Biến này để báo cho Inventory biết là đang bận Loot đồ, đừng tự tắt
    public bool isLooting = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        if (backpackCapacity <= 0) backpackCapacity = 25;
        int totalSize = backpackCapacity + equipmentSlots.Length;
        inventory = new InventoryItem[totalSize];
    }

    private void Start()
    {
        foreach (Transform child in slotContainer) Destroy(child.gameObject);
        backpackUiSlots.Clear();

        for (int i = 0; i < backpackCapacity; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, slotContainer);
            InventorySlot slotScript = newSlot.GetComponent<InventorySlot>();
            slotScript.slotIndex = i;
            backpackUiSlots.Add(slotScript);
        }

        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            int realIndex = backpackCapacity + i;
            if (equipmentSlots[i] != null) equipmentSlots[i].slotIndex = realIndex;
        }

        inventoryPanel.SetActive(false);

        // Cập nhật hình ảnh và dữ liệu súng ban đầu
        RefreshWeaponVisuals();
        RefreshLegVisuals();
        UpdateCurrentWeaponData();
    }

    // 1. Hàm kiểm tra số lượng (Dùng for cho an toàn)
    public int GetItemCount(ItemData itemData)
    {
        int count = 0;
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] != null && inventory[i].data == itemData)
            {
                count += inventory[i].stackSize;
            }
        }
        return count;
    }

    // 2. Hàm trừ số lượng item (SỬA LỖI CS1656 TẠI ĐÂY)
    public void RemoveItemCount(ItemData itemData, int amountToRemove)
    {
        for (int i = 0; i < inventory.Length; i++)
        {
            if (inventory[i] != null && inventory[i].data == itemData)
            {
                // Trường hợp 1: Slot này đủ hoặc dư đạn để trừ
                if (inventory[i].stackSize > amountToRemove)
                {
                    inventory[i].stackSize -= amountToRemove;
                    amountToRemove = 0;
                    break; // Đã trừ xong, thoát vòng lặp
                }
                // Trường hợp 2: Slot này vừa đủ hết
                else if (inventory[i].stackSize == amountToRemove)
                {
                    inventory[i] = null; // Xóa slot này
                    amountToRemove = 0;
                    break; // Đã trừ xong, thoát vòng lặp
                }
                // Trường hợp 3: Slot này không đủ, phải trừ hết slot này rồi tìm slot tiếp theo
                else
                {
                    amountToRemove -= inventory[i].stackSize;
                    inventory[i] = null; // Xóa slot này
                }
            }
        }
        UpdateUI(); // Cập nhật lại giao diện Balo
    }

    private void Update()
    {
        // Code bật tắt Balo bằng Tab
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (isLooting) return;

            // Logic bật tắt bình thường
            isOpen = !isOpen;

            if (isOpen)
            {
                inventoryPanel.SetActive(true);
                UpdateUI();
            }
            else
            {
                // Khi tắt Inventory thì cũng nên tắt luôn UI Rương (nếu đang mở)
                if (ChestUI.Instance != null) ChestUI.Instance.Close();

                if (InventoryDragDrop.itemBeingDragged != null) InventoryDragDrop.itemBeingDragged.ResetIconPosition();
                if (TooltipManager.Instance != null) TooltipManager.Instance.HideTooltip();

                inventoryPanel.SetActive(false);
            }
        }

        // --- NHẬN PHÍM BẤM CHỌN SÚNG ---

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectWeapon(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectWeapon(1);
        }
    }

    // [MỚI] Hàm để Rương gọi khi bắt đầu mở
    public void OpenInventoryForLooting()
    {
        isLooting = true;
        isOpen = true;
        inventoryPanel.SetActive(true);

        // [MỚI] Đổi tên thành Rương
        if (locationText != null) locationText.text = "Rương";

        UpdateUI();
    }

    // Trong InventoryManager.cs

    public void CloseInventoryFromLooting()
    {
        // [MỚI] Đổi tên về mặc định
        if (locationText != null) locationText.text = "Bên ngoài";

        // Đóng ngay lập tức
        isOpen = false;
        if (inventoryPanel != null) inventoryPanel.SetActive(false);

        // Dọn dẹp Tooltip
        if (InventoryDragDrop.itemBeingDragged != null) InventoryDragDrop.itemBeingDragged.ResetIconPosition();
        if (TooltipManager.Instance != null) TooltipManager.Instance.HideTooltip();

        // [QUAN TRỌNG] Chạy Coroutine để set isLooting = false sau 1 nhịp
        // Để tránh việc Update() bắt nhầm phím Tab ngay frame này
        StartCoroutine(ResetLootingState());
    }

    // Hàm đếm ngược 1 nhịp
    System.Collections.IEnumerator ResetLootingState()
    {
        yield return null; // Đợi hết frame hiện tại
        isLooting = false; // Giờ mới cho phép Inventory hoạt động bình thường
    }

    // --- HÀM CHỌN VŨ KHÍ ---
    public void SelectWeapon(int index)
    {
        if (index < 0 || index >= equipmentSlots.Length) return;

        // Nếu đang chọn đúng ô đó rồi thì thôi, không cần làm gì (để tránh spam reset)
        if (selectedWeaponIndex == index) return;

        selectedWeaponIndex = index;

        // 1. Cập nhật Hình ảnh
        RefreshWeaponVisuals();

        // 2. Cập nhật Dữ liệu
        UpdateCurrentWeaponData();

        // 3. [QUAN TRỌNG] RESET COOLDOWN BÊN PLAYER COMBAT
        // Tìm ông PlayerCombat và bảo ông ấy xóa thời gian chờ đi
        PlayerCombat combat = FindObjectOfType<PlayerCombat>();
        if (combat != null)
        {
            combat.ResetCooldown();
        }

        Debug.Log($"Đã chọn vũ khí số: {index + 1} | Súng: {(currentActiveWeapon != null ? currentActiveWeapon.itemName : "Tay không")}");
    }

    // --- [MỚI] HÀM CẬP NHẬT DỮ LIỆU SÚNG HIỆN TẠI ---
    public void UpdateCurrentWeaponData()
    {
        // Tính vị trí thực trong mảng
        int realIndex = backpackCapacity + selectedWeaponIndex;

        // Kiểm tra an toàn
        if (realIndex >= inventory.Length)
        {
            currentActiveWeapon = null;
            return;
        }

        InventoryItem item = inventory[realIndex];

        // Nếu ô đó có đồ VÀ là Súng -> Gán vào biến dùng chung
        if (item != null && item.data is WeaponData)
        {
            currentActiveWeapon = (WeaponData)item.data;
        }
        else
        {
            currentActiveWeapon = null; // Cầm rác hoặc tay không
        }
    }

    // --- HÀM CẬP NHẬT HÌNH ẢNH TRÊN TAY ---
    public void RefreshWeaponVisuals()
    {
        WeaponVisuals visuals = FindObjectOfType<WeaponVisuals>();
        if (visuals == null) return;

        int realIndex = backpackCapacity + selectedWeaponIndex;
        InventoryItem currentItem = inventory[realIndex];

        if (currentItem != null && currentItem.data != null)
        {
            visuals.SetGunSprite(currentItem.data);
        }
        else
        {
            visuals.SetGunSprite(null);
        }
    }

    public void RefreshLegVisuals()
    {
        LegVisuals legVisuals = FindObjectOfType<LegVisuals>();

        if (legVisuals == null) return;

        InventoryItem bootItem = null;

        // 1. Tự động chạy vòng lặp tìm xem ô nào là ô Giày
        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            // Nếu tìm thấy Slot quy định là Boots
            if (equipmentSlots[i] != null && equipmentSlots[i].allowedType == ItemType.Boots)
            {
                // Tính vị trí trong mảng Inventory tổng
                int realIndex = backpackCapacity + i;

                // Lấy item ở vị trí đó ra
                if (realIndex < inventory.Length)
                {
                    bootItem = inventory[realIndex];
                }
                break; // Tìm thấy rồi thì dừng lại, không tìm nữa
            }
        }

        // 2. Gửi dữ liệu sang cho LegVisuals xử lý
        if (bootItem != null && bootItem.data != null)
        {
            legVisuals.SetShoeSprite(bootItem.data);
        }
        else
        {
            legVisuals.SetShoeSprite(null); // Không có giày -> Về chân trần
        }
    }

    // Sửa: Đổi void thành bool để trả về kết quả cho ChestSlot biết
    public bool AddItem(ItemData newItemData, int amount = 1)
    {
        if (newItemData == null) return false;

        // 1. Nếu vật phẩm xếp chồng được -> Tìm xem có slot nào trùng không
        if (newItemData.isStackable)
        {
            for (int i = 0; i < backpackCapacity; i++)
            {
                if (inventory[i] != null && inventory[i].data == newItemData)
                {
                    // Cộng dồn số lượng (amount) chứ không phải ++
                    inventory[i].AddToStack(amount);
                    UpdateUI();
                    return true; // Trả về TRUE: Đã thêm thành công
                }
            }
        }

        // 2. Nếu không xếp chồng hoặc chưa có trong túi -> Tìm slot trống đầu tiên
        for (int i = 0; i < backpackCapacity; i++)
        {
            if (inventory[i] == null || inventory[i].data == null)
            {
                // Tạo item mới với số lượng (amount)
                inventory[i] = new InventoryItem(newItemData, amount);
                UpdateUI();
                return true; // Trả về TRUE: Đã thêm thành công
            }
        }

        // 3. Nếu chạy hết vòng lặp mà không return -> Túi đầy
        Debug.Log("Balo đã đầy!");
        return false; // Trả về FALSE: Thêm thất bại
    }

    public bool AddToFirstEmptySlot(InventoryItem itemToAdd, bool refreshUI = true)
    {
        for (int i = 0; i < backpackCapacity; i++)
        {
            if (inventory[i] == null || inventory[i].data == null)
            {
                inventory[i] = itemToAdd;
                if (refreshUI) UpdateUI();
                return true;
            }
        }
        return false;
    }

    public void RemoveItem(int index) { inventory[index] = null; UpdateUI(); }

    // --- SỬA HÀM SWAP ---
    public void SwapItems(int indexA, int indexB)
    {
        if (indexA < 0 || indexA >= inventory.Length || indexB < 0 || indexB >= inventory.Length) return;

        CheckAndUnequip(indexA);
        CheckAndUnequip(indexB);

        InventoryItem temp = inventory[indexA];
        inventory[indexA] = inventory[indexB];
        inventory[indexB] = temp;

        UpdateUI();

        // Cập nhật lại hình ảnh sau khi swap
        RefreshWeaponVisuals();
        RefreshLegVisuals();

        // [QUAN TRỌNG] Cập nhật lại dữ liệu súng sau khi swap (để lỡ đang cầm súng mà bị swap mất thì biết ngay)
        UpdateCurrentWeaponData();
    }

    private void CheckAndUnequip(int index)
    {
        if (index >= backpackCapacity)
        {
            int equipSlotIndex = index - backpackCapacity;
            if (equipSlotIndex < equipmentSlots.Length && equipmentSlots[equipSlotIndex] != null)
            {
                equipmentSlots[equipSlotIndex].UnequipAllAttachments(false);
            }
        }
    }

    public void UpdateUI()
    {
        for (int i = 0; i < backpackUiSlots.Count; i++)
        {
            if (inventory[i] != null && inventory[i].data != null)
                backpackUiSlots[i].Setup(inventory[i], this);
            else
                backpackUiSlots[i].ClearSlot();
        }

        for (int i = 0; i < equipmentSlots.Length; i++)
        {
            int realIndex = backpackCapacity + i;
            if (realIndex < inventory.Length)
            {
                if (inventory[realIndex] != null && inventory[realIndex].data != null)
                    equipmentSlots[i].Setup(inventory[realIndex], this);
                else
                    equipmentSlots[i].ClearSlot();
            }
        }
    }

    // ... (Các hàm Highlight giữ nguyên) ...
    public void HighlightSlots(ItemType type)
    {
        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot == null) continue;
            if (slot.allowedType != type) slot.iconImage.color = new Color(1, 1, 1, 0.2f);
            else slot.iconImage.color = Color.white;
        }
    }

    public void ResetSlotColors()
    {
        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot != null) slot.iconImage.color = Color.white;
        }
    }
}

[System.Serializable]
public class InventoryItem
{
    public ItemData data;
    public int stackSize;

    // Sửa: Thêm tham số _amount để khởi tạo đúng số lượng
    public InventoryItem(ItemData _data, int _amount = 1)
    {
        data = _data;
        stackSize = _amount;
    }

    // Sửa: Thêm tham số _amount để cộng dồn đúng số lượng
    public void AddToStack(int _amount = 1)
    {
        stackSize += _amount;
    }
}