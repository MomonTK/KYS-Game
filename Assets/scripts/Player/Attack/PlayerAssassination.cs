using UnityEngine;
using System.Collections;

public class PlayerAssassination : MonoBehaviour
{
    [Header("Cấu hình Ám Sát")]
    public float assassinationRange = 1.5f; // Tầm xa có thể ám sát
    public int assassinationDamage = 50;    // Sát thương (One-hit lính thường)
    public LayerMask enemyLayer;            // Layer của Enemy
    public KeyCode assassinateKey = KeyCode.F;

    [Header("Hiệu ứng")]
    public Animator anim;                   // Animator của Player
    public string animTriggerName = "Attack"; // Tên Trigger trong Animator (dùng lại cái chém kiếm cũ)
    public float attackDelay = 0.2f;        // Độ trễ từ lúc bấm nút đến lúc gây dame (để khớp animation)
    public float cooldown = 1.0f;           // Thời gian hồi chiêu

    private float nextAttackTime = 0f;

    void Update()
    {
        if (Time.time >= nextAttackTime && Input.GetKeyDown(assassinateKey))
        {
            TryAssassinate();
        }
    }

    void TryAssassinate()
    {
        // 1. Tìm kẻ địch gần nhất trong phạm vi
        Collider2D closestEnemy = GetClosestEnemy();

        if (closestEnemy != null)
        {
            // 2. Xoay nhân vật về phía kẻ địch (cho đẹp)
            FlipTowardsEnemy(closestEnemy.transform.position);

            // 3. Chạy Animation
            if (anim != null)
            {
                anim.SetTrigger(animTriggerName);
            }

            // 4. Gây sát thương (Delay một chút để khớp động tác vung tay)
            StartCoroutine(DealDamageDelay(closestEnemy));

            // Set cooldown
            nextAttackTime = Time.time + cooldown;
        }
        else
        {
            // Debug.Log("Không có kẻ địch nào ở gần để ám sát!");
        }
    }

    IEnumerator DealDamageDelay(Collider2D enemyCollider)
    {
        yield return new WaitForSeconds(attackDelay);

        // Kiểm tra lại xem kẻ địch còn đó không (lỡ nó chạy mất hoặc chết rồi)
        if (enemyCollider != null)
        {
            // Giả sử Enemy có script "EnemyHealth" hoặc "Health"
            // Bạn thay "Health" bằng tên script máu thực tế của quái nhé
            Health enemyHealth = enemyCollider.GetComponent<Health>();

            if (enemyHealth != null)
            {
                Debug.Log($"ÁM SÁT! Gây {assassinationDamage} sát thương lên {enemyCollider.name}");

                // Gây sát thương
                enemyHealth.TakeDamage(assassinationDamage);

                // (Tùy chọn) Thêm hiệu ứng máu me tung tóe tại đây
            }
        }
    }

    // Hàm tìm kẻ địch gần nhất
    Collider2D GetClosestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, assassinationRange, enemyLayer);

        Collider2D closest = null;
        float minDst = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float dst = Vector2.Distance(transform.position, enemy.transform.position);
            if (dst < minDst)
            {
                minDst = dst;
                closest = enemy;
            }
        }
        return closest;
    }

    // Hàm xoay mặt về kẻ địch
    void FlipTowardsEnemy(Vector3 enemyPos)
    {
        Vector3 direction = enemyPos - transform.position;
        // Nếu kẻ địch ở bên trái mà mình đang quay phải (hoặc ngược lại)
        if (direction.x > 0 && transform.localScale.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= 1;
            transform.localScale = scale;
        }
        else if (direction.x < 0 && transform.localScale.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= 1;
            transform.localScale = scale;
        }
    }

    // Vẽ vòng tròn tầm xa để căn chỉnh trong Editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, assassinationRange);
    }
}