using System;
using UnityEngine;
using UnityEngine.UI;

public enum BorderRayTheme
{
    Gold,
    Fire,
    Lava,
    Dragon,
    Ice,
    Frost,
    Water,
    Wind,
    Lightning,
    Plasma,
    Poison,
    Toxic,
    Nature,
    Emerald,
    Ruby,
    Sapphire,
    Amethyst,
    Holy,
    Shadow,
    Void,
    Blood,
    Arcane,
    Cosmic,
    Aurora,
    Sunset,
    NeonCyan,
    NeonPink,
    Matrix,
    Steel,
    Rainbow,
    Custom
}

[Serializable]
public struct BorderRayStyle
{
    public Color head, mid, tail;
    public float speed;
    [Range(1, 8)] public int count;
    [Range(0.02f, 1f)] public float length;
    [Range(0.004f, 0.06f)] public float glow;
    [Range(0f, 0.03f)] public float jitter;
    [Range(0f, 1f)] public float flicker, sparkle, rainbow;
    public bool counterRay;
    [Range(0f, 1f)] public float baseRing;

    public BorderRayStyle(Color head, Color mid, Color tail, float speed, int count, float length, float glow,
                          float jitter, float flicker, float sparkle, float rainbow, bool counterRay, float baseRing)
    {
        this.head = head; this.mid = mid; this.tail = tail;
        this.speed = speed; this.count = count; this.length = length; this.glow = glow;
        this.jitter = jitter; this.flicker = flicker; this.sparkle = sparkle; this.rainbow = rainbow;
        this.counterRay = counterRay; this.baseRing = baseRing;
    }
}

/// <summary>Gắn vào UI Image/RawImage (hoặc Quad) để có tia sáng chạy dọc viền.</summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public class BorderRayVFX : MonoBehaviour
{
    [SerializeField] private Shader shader;
    [SerializeField] private BorderRayTheme theme = BorderRayTheme.Gold;
    [Tooltip("Chỉ dùng khi Theme = Custom")]
    [SerializeField] private BorderRayStyle custom =
        new BorderRayStyle(Color.white, Color.yellow, Color.red, 0.45f, 2, 0.34f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f);
    [Range(0f, 3f)] [SerializeField] private float intensity = 1f;
    [Range(0f, 3f)] [SerializeField] private float speedMultiplier = 1f;

    [Header("Hình dạng (tỉ lệ theo cạnh ngắn)")]
    [SerializeField] private float margin = 58f / 512f;
    [SerializeField] private float cornerRadius = 67f / 512f;
    [SerializeField] private float thickness = 12f / 512f;

    private Material material;
    private Graphic graphic;
    private Renderer quad;

    public BorderRayTheme Theme
    {
        get => theme;
        set { theme = value; Apply(); }
    }

    private static Color Hex(int rgb) =>
        new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    // Thứ tự khớp với enum BorderRayTheme
    private static readonly BorderRayStyle[] Presets =
    {
        new BorderRayStyle(Hex(0xFFF8DC), Hex(0xFFC233), Hex(0xB35A00), 0.45f, 2, 0.34f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFF3A0), Hex(0xFF6A00), Hex(0xA00000), 0.6f, 2, 0.4f, 0.026f, 0.006f, 0.6f, 0.6f, 0f, false, 0.3f),
        new BorderRayStyle(Hex(0xFFD060), Hex(0xFF3B00), Hex(0x4A0000), 0.22f, 3, 0.3f, 0.028f, 0.005f, 0.45f, 0.2f, 0f, false, 0.45f),
        new BorderRayStyle(Hex(0xFFF0C0), Hex(0xFF2A2A), Hex(0x7A0030), 0.55f, 1, 0.7f, 0.03f, 0.007f, 0.35f, 0.6f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x7FE3FF), Hex(0x1C4FD8), 0.35f, 2, 0.38f, 0.018f, 0f, 0f, 0.8f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xC8F4FF), Hex(0x5FA8D8), 0.18f, 4, 0.18f, 0.022f, 0.002f, 0.1f, 1f, 0f, false, 0.45f),
        new BorderRayStyle(Hex(0xE8FFFF), Hex(0x22B8FF), Hex(0x0033A0), 0.3f, 3, 0.3f, 0.022f, 0.004f, 0f, 0.2f, 0f, false, 0.4f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xA8FFD8), Hex(0x1F9C77), 0.95f, 3, 0.28f, 0.016f, 0.005f, 0.15f, 0.2f, 0f, false, 0.25f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x8FB8FF), Hex(0x5A20FF), 1.1f, 2, 0.3f, 0.02f, 0.018f, 0.6f, 0.4f, 0f, false, 0.25f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xFF4DFF), Hex(0x3A00C0), 0.75f, 3, 0.28f, 0.028f, 0.009f, 0.3f, 0.3f, 0f, true, 0.25f),
        new BorderRayStyle(Hex(0xEEFFB0), Hex(0x7CFF1E), Hex(0x1F5C00), 0.32f, 3, 0.3f, 0.026f, 0.006f, 0.35f, 0.5f, 0f, false, 0.3f),
        new BorderRayStyle(Hex(0xFFFFC0), Hex(0xC6FF00), Hex(0x6A00A8), 0.5f, 2, 0.45f, 0.028f, 0.008f, 0.3f, 0.4f, 0f, false, 0.3f),
        new BorderRayStyle(Hex(0xF4FFD0), Hex(0x58E05A), Hex(0x0E6B3A), 0.25f, 3, 0.32f, 0.02f, 0.003f, 0f, 0.6f, 0f, false, 0.4f),
        new BorderRayStyle(Hex(0xE6FFF4), Hex(0x00E59B), Hex(0x00543C), 0.4f, 2, 0.36f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFE0E8), Hex(0xFF1F5A), Hex(0x6E0020), 0.4f, 2, 0.36f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xE0ECFF), Hex(0x2F6BFF), Hex(0x0A126E), 0.4f, 2, 0.36f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xF6E8FF), Hex(0xB45CFF), Hex(0x3B0A78), 0.4f, 2, 0.36f, 0.02f, 0f, 0f, 0.5f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xFFF1A8), Hex(0xD89B2B), 0.28f, 4, 0.22f, 0.034f, 0f, 0f, 0.8f, 0f, false, 0.55f),
        new BorderRayStyle(Hex(0xD9B8FF), Hex(0x6A1FB0), Hex(0x12001F), 0.3f, 2, 0.5f, 0.032f, 0.01f, 0.4f, 0.3f, 0f, false, 0.35f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x8A2BE2), Hex(0x05001A), 0.55f, 1, 0.8f, 0.03f, 0.006f, 0.2f, 0.7f, 0f, true, 0.25f),
        new BorderRayStyle(Hex(0xFFB0B0), Hex(0xD00018), Hex(0x2A0000), 0.2f, 2, 0.55f, 0.022f, 0.004f, 0.3f, 0f, 0f, false, 0.4f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x5CF2FF), Hex(0xA23CFF), 0.45f, 2, 0.4f, 0.024f, 0.003f, 0.1f, 0.8f, 0f, true, 0.3f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x8C7BFF), Hex(0x101850), 0.2f, 3, 0.32f, 0.028f, 0.002f, 0f, 1f, 0.25f, false, 0.3f),
        new BorderRayStyle(Hex(0xF0FFFA), Hex(0x3CFFB4), Hex(0x7A3CFF), 0.18f, 2, 0.48f, 0.032f, 0.006f, 0.15f, 0.3f, 0.2f, false, 0.3f),
        new BorderRayStyle(Hex(0xFFF0C8), Hex(0xFF8A5B), Hex(0x8E2A8B), 0.28f, 2, 0.45f, 0.024f, 0f, 0f, 0.3f, 0f, false, 0.4f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0x00F6FF), Hex(0x0066AA), 0.65f, 2, 0.3f, 0.03f, 0f, 0f, 0f, 0f, true, 0.45f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xFF2EA6), Hex(0x80005C), 0.65f, 2, 0.3f, 0.03f, 0f, 0f, 0f, 0f, true, 0.45f),
        new BorderRayStyle(Hex(0xE0FFE0), Hex(0x00FF41), Hex(0x003B00), 0.55f, 6, 0.11f, 0.016f, 0f, 0.7f, 0.2f, 0f, false, 0.25f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xC9D6E3), Hex(0x4A5668), 0.5f, 1, 0.3f, 0.014f, 0f, 0f, 0.3f, 0f, false, 0.5f),
        new BorderRayStyle(Hex(0xFFFFFF), Hex(0xFF5050), Hex(0x5050FF), 0.4f, 3, 0.32f, 0.024f, 0f, 0f, 0.4f, 1f, false, 0.3f),
    };

    private void Reset() => shader = Shader.Find("VFX/BorderRay");

    private void OnEnable()
    {
        if (shader == null) shader = Shader.Find("VFX/BorderRay");
        if (shader == null) { Debug.LogError("Không tìm thấy shader VFX/BorderRay", this); return; }

        material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        graphic = GetComponent<Graphic>();
        quad = GetComponent<Renderer>();
        if (graphic != null) graphic.material = material;
        else if (quad != null) quad.sharedMaterial = material;
        Apply();
    }

    private void OnDisable()
    {
        if (graphic != null) graphic.material = null;
        if (material == null) return;
        if (Application.isPlaying) Destroy(material); else DestroyImmediate(material);
        material = null;
    }

    private void OnValidate() => Apply();

    private void OnRectTransformDimensionsChange() => Apply();

    public void Apply()
    {
        if (material == null) return;
        BorderRayStyle s = theme == BorderRayTheme.Custom ? custom : Presets[(int)theme];

        material.SetColor("_HeadColor", s.head);
        material.SetColor("_MidColor", s.mid);
        material.SetColor("_TailColor", s.tail);
        material.SetFloat("_Speed", s.speed * speedMultiplier);
        material.SetFloat("_Count", s.count);
        material.SetFloat("_Length", s.length);
        material.SetFloat("_GlowWidth", s.glow);
        material.SetFloat("_Jitter", s.jitter);
        material.SetFloat("_Flicker", s.flicker);
        material.SetFloat("_Sparkle", s.sparkle);
        material.SetFloat("_Rainbow", s.rainbow);
        material.SetFloat("_Counter", s.counterRay ? 1f : 0f);
        material.SetFloat("_BaseAlpha", s.baseRing);
        material.SetFloat("_Intensity", intensity);
        material.SetFloat("_Margin", margin);
        material.SetFloat("_Radius", cornerRadius);
        material.SetFloat("_Thickness", thickness);

        Vector2 size = transform is RectTransform rt ? rt.rect.size : (Vector2)transform.lossyScale;
        float min = Mathf.Max(0.0001f, Mathf.Min(Mathf.Abs(size.x), Mathf.Abs(size.y)));
        material.SetVector("_Aspect", new Vector4(Mathf.Abs(size.x) / min, Mathf.Abs(size.y) / min, 0f, 0f));

        // Để bản sao material do Mask tạo ra cũng cập nhật theo
        if (graphic != null) graphic.SetMaterialDirty();
    }
}
