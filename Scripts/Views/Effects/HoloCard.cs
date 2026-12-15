using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Gắn vào object có Image / RawImage / SpriteRenderer đang dùng material Custom/TCGHolo
public class HoloCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [Header("Nghiêng thẻ")]
    public bool rotateCard = true;
    public float maxAngle = 12f;
    public float smooth = 8f;

    [Header("Tự khoe thẻ khi không rê chuột")]
    public bool autoShowcase = true;
    public float idleSway = 0.7f;        // độ nghiêng khi lượn hình số 8
    public float idleSpeed = 1.2f;
    public float floatHeight = 10f;      // UI: pixel, SpriteRenderer: dùng khoảng 0.1
    public float showInterval = 4f;      // bao lâu khoe một lần (giây)
    public float showDuration = 1.2f;
    public float showScale = 0.08f;      // phóng to thêm 8% lúc khoe
    public bool fullSpin = false;        // xoay trọn 1 vòng lúc khoe

    static readonly int TiltId = Shader.PropertyToID("_Tilt");
    static readonly int UVRectId = Shader.PropertyToID("_UVRect");
    static readonly int AspectId = Shader.PropertyToID("_Aspect");
    static readonly int FlashId = Shader.PropertyToID("_Flash");

    Graphic graphic;
    SpriteRenderer spriteRenderer;
    MaterialPropertyBlock block;
    Material instance;
    Quaternion baseRotation;
    Vector2 tilt, pointer;
    bool hovering;
    Vector3 baseScale, floatOffset;
    float idleTime, flash, spin;

    void Awake()
    {
        graphic = GetComponent<Graphic>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseRotation = transform.localRotation;
        baseScale = transform.localScale;

        // Mỗi thẻ UI cần material riêng để không đè thông số của nhau
        if (graphic != null)
        {
            instance = new Material(graphic.material);
            graphic.material = instance;
        }
        else
        {
            block = new MaterialPropertyBlock();
        }
    }

    void OnDestroy()
    {
        if (instance != null) Destroy(instance);
    }

    void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        bool showing = autoShowcase && !hovering;
        idleTime = showing ? idleTime + dt : 0f;

        // Lượn hình số 8 để ánh màu chạy khắp mặt thẻ
        float t = Time.unscaledTime * idleSpeed;
        Vector2 target = hovering ? pointer
                       : showing ? new Vector2(Mathf.Sin(t), Mathf.Sin(t * 2f) * 0.5f) * idleSway
                       : Vector2.zero;
        tilt = Vector2.Lerp(tilt, target, 1f - Mathf.Exp(-smooth * dt));

        // Định kỳ "khoe": phóng to, loé sáng, (tuỳ chọn) xoay vòng
        float cycle = Mathf.Max(showInterval, showDuration);
        float local = idleTime % cycle;
        bool inShow = showing && local < showDuration;
        float progress = inShow ? local / showDuration : 0f;
        flash = progress;
        float pulse = Mathf.Sin(progress * Mathf.PI);
        spin = (fullSpin && inShow) ? Mathf.SmoothStep(0f, 360f, progress) : 0f;

        float blend = 1f - Mathf.Exp(-smooth * dt);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * (1f + pulse * showScale), blend);

        // Bồng bềnh lên xuống (cộng phần chênh lệch nên không phá vị trí gốc)
        Vector3 offset = showing ? Vector3.up * (Mathf.Sin(t * 1.3f) * floatHeight) : Vector3.zero;
        offset = Vector3.Lerp(floatOffset, offset, blend);
        transform.localPosition += offset - floatOffset;
        floatOffset = offset;

        if (rotateCard)
            transform.localRotation = baseRotation * Quaternion.Euler(tilt.y * maxAngle, -tilt.x * maxAngle + spin, 0f);

        Vector4 uvRect = new Vector4(0, 0, 1, 1);
        float aspect = 1f;

        Sprite sprite = null;
        if (graphic is Image image) sprite = image.overrideSprite;
        else if (spriteRenderer != null) sprite = spriteRenderer.sprite;

        if (sprite != null)
        {
            Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
            uvRect = new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y);
            aspect = sprite.rect.width / sprite.rect.height;
        }

        if (graphic != null)
        {
            if (graphic is RawImage raw)
                uvRect = new Vector4(raw.uvRect.x, raw.uvRect.y, raw.uvRect.width, raw.uvRect.height);

            Rect r = graphic.rectTransform.rect;
            if (r.height > 0) aspect = r.width / r.height;

            Apply(instance, uvRect, aspect);
            // Khi nằm trong Mask, UI dùng một bản sao material khác
            Material rendering = graphic.materialForRendering;
            if (rendering != instance) Apply(rendering, uvRect, aspect);
        }
        else if (spriteRenderer != null)
        {
            spriteRenderer.GetPropertyBlock(block);
            block.SetVector(TiltId, tilt);
            block.SetVector(UVRectId, uvRect);
            block.SetFloat(AspectId, aspect);
            block.SetFloat(FlashId, flash);
            spriteRenderer.SetPropertyBlock(block);
        }
    }

    void Apply(Material m, Vector4 uvRect, float aspect)
    {
        m.SetVector(TiltId, tilt);
        m.SetVector(UVRectId, uvRect);
        m.SetFloat(AspectId, aspect);
        m.SetFloat(FlashId, flash);
    }

    public void OnPointerEnter(PointerEventData e) { hovering = true; UpdatePointer(e); }
    public void OnPointerMove(PointerEventData e) { UpdatePointer(e); }
    public void OnPointerExit(PointerEventData e) { hovering = false; }

    void UpdatePointer(PointerEventData e)
    {
        var rt = transform as RectTransform;
        if (rt == null) return;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.enterEventCamera, out Vector2 p)) return;

        Rect r = rt.rect;
        pointer = new Vector2(
            Mathf.Clamp((p.x - r.center.x) / (r.width * 0.5f), -1f, 1f),
            Mathf.Clamp((p.y - r.center.y) / (r.height * 0.5f), -1f, 1f));
    }
}
