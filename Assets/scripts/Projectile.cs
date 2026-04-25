using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] public float damage;
    [SerializeField] private float speed;

    // Đã xóa biến direction vì không dùng trong top-down
    private bool hit;
    private float lifetime;

    private BoxCollider2D boxCollider;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (hit) return;

        // THAY ĐỔI QUAN TRỌNG:
        // Di chuyển viên đạn theo hướng bên phải của chính nó (Local Axis)
        // Vì bên PlayerAttacks ta đã xoay viên đạn hướng về phía chuột rồi, 
        // nên lệnh này sẽ khiến đạn bay thẳng tới mục tiêu.
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        lifetime += Time.deltaTime;
        if (lifetime > 5) gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("explode");

        // Giữ nguyên logic gây damage cũ của bạn
        if (collision.tag == "Enemy")
        {
            // Kiểm tra null để tránh lỗi nếu quái chưa gắn script Heal
            if (collision.GetComponent<Health>() != null)
                collision.GetComponent<Health>().TakeDamage(damage);
        }
        else if (collision.tag == "Player")
        {
            hit = false;
        }
    }

    // THAY ĐỔI: Hàm này không cần nhận tham số float _direction nữa
    public void SetDirection()
    {
        lifetime = 0;
        gameObject.SetActive(true);
        hit = false;
        boxCollider.enabled = true;

        // THAY ĐỔI: Reset lại kích thước về chuẩn (1,1,1)
        // Không cần lật hình (Scale -1) nữa vì ta đã xoay rotation rồi
        transform.localScale = Vector3.one;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}