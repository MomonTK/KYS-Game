using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    private WeaponVisuals weaponVisuals;
    private Animator anim;

    [Header("Trạng thái Súng")]
    public int currentMagazineAmmo; // Số đạn hiện tại trong băng
    private bool isReloading = false;
    private float nextFireTime = 0f;

    // Biến lưu súng hiện tại để so sánh xem có đổi súng không
    private WeaponData lastEquippedWeapon;

    private void Start()
    {
        weaponVisuals = GetComponentInChildren<WeaponVisuals>();
        anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        // Nếu đang thay đạn thì không làm gì cả
        if (isReloading) return;

        // Bấm R để nạp đạn
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
            return;
        }

        // Giữ chuột trái để bắn
        if (Input.GetMouseButton(0))
        {
            HandleShooting();
        }

        CheckWeaponSwitch(); // Kiểm tra xem người chơi có đổi súng không để cập nhật UI đạn
    }

    public void ResetCooldown()
    {
        nextFireTime = 0f;
    }

    void CheckWeaponSwitch()
    {
        if (InventoryManager.Instance == null) return;
        WeaponData currentWeapon = InventoryManager.Instance.currentActiveWeapon;

        // Nếu đổi súng mới
        if (currentWeapon != lastEquippedWeapon)
        {
            lastEquippedWeapon = currentWeapon;
            if (currentWeapon != null)
            {
                // Mặc định khi mới cầm súng lên thì băng đạn đầy (hoặc bạn có thể lưu số đạn vào InventoryItem nếu muốn hardcore)
                currentMagazineAmmo = currentWeapon.magazineSize;
            }
        }
    }

    void HandleShooting()
    {
        if (InventoryManager.Instance == null) return;
        WeaponData currentWeapon = InventoryManager.Instance.currentActiveWeapon;

        if (currentWeapon != null && !currentWeapon.isMelee)
        {
            if (Time.time >= nextFireTime)
            {
                // 1. Kiểm tra đạn trong băng
                if (currentMagazineAmmo > 0)
                {
                    Shoot(currentWeapon);
                    nextFireTime = Time.time + currentWeapon.fireRate;
                }
                else
                {
                    // Hết đạn trong băng -> Phát tiếng "Tạch tạch"
                    if (currentWeapon.emptySound != null) SoundManager.instance.PlaySound(currentWeapon.emptySound);

                    // Tự động reload nếu hết đạn (Tùy chọn)
                    StartCoroutine(Reload());
                }
            }
        }
        else if (currentWeapon != null && currentWeapon.isMelee)
        {
            // Logic chém cận chiến (như cũ)
            if (Time.time >= nextFireTime)
            {
                Shoot(currentWeapon);
                nextFireTime = Time.time + currentWeapon.fireRate;
            }
        }
    }

    IEnumerator Reload()
    {
        if (InventoryManager.Instance == null) yield break;
        WeaponData currentWeapon = InventoryManager.Instance.currentActiveWeapon;

        // Kiểm tra điều kiện Reload
        if (currentWeapon == null || currentWeapon.isMelee) yield break;
        if (currentMagazineAmmo == currentWeapon.magazineSize) yield break; // Đạn đang đầy

        // Kiểm tra trong túi có đạn loại này không
        int ammoInBag = InventoryManager.Instance.GetItemCount(currentWeapon.requiredAmmoItem);
        if (ammoInBag <= 0)
        {
            Debug.Log("Hết sạch đạn trong túi rồi!");
            // Play Sound hết đạn
            yield break;
        }

        // --- BẮT ĐẦU RELOAD ---
        isReloading = true;
        Debug.Log("Đang nạp đạn...");

        // Play Sound Reload
        if (currentWeapon.reloadSound != null) SoundManager.instance.PlaySound(currentWeapon.reloadSound);

        // Chờ thời gian Reload
        yield return new WaitForSeconds(currentWeapon.reloadTime);

        // --- TÍNH TOÁN SỐ ĐẠN CẦN NẠP ---
        int ammoNeeded = currentWeapon.magazineSize - currentMagazineAmmo;

        // Nếu trong túi có ít hơn số cần -> Lấy hết trong túi
        int ammoToLoad = Mathf.Min(ammoNeeded, ammoInBag);

        // Trừ đạn trong túi
        InventoryManager.Instance.RemoveItemCount(currentWeapon.requiredAmmoItem, ammoToLoad);

        // Cộng vào băng đạn
        currentMagazineAmmo += ammoToLoad;

        isReloading = false;
        Debug.Log("Nạp đạn xong! Đạn hiện tại: " + currentMagazineAmmo);
    }

    void Shoot(WeaponData weapon)
    {
        // --- 1. VISUAL ---
        if (weaponVisuals != null)
        {
            weaponVisuals.currentRecoilAmount = weapon.recoilStrength;
            weaponVisuals.TriggerRecoil();
        }
        if (anim != null) anim.SetTrigger("Dash");
        if (weapon.shootSound != null) SoundManager.instance.PlaySound(weapon.shootSound);

        // --- 2. LOGIC BẮN ---
        if (!weapon.isMelee)
        {
            // Trừ đạn trong băng
            currentMagazineAmmo--;

            // [THAY ĐỔI QUAN TRỌNG] Tạo viên đạn từ Prefab riêng của súng
            // Thay vì dùng Object Pooling chung, ta Instantiate loại đạn đặc biệt của súng đó
            // (Ví dụ: Súng Shotgun bắn ra đạn chùm, Sniper bắn đạn xuyên)
            if (weapon.bulletPrefab != null)
            {
                GameObject bulletObj = Instantiate(weapon.bulletPrefab, firePoint.position, firePoint.rotation);

                Projectile projScript = bulletObj.GetComponent<Projectile>();
                if (projScript != null)
                {
                    projScript.damage = weapon.damage;

                    // Truyền chỉ số xuyên thấu vào đạn
                    // (Bạn cần update script Projectile để có biến penetrationAmount)
                    // projScript.penetration = weapon.penetrationAmount; 

                    projScript.SetDirection();
                }
            }
        }
    }
}