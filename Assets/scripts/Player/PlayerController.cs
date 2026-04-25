using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Cài đặt Lướt (Dash)")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;

    [Header("Cài đặt Đồ họa & Súng")]
    // Kéo chính cái Player vào đây (hoặc để trống code tự tìm)
    [SerializeField] private SpriteRenderer bodyRenderer;

    // Kéo cái WeaponHolder vào đây
    [SerializeField] private Transform weaponHolder;

    [Header("Cài đặt môi trường")]
    [SerializeField] private float swampSlowDown = 0.5f;

    // Biến nội bộ
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movementInput;
    private bool isInSwamp = false;
    private bool isFacingRight = true;

    // Biến Dash
    private bool isDashing = false;
    private bool canDash = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); // Tìm Animator ngay trên Player

        // Nếu quên chưa kéo bodyRenderer thì tự lấy của chính mình
        if (bodyRenderer == null) bodyRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (isDashing) return;

        // 1. Nhận Input
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        movementInput = movementInput.normalized;

        // 2. Dash (Space)
        if (Input.GetKeyDown(KeyCode.Space) && canDash)
        {
            StartCoroutine(DashRoutine());
        }

        // 3. Animation Chạy
        if (anim != null)
        {
            anim.SetBool("Run", movementInput.sqrMagnitude > 0);
            anim.SetFloat("moveX", movementInput.x);
            anim.SetFloat("moveY", movementInput.y);
        }
    }

    private void FixedUpdate()
    {
        if (isDashing) return;

        // 4. Xử lý Lật mặt & Đổi vai súng
        HandleFacing();

        // 5. Tính tốc độ & Di chuyển
        float currentSpeed = CalculateSpeed();
        rb.MovePosition(rb.position + movementInput * (currentSpeed * Time.fixedDeltaTime));
    }

    // --- HÀM LẬT MẶT & ĐỔI VAI SÚNG ---
    private void HandleFacing()
    {
        // Lấy vị trí chuột
        Vector3 mousePos = Input.mousePosition;
        Vector3 playerScreenPoint = Camera.main.WorldToScreenPoint(transform.position);

        // Kiểm tra chuột đang bên PHẢI hay TRÁI
        bool mouseIsRight = mousePos.x > playerScreenPoint.x;

        // Nếu hướng chuột khác với hướng mặt hiện tại -> THÌ LẬT
        if (mouseIsRight != isFacingRight)
        {
            Flip(mouseIsRight);
        }
    }

    void Flip(bool faceRight)
    {
        isFacingRight = faceRight;

        // 1. Lật Nhân Vật (Dùng FlipX của SpriteRenderer)
        // Cách này an toàn, không làm lộn ngược súng
        if (bodyRenderer != null)
        {
            bodyRenderer.flipX = !faceRight; // Nếu quay phải thì không flip (false), quay trái thì flip (true)
        }

        // 2. Lật Vị Trí Súng (Đổi Vai)
        // Súng nhảy từ vai phải (X dương) sang vai trái (X âm)
        if (weaponHolder != null)
        {
            Vector3 weaponPos = weaponHolder.localPosition;

            // Nếu mặt quay phải -> X dương (ví dụ 0.3)
            // Nếu mặt quay trái -> X âm (ví dụ -0.3)
            weaponPos.x = faceRight ? Mathf.Abs(weaponPos.x) : -1 * Mathf.Abs(weaponPos.x);

            weaponHolder.localPosition = weaponPos;
        }
    }

    // --- CÁC HÀM PHỤ TRỢ (Giữ nguyên) ---
    private IEnumerator DashRoutine()
    {
        isDashing = true;
        canDash = false;
        if (anim != null) anim.SetTrigger("Dash");

        Vector2 dashDirection = movementInput;
        // Nếu đứng yên mà Dash -> Lướt theo hướng chuột
        if (dashDirection == Vector2.zero)
        {
            dashDirection = isFacingRight ? Vector2.right : Vector2.left;
        }

        float startTime = Time.time;
        while (Time.time < startTime + dashDuration)
        {
            rb.MovePosition(rb.position + dashDirection * (dashSpeed * Time.fixedDeltaTime));
            yield return null;
        }

        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private float CalculateSpeed()
    {
        float finalSpeed = moveSpeed;
        if (PlayerStats.Instance != null) finalSpeed *= PlayerStats.Instance.moveSpeedModifier;
        if (isInSwamp)
        {
            if (PlayerStats.Instance == null || !PlayerStats.Instance.isImmuneToSwamp)
                finalSpeed *= swampSlowDown;
        }
        return finalSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other) { if (other.CompareTag("Swamp")) isInSwamp = true; }
    private void OnTriggerExit2D(Collider2D other) { if (other.CompareTag("Swamp")) isInSwamp = false; }
}