using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class FieldOfView : MonoBehaviour
{
    [Header("Cài đặt Tầm Nhìn")]
    public float viewRadius = 7f;      // Tầm xa
    [Range(0, 360)]
    public float viewAngle = 90f;      // Góc mở

    [Header("Cài đặt Vùng Sáng Chân (Tròn)")]
    public float ambientRadius = 2f;   // [MỚI] Bán kính vùng sáng quanh người (thay cho cái Sprite cũ)

    [Header("Cài đặt Layer")]
    public LayerMask obstacleMask;     // Layer của Tường
    public LayerMask targetMask;       // Layer của Địch

    [Header("Cài đặt Độ Mịn (Performance)")]
    public float meshResolution = 0.5f; // Số tia bắn ra trên mỗi độ (Càng cao càng mịn nhưng nặng)

    [Header("Phần Mesh (Tự động gán)")]
    public MeshFilter viewMeshFilter;
    private Mesh viewMesh;

    private Color viewColor = new Color(1f, 1f, 1f, 0.02f); // Màu trắng, độ đậm 30%

    // Danh sách các kẻ địch đang nhìn thấy (để quản lý việc ẩn/hiện)
    private List<Transform> visibleTargets = new List<Transform>();

    private void Start()
    {
        // Tạo một cái Mesh rỗng
        viewMesh = new Mesh();
        viewMesh.name = "View Mesh";
        viewMeshFilter.mesh = viewMesh;

        // --- 1. TỰ ĐỘNG CHỈNH ORDER IN LAYER (Code mới) ---
        // Vì Inspector không hiện, ta dùng code để ép nó nằm lớp giữa (trên đất, dưới người)
        MeshRenderer meshRenderer = viewMeshFilter.GetComponent<MeshRenderer>();
        if (meshRenderer != null)
        {
            meshRenderer.sortingLayerName = "Default"; // Đặt cùng Layer với mọi thứ
            meshRenderer.sortingOrder = 0; // Số 1: Cao hơn đất (0), Thấp hơn Enemy (10)
        }
        // -------------------------------------------------

        // Bắt đầu quy trình tìm mục tiêu (Chạy ngầm mỗi 0.2 giây)
        StartCoroutine("FindTargetsWithDelay", 0.05f);
    }

    // Coroutine giúp game không bị lag (không cần check mỗi khung hình)
    IEnumerator FindTargetsWithDelay(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);
            FindVisibleTargets();
        }
    }

    private void LateUpdate()
    {
        // Vẽ tầm nhìn liên tục theo vị trí nhân vật
        DrawFieldOfView();
    }

    // --- LOGIC TÌM VÀ ẨN/HIỆN KẺ ĐỊCH (ĐÃ NÂNG CẤP) ---
    void FindVisibleTargets()
    {
        List<Transform> currentVisibleTargets = new List<Transform>();

        // 1. Tìm tất cả trong bán kính
        Collider2D[] targetsInViewRadius = Physics2D.OverlapCircleAll(transform.position, viewRadius, targetMask);

        for (int i = 0; i < targetsInViewRadius.Length; i++)
        {
            Transform target = targetsInViewRadius[i].transform;

            // [QUAN TRỌNG] Chuyển hết về Vector2 để tính toán chuẩn Top-Down (Bỏ qua độ cao Z)
            Vector2 targetPos2D = new Vector2(target.position.x, target.position.y);
            Vector2 myPos2D = new Vector2(transform.position.x, transform.position.y);
            Vector2 dirToTarget = (targetPos2D - myPos2D).normalized;
            float dstToTarget = Vector2.Distance(myPos2D, targetPos2D);

            bool inAmbient = dstToTarget < ambientRadius;

            // Điều kiện 2: Nằm trong hình nón (Cone) -> Phải đúng góc nhìn
            bool inCone = (dstToTarget < viewRadius) && (Vector2.Angle(transform.right, dirToTarget) < viewAngle / 2);

            // Nếu thỏa mãn 1 trong 2 điều kiện -> Kiểm tra tường
            if (inAmbient || inCone)
            {
                // 3. Bắn tia Raycast kiểm tra tường
                // [LƯU Ý] obstacleMask KHÔNG ĐƯỢC chứa Layer của Enemy
                if (!Physics2D.Raycast(myPos2D, dirToTarget, dstToTarget, obstacleMask))
                {
                    currentVisibleTargets.Add(target);

                    // [DEBUG] Vẽ tia màu xanh lá nối đến kẻ địch khi nhìn thấy (Xem trong cửa sổ Scene)
                    Debug.DrawLine(transform.position, target.position, Color.green);
                }
                else
                {
                    // [DEBUG] Vẽ tia màu đỏ nếu bị tường che
                    Debug.DrawLine(transform.position, target.position, Color.red);
                }
            }
        }

        // 4. XỬ LÝ ẨN/HIỆN (Giữ nguyên logic cũ rất tốt)
        foreach (Transform oldTarget in visibleTargets)
        {
            if (!currentVisibleTargets.Contains(oldTarget))
            {
                if (oldTarget != null) ToggleVisibility(oldTarget, false);
            }
        }

        foreach (Transform newTarget in currentVisibleTargets)
        {
            if (newTarget != null) ToggleVisibility(newTarget, true);
        }

        visibleTargets = new List<Transform>(currentVisibleTargets);
    }

    // Hàm phụ trợ để Bật/Tắt hình ảnh (Sprite và Canvas máu)
    void ToggleVisibility(Transform target, bool isVisible)
    {
        // Tìm tất cả SpriteRenderer trên kẻ địch (bao gồm cả súng ống, phụ kiện)
        SpriteRenderer[] renderers = target.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer r in renderers)
        {
            r.enabled = isVisible;
        }

        // Tìm tất cả Canvas (thanh máu) trên kẻ địch
        Canvas[] canvases = target.GetComponentsInChildren<Canvas>();
        foreach (Canvas c in canvases)
        {
            c.enabled = isVisible;
        }
    }

    // --- HÀM VẼ TẦM NHÌN (Core Logic) ---
    void DrawFieldOfView()
    {
        // 1. Tính toán số lượng tia cần bắn
        int stepCount = Mathf.RoundToInt(360 * meshResolution);
        float stepAngleSize = 360f / stepCount;

        List<Vector3> viewPoints = new List<Vector3>();

        for (int i = 0; i < stepCount; i++)
        {
            // Tính góc hiện tại trong vòng lặp 360
            float currentAngle = transform.eulerAngles.z - 180 + stepAngleSize * i;

            // Kiểm tra xem góc này có nằm trong vùng Đèn Pin (viewAngle) không?
            // Mathf.DeltaAngle giúp tính góc lệch ngắn nhất
            float angleDiff = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, currentAngle));
            bool isInsideCone = angleDiff < viewAngle / 2;

            // Nếu trong nón -> Dùng viewRadius (Xa)
            // Nếu ngoài nón -> Dùng ambientRadius (Gần - vùng chân)
            float range = isInsideCone ? viewRadius : ambientRadius;

            ViewCastInfo newViewCast = ViewCast(currentAngle, range);
            viewPoints.Add(newViewCast.point);
        }

        // 3. Tạo lưới (Mesh) từ các điểm tia bắn trúng
        int vertexCount = viewPoints.Count + 1;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[(vertexCount - 2) * 3];

        // Mảng màu để làm hiệu ứng mờ dần
        Color[] colors = new Color[vertexCount];

        vertices[0] = Vector3.zero; // Tâm của nón là vị trí nhân vật (Local 0,0)

        // MỚI (Trắng dịu): Màu Trắng (1,1,1) và Alpha thấp (0.3f)
        // Bạn có thể tăng giảm số 0.3f này để chỉnh độ sáng tối (ví dụ 0.2f thì tối hơn, 0.5f thì sáng hơn)
        colors[0] = viewColor;

        for (int i = 0; i < vertexCount - 1; i++)
        {
            // Chuyển đổi từ World Space về Local Space để vẽ Mesh đúng vị trí
            vertices[i + 1] = transform.InverseTransformPoint(viewPoints[i]);

            // Logic màu rìa (giống bài trước)
                colors[i + 1] = viewColor; // Trúng tường -> Sáng
            
            if (i < vertexCount - 2)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
        }

        // 4. Cập nhật Mesh
        viewMesh.Clear();
        viewMesh.vertices = vertices;
        viewMesh.triangles = triangles;
        viewMesh.colors = colors; // Gán màu vào Mesh
        viewMesh.RecalculateNormals();
    }

    // Hàm bắn tia (đã update để nhận tham số range động)
    ViewCastInfo ViewCast(float globalAngle, float range)
    {
        Vector3 dir = DirFromAngle(globalAngle, true);
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, range, obstacleMask);

        if (hit.collider != null)
        {
            return new ViewCastInfo(true, hit.point, hit.distance, globalAngle);
        }
        else
        {
            return new ViewCastInfo(false, transform.position + dir * range, range, globalAngle);
        }
    }

    // Hàm đổi Độ sang Vector hướng
    public Vector3 DirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.z;
        }
        // Công thức lượng giác (Lưu ý: Unity 0 độ là bên Phải, 90 độ là Trên)
        // Ta dùng Sin Cos để tính ra hướng X, Y
        // X = Cos, Y = Sin (Không dùng dấu âm nữa)
        return new Vector3(Mathf.Cos(angleInDegrees * Mathf.Deg2Rad), Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0);
    }

    // Struct lưu thông tin tia bắn
    public struct ViewCastInfo
    {
        public bool hit;
        public Vector3 point;
        public float dst;
        public float angle;

        public ViewCastInfo(bool _hit, Vector3 _point, float _dst, float _angle)
        {
            hit = _hit;
            point = _point;
            dst = _dst;
            angle = _angle;
        }
    }
}