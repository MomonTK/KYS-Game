using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ChestUI : MonoBehaviour
{
    public static ChestUI Instance;

    [Header("UI References")]
    public GameObject uiPanel;
    public Transform contentHolder;
    public GameObject slotPrefab;

    public LootChest currentChest;

    private void Awake()
    {
        Debug.Log("ChestUI: Awake đã chạy! (Instance đã được gán)");
        Instance = this;
        Close();
    }

    public void Open(LootChest chest)
    {
        Debug.Log("ChestUI: Đang mở giao diện rương...");
        currentChest = chest;

        if (uiPanel != null)
        {
            uiPanel.SetActive(true);
            Debug.Log("ChestUI: Đã set uiPanel Active = true");
        }
        else
        {
            Debug.LogError("ChestUI: LỖI! Bạn chưa kéo Ui Panel vào script!");
        }

        RefreshUI();
    }

    public void Close()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }
        currentChest = null;
    }

    public void RefreshUI()
    {
        foreach (Transform child in contentHolder)
        {
            Destroy(child.gameObject);
        }

        if (currentChest != null)
        {
            Debug.Log($"ChestUI: Đang tạo {currentChest.chestItems.Count} vật phẩm trong rương.");
            foreach (var item in currentChest.chestItems)
            {
                GameObject slotObj = Instantiate(slotPrefab, contentHolder);
                ChestSlot slotScript = slotObj.GetComponent<ChestSlot>();

                if (slotScript != null)
                {
                    slotScript.Setup(item, currentChest);
                }
            }
        }
    }
}