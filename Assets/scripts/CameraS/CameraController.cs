using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float speed;
    private float currentPosX;
    private Vector3 velocity = Vector3.zero;

    // Follow player
    [SerializeField] private Transform player;

    private void Update()
    {
        // LƯU Ý: Ở code cũ, bạn đang có 2 dòng chỉnh transform.position.
        // Dòng 2 (follow player) sẽ ghi đè lên dòng 1 (room camera).
        // Bạn chỉ nên chọn 1 trong 2 cách di chuyển tại một thời điểm.

        // Cách 1: Chỉ chạy theo Player (Dùng cái này cho game đi cảnh thông thường)
        if (player != null)
        {
            // Tôi thêm offset Z = -10 để camera không bị chui vào trong background 2D
            transform.position = new Vector3(player.position.x, player.position.y, -10f);
        }

        // Cách 2: Chuyển Room (Nếu bạn muốn camera mượt mà trôi sang phòng khác)
        // transform.position = Vector3.SmoothDamp(transform.position, new Vector3(currentPosX, transform.position.y, transform.position.z), ref velocity, speed);
    }

    public void MoveToNewRoom(Transform _newRoom)
    {
        currentPosX = _newRoom.position.x;
    }
}