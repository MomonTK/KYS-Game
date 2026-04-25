using UnityEngine;

public class RotateToMouse : MonoBehaviour
{
    private Camera cam;

    [Header("Chỉnh cái này nếu bị lệch hướng")]
    public float offset = 0f; // Thử nhập: 0, 90, 180, hoặc -90

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // 1. Lấy vị trí chuột
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

        // 2. Tính hướng từ Player đến Chuột
        Vector2 direction = mousePos - transform.position;

        // 3. Tính góc xoay (Trừ 90 độ vì gốc 0 độ của Unity là bên phải, nhưng ta muốn hướng lên)
        // Bạn có thể thử bỏ "- 90" hoặc "+ 90" nếu thấy nón bị lệch hướng
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 4. Xoay
        transform.rotation = Quaternion.AngleAxis(angle + offset, Vector3.forward);
    }
}