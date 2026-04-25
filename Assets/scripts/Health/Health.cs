using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Chỉ số Máu")]
    [SerializeField] private float startingHealth;

    public float currentHealth { get; private set; }
    private Animator anim;
    private bool dead;

    [Header("Âm thanh")]
    [SerializeField] private AudioClip deathSound;
    // [SerializeField] private AudioClip hurtSound; // Bỏ comment nếu muốn dùng tiếng kêu đau

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(float _damage)
    {
        // 1. Trừ máu (Không cho xuống dưới 0)
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        // 2. Nếu VẪN CÒN MÁU -> Chỉ bị thương
        if (currentHealth > 0)
        {
            // Kích hoạt Animation bị thương (Hurt)
            // Đảm bảo trong Animator bạn đã nối dây Trigger "Hurt"
            if (anim != null) anim.SetTrigger("Hurt");

            // if(SoundManager.instance != null) SoundManager.instance.PlaySound(hurtSound);

            return; // Dừng hàm tại đây, không chạy code chết ở dưới
        }

        // 3. Nếu HẾT MÁU -> Xử lý Chết
        if (!dead)
        {
            // A. Vô hiệu hóa điều khiển của NGƯỜI CHƠI (nếu là Player)
            if (GetComponent<PlayerController>() != null)
            {
                GetComponent<PlayerController>().enabled = false;
            }

            if (GetComponent<PlayerCombat>() != null)
            {
                GetComponent<PlayerCombat>().enabled = false;
            }

            // B. Vô hiệu hóa điều khiển của KẺ ĐỊCH (nếu script này gắn trên quái)
            // (Giữ lại để dùng chung cho Enemy, trong Top-down quái vẫn cần tắt di chuyển khi chết)
            if (GetComponentInParent<Enemy_SideWays>() != null)
            {
                GetComponentInParent<Enemy_SideWays>().enabled = false;
                // gameObject.SetActive(false); // Thường thì chết nên play anim xong mới tắt, hoặc tắt ngay tùy bạn
            }

            if (GetComponentInParent<Enemy_UpWays>() != null)
            {
                GetComponentInParent<Enemy_UpWays>().enabled = false;
                // gameObject.SetActive(false);
            }

            // C. Chạy Animation Chết
            // Đã xóa dòng set bool "grounded" vì top-down không cần check đất
            if (anim != null) anim.SetTrigger("die");

            dead = true;

            // D. Phát âm thanh
            if (SoundManager.instance != null && deathSound != null)
                SoundManager.instance.PlaySound(deathSound);
        }
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }

    // Hàm hồi sinh (Dùng cho Player)
    public void Respawn()
    {
        dead = false;
        AddHealth(startingHealth);

        if (anim != null)
        {
            anim.ResetTrigger("die");
            anim.Play("Idle"); // Quay về trạng thái đứng yên
        }

        // Bật lại khả năng Di chuyển
        if (GetComponent<PlayerController>() != null)
        {
            GetComponent<PlayerController>().enabled = true;
        }

        // Bật lại khả năng Bắn súng
        if (GetComponent<PlayerCombat>() != null)
        {
            GetComponent<PlayerCombat>().enabled = true;
            // Reset thời gian chờ bắn để khi sống lại bắn được ngay
            GetComponent<PlayerCombat>().ResetCooldown();
        }

        // Nếu là quái thì bật lại script quái (Logic cũ của bạn)
        if (GetComponentInParent<Enemy_SideWays>() != null)
        {
            GetComponentInParent<Enemy_SideWays>().enabled = true;
            gameObject.SetActive(true);
        }
    }
}