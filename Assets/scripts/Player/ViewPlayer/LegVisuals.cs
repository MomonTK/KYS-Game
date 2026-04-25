using UnityEngine;

public class LegVisuals : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer leftLeg;
    public SpriteRenderer rightLeg;
    public Rigidbody2D rb;

    [Header("Mặc định (Chân trần)")]
    public Sprite defaultBarefootSprite;

    [Header("Cài đặt Bước đi")]
    public float stepSpeed = 15f;
    public float stepHeight = 0.1f;

    private Vector3 leftLegOrigin;
    private Vector3 rightLegOrigin;

    private void Start()
    {
        if (rb == null) rb = GetComponentInParent<Rigidbody2D>();

        if (leftLeg != null) leftLegOrigin = leftLeg.transform.localPosition;
        if (rightLeg != null) rightLegOrigin = rightLeg.transform.localPosition;
    }

    private void Update()
    {
        HandleWalkingEffect();
    }

    void HandleWalkingEffect()
    {
        if (leftLeg == null || rightLeg == null || rb == null) return;

        float currentSpeed = rb.linearVelocity.magnitude;

        if (currentSpeed > 0.1f)
        {
            // Hiệu ứng nhún chân (Sin wave)
            float cycle = Mathf.Sin(Time.time * stepSpeed);

            leftLeg.transform.localPosition = leftLegOrigin + (Vector3.up * cycle * stepHeight);
            rightLeg.transform.localPosition = rightLegOrigin + (Vector3.up * -cycle * stepHeight);
        }
        else
        {
            // Đứng yên -> Về vị trí cũ
            leftLeg.transform.localPosition = Vector3.Lerp(leftLeg.transform.localPosition, leftLegOrigin, Time.deltaTime * 10f);
            rightLeg.transform.localPosition = Vector3.Lerp(rightLeg.transform.localPosition, rightLegOrigin, Time.deltaTime * 10f);
        }
    }

    public void SetShoeSprite(ItemData itemData)
    {
        // 1. Nếu không có giày -> Về chân trần
        if (itemData == null)
        {
            if (leftLeg != null) leftLeg.sprite = defaultBarefootSprite;
            if (rightLeg != null) rightLeg.sprite = defaultBarefootSprite;
            return;
        }

        // 2. Nếu là Giày -> Thay hình giày
        if (itemData is ShoeData)
        {
            ShoeData shoe = (ShoeData)itemData;

            if (shoe.legSprite != null)
            {
                if (leftLeg != null) leftLeg.sprite = shoe.legSprite;
                if (rightLeg != null) rightLeg.sprite = shoe.legSprite;
            }
        }
    }
}