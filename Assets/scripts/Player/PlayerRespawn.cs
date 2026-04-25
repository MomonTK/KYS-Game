using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private AudioClip checkpointSound;
    private Transform currentCheckpoint;
    private Health playerHealth;
    private UIManager uiManager;

    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        uiManager = FindObjectOfType<UIManager>();
    }

    private void CheckRespawn()
    {
        // Check if check point available
        if (currentCheckpoint == null)
        {
            // Show game over screen
            if (uiManager != null) uiManager.GameOver();

            return; // Don't execute the rest of this function
        }

        playerHealth.Respawn();
        transform.position = currentCheckpoint.position;

        // --- SỬA LỖI TẠI ĐÂY ---
        // Thay PlayerAttacks bằng PlayerCombat
        if (GetComponent<PlayerCombat>() != null)
        {
            GetComponent<PlayerCombat>().enabled = true;
            // Reset luôn thời gian chờ bắn súng cho mượt
            GetComponent<PlayerCombat>().ResetCooldown();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "checkpoint")
        {
            currentCheckpoint = collision.transform;
            if (SoundManager.instance != null) SoundManager.instance.PlaySound(checkpointSound);
            collision.GetComponent<Collider2D>().enabled = false;
            // Kích hoạt animation cột cờ (nếu có)
            // collision.GetComponent<Animator>().SetTrigger("active");
        }
    }
}