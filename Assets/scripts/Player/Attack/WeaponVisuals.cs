using UnityEngine;

public class WeaponVisuals : MonoBehaviour
{
    [Header("Cài đặt Súng")]
    public SpriteRenderer weaponRenderer; // Hình khẩu súng
    public Transform weaponPivot;         // Tâm xoay
    public Transform firePoint;           // Đầu nòng súng

    [Header("Hiệu ứng Giật")]
    public float recoilRecovery = 10f;
    public float currentRecoilAmount = 0.1f;

    private Vector3 originalGunPos;
    private UnityEngine.Camera mainCam;

    private void Start()
    {
        mainCam = UnityEngine.Camera.main;
        if (weaponRenderer != null) originalGunPos = weaponRenderer.transform.localPosition;
    }

    private void Update()
    {
        RotateGun();
        HandleRecoilRecovery();
    }

    void RotateGun()
    {
        if (mainCam == null || weaponPivot == null) return;

        // 1. Tính góc xoay theo chuột
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePos - weaponPivot.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Xoay tâm súng
        weaponPivot.rotation = Quaternion.Euler(0, 0, angle);

        // 2. Lật hình khẩu súng (Flip Y) để không bị lộn ngược
        if (weaponRenderer != null)
        {
            if (angle > 90 || angle < -90)
                weaponRenderer.flipY = true;
            else
                weaponRenderer.flipY = false;
        }
    }

    public void TriggerRecoil()
    {
        if (weaponRenderer != null)
        {
            weaponRenderer.transform.localPosition = originalGunPos + (Vector3.left * currentRecoilAmount);
        }
    }

    void HandleRecoilRecovery()
    {
        if (weaponRenderer != null)
        {
            weaponRenderer.transform.localPosition = Vector3.Lerp(
                weaponRenderer.transform.localPosition,
                originalGunPos,
                Time.deltaTime * recoilRecovery
            );
        }
    }

    public void SetGunSprite(ItemData itemData)
    {
        if (itemData == null)
        {
            if (weaponRenderer != null) weaponRenderer.sprite = null;
        }
        else
        {
            if (weaponRenderer != null)
            {
                if (itemData is WeaponData && ((WeaponData)itemData).inGameSprite != null)
                    weaponRenderer.sprite = ((WeaponData)itemData).inGameSprite;
                else
                    weaponRenderer.sprite = itemData.icon;
            }

            if (itemData is WeaponData)
                currentRecoilAmount = ((WeaponData)itemData).recoilStrength;
            else
                currentRecoilAmount = 0.1f;
        }
    }
}