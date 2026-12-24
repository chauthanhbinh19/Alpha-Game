using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum WarningBandTheme
{
    Cyberpunk,
    Caution,
    Danger,
    Toxic,
    Cyber,
    NeonPink,
    Ice,
    Fire,
    Matrix,
    Arcane,
    Police,
    Rainbow,
    Custom
}

[Serializable]
public struct WarningBandStyle
{
    public Color lineColor, word1, word2, word3;      // màu chữ: từ thứ 1, thứ 2, các từ còn lại
    [Range(0f, 1f)] public float backAlpha;           // nền tối phía sau line
    public float speed;                               // đơn vị = chiều cao line / giây
    [Range(0f, 1f)] public float flicker, sweep, rainbow;

    public WarningBandStyle(Color lineColor, Color word1, Color word2, Color word3, float backAlpha,
                            float speed, float flicker, float sweep, float rainbow)
    {
        this.lineColor = lineColor; this.word1 = word1; this.word2 = word2; this.word3 = word3;
        this.backAlpha = backAlpha; this.speed = speed;
        this.flicker = flicker; this.sweep = sweep; this.rainbow = rainbow;
    }
}

/// <summary>Hai line mũi tên neon trên/dưới, chữ ở giữa, ôm quanh khối hộp với góc bo tròn.</summary>
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class WarningBandVFX : MonoBehaviour
{
    [Header("Shader (tự gán khi Add Component)")]
    [SerializeField] private Shader bandShader;
    [SerializeField] private Shader textShader;

    [Header("Khối cần bao quanh")]
    [Tooltip("Kéo cube vào đây để tự khớp vị trí, góc xoay và kích thước")]
    [SerializeField] private Renderer target;
    [SerializeField] private Vector3 size = Vector3.one;
    [SerializeField] private float heightOffset = 0f;
    [SerializeField, Min(0f)] private float cornerRadius = 0.12f;
    [SerializeField, Min(0f)] private float surfaceOffset = 0.015f;

    [Header("Hai line mũi tên")]
    [SerializeField, Min(0.01f)] private float lineHeight = 0.08f;
    [Tooltip("Khoảng cách từ tâm line trên đến tâm line dưới")]
    [SerializeField, Min(0.02f)] private float lineSpacing = 0.34f;
    [SerializeField, Range(0.4f, 1.5f)] private float chevronPitch = 0.68f;
    [SerializeField, Range(0.2f, 0.8f)] private float chevronThickness = 0.5f;
    [SerializeField, Range(0f, 1f)] private float chevronSlant = 0.6f;
    [SerializeField, Range(0.05f, 0.6f)] private float glowWidth = 0.2f;
    [SerializeField] private bool reverseBottomLine = false;

    [Header("Theme")]
    [SerializeField] private WarningBandTheme theme = WarningBandTheme.Cyberpunk;
    [Tooltip("Chỉ dùng khi Theme = Custom")]
    [SerializeField] private WarningBandStyle custom = new WarningBandStyle(
        Color.yellow, Color.yellow, Color.red, Color.magenta, 0f, 0.9f, 0f, 0.3f, 0f);

    [Header("Chữ ở giữa (để trống = chỉ có 2 line)")]
    [SerializeField] private string message = "CYBERPUNK WARNING BADGES";
    [Tooltip("0 = tự tính số lần lặp")]
    [SerializeField, Range(0, 12)] private int textRepeat = 0;
    [Tooltip("Chiều cao chữ in hoa")]
    [SerializeField, Min(0.01f)] private float textHeight = 0.14f;
    [SerializeField, Range(0f, 2f)] private float textGlow = 1f;
    [Tooltip("Để trống = Barlow Condensed (trong thư mục Resources)")]
    [SerializeField] private Font font;

    [Header("Chuyển động")]
    [SerializeField, Range(-3f, 3f)] private float speedMultiplier = 1f;
    [Tooltip("Số âm: chữ chạy sang trái")]
    [SerializeField, Range(-3f, 3f)] private float textSpeed = -0.5f;
    [SerializeField, Range(0f, 3f)] private float intensity = 1f;

    private const int FontPixels = 96;
    private const int GlyphSlices = 6;
    private const float GlowPad = 1.3f;              // phần lề chứa ánh sáng toả, theo chiều cao line

    private Mesh mesh;
    private Material bandMaterial, textMaterial;
    private Font activeFont;
    private float travelled;
    private FontStyle fontStyle;

    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    private readonly List<Color> colors = new List<Color>();
    private readonly List<int> bandTriangles = new List<int>();
    private readonly List<int> textTriangles = new List<int>();

    // Kích thước đường bo góc (tính lại mỗi lần dựng)
    private float halfX, halfZ, radius, straightX, straightZ, arcLength, perimeter;

    public WarningBandTheme Theme { get => theme; set { theme = value; Rebuild(); } }
    public string Message { get => message; set { message = value; Rebuild(); } }

    private static Color Hex(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    // Thứ tự khớp với enum WarningBandTheme
    private static readonly WarningBandStyle[] Presets =
    {
        new WarningBandStyle(Hex(0xFFE000), Hex(0xFFE600), Hex(0xFF2A45), Hex(0xFF5A55), 0f, 0.9f, 0f, 0.3f, 0f),
        new WarningBandStyle(Hex(0xFFB800), Hex(0xFFB800), Hex(0xFFFFFF), Hex(0xFFD24A), 0f, 0.8f, 0f, 0.2f, 0f),
        new WarningBandStyle(Hex(0xFF1F30), Hex(0xFF2436), Hex(0xFF8A20), Hex(0xFF4A55), 0f, 1.3f, 0.15f, 0.5f, 0f),
        new WarningBandStyle(Hex(0x8CFF14), Hex(0xA6FF1E), Hex(0xE8FF40), Hex(0x3FE060), 0f, 0.8f, 0.25f, 0.3f, 0f),
        new WarningBandStyle(Hex(0x00E8FF), Hex(0x00E8FF), Hex(0xFF2EC4), Hex(0x9A6BFF), 0f, 1.1f, 0.1f, 0.8f, 0f),
        new WarningBandStyle(Hex(0xFF2EA6), Hex(0xFF2EA6), Hex(0xB44CFF), Hex(0xFF70C0), 0f, 1f, 0f, 0.5f, 0f),
        new WarningBandStyle(Hex(0x5CCBFF), Hex(0x9AEAFF), Hex(0x3C8CFF), Hex(0xC8F4FF), 0f, 0.5f, 0f, 0.8f, 0f),
        new WarningBandStyle(Hex(0xFF6A00), Hex(0xFFB000), Hex(0xFF2A00), Hex(0xFF7A20), 0f, 1.4f, 0.45f, 0.6f, 0f),
        new WarningBandStyle(Hex(0x00FF41), Hex(0x00FF41), Hex(0x80FF9A), Hex(0x00B82E), 0f, 1.3f, 0.55f, 0.3f, 0f),
        new WarningBandStyle(Hex(0x9A5CFF), Hex(0xA066FF), Hex(0x5CF2FF), Hex(0xD08CFF), 0f, 0.7f, 0.1f, 0.9f, 0f),
        new WarningBandStyle(Hex(0x1E6BFF), Hex(0x1E6BFF), Hex(0xFF1E3C), Hex(0xFFFFFF), 0f, 1.6f, 0f, 0.6f, 0f),
        new WarningBandStyle(Hex(0xFF4040), Hex(0xFFE600), Hex(0xFF2A70), Hex(0x30D0FF), 0f, 1f, 0f, 0.4f, 1f),
    };

    private void Reset()
    {
        bandShader = Shader.Find("VFX/WarningBand");
        textShader = Shader.Find("VFX/WarningBandText");
    }

    private void OnEnable()
    {
        if (bandShader == null) bandShader = Shader.Find("VFX/WarningBand");
        if (textShader == null) textShader = Shader.Find("VFX/WarningBandText");
        if (bandShader == null || textShader == null)
        {
            Debug.LogError("Thiếu shader VFX/WarningBand hoặc VFX/WarningBandText", this);
            return;
        }

        // Font riêng dùng nét gốc, font có sẵn của Unity thì in đậm
        activeFont = font != null ? font : Resources.Load<Font>("BarlowCondensed-SemiBold");
        fontStyle = FontStyle.Normal;
        if (activeFont == null)
        {
#if UNITY_2022_2_OR_NEWER
            activeFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            activeFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
            fontStyle = FontStyle.Bold;
        }

        mesh = new Mesh { name = "WarningBand", hideFlags = HideFlags.HideAndDontSave, indexFormat = IndexFormat.UInt32 };
        mesh.MarkDynamic();
        bandMaterial = new Material(bandShader) { hideFlags = HideFlags.HideAndDontSave };
        textMaterial = new Material(textShader) { hideFlags = HideFlags.HideAndDontSave };

        GetComponent<MeshFilter>().sharedMesh = mesh;
        var meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterials = new[] { bandMaterial, textMaterial };
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        Rebuild();
    }

    private void OnDisable()
    {
        Release(mesh);
        Release(bandMaterial);
        Release(textMaterial);
        mesh = null;
        bandMaterial = textMaterial = null;
    }

    private static void Release(UnityEngine.Object obj)
    {
        if (obj == null) return;
        if (Application.isPlaying) Destroy(obj); else DestroyImmediate(obj);
    }

    private void LateUpdate()
    {
        if (Application.isPlaying) travelled += Time.deltaTime * CurrentStyle().speed * speedMultiplier;
        Rebuild();
    }

    private WarningBandStyle CurrentStyle() =>
        theme == WarningBandTheme.Custom ? custom : Presets[(int)theme];

    private void Rebuild()
    {
        if (mesh == null) return;
        WarningBandStyle style = CurrentStyle();
        Vector3 box = FitTarget();

        // Góc bo càng lớn thì dải phải càng xa mặt khối để không cắt vào cạnh nhọn
        float r = Mathf.Max(0.001f, cornerRadius);
        float gap = Mathf.Max(surfaceOffset, r * 0.2929f + 0.004f);
        halfX = box.x * 0.5f + gap;
        halfZ = box.z * 0.5f + gap;
        radius = Mathf.Min(r, Mathf.Min(halfX, halfZ));
        straightX = 2f * (halfX - radius);
        straightZ = 2f * (halfZ - radius);
        arcLength = 0.5f * Mathf.PI * radius;
        perimeter = 2f * (straightX + straightZ) + 4f * arcLength;

        vertices.Clear(); uvs.Clear(); colors.Clear(); bandTriangles.Clear(); textTriangles.Clear();

        float total = perimeter / lineHeight;        // chu vi tính theo chiều cao line
        float half = lineSpacing * 0.5f;
        BuildLine(heightOffset + half, false);
        BuildLine(heightOffset - half, reverseBottomLine);
        BuildText(style);

        int chevrons = Mathf.Max(1, Mathf.RoundToInt(total / chevronPitch));

        mesh.Clear();
        mesh.subMeshCount = 2;
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(bandTriangles, 0);
        mesh.SetTriangles(textTriangles, 1);
        mesh.RecalculateBounds();

        bandMaterial.SetColor("_Color", style.lineColor);
        bandMaterial.SetFloat("_BackAlpha", style.backAlpha);
        bandMaterial.SetFloat("_Offset", Mathf.Repeat(travelled, total));
        bandMaterial.SetFloat("_Total", total);
        bandMaterial.SetFloat("_Pitch", total / chevrons);
        bandMaterial.SetFloat("_Duty", chevronThickness);
        bandMaterial.SetFloat("_Slant", chevronSlant);
        bandMaterial.SetFloat("_Glow", glowWidth);
        bandMaterial.SetFloat("_Flicker", style.flicker);
        bandMaterial.SetFloat("_Sweep", style.sweep);
        bandMaterial.SetFloat("_Rainbow", style.rainbow);
        bandMaterial.SetFloat("_Intensity", intensity);

        textMaterial.mainTexture = activeFont != null ? activeFont.material.mainTexture : null;
        textMaterial.SetFloat("_Intensity", intensity);
    }

    private Vector3 FitTarget()
    {
        if (target == null) return size;

        Bounds local;
        var filter = target.GetComponent<MeshFilter>();
        if (filter != null && filter.sharedMesh != null) local = filter.sharedMesh.bounds;
        else if (target is SkinnedMeshRenderer skinned) local = skinned.localBounds;
        else return size;

        Transform t = target.transform;
        transform.SetPositionAndRotation(t.TransformPoint(local.center), t.rotation);

        // Mesh được dựng theo đơn vị world nên khử scale của cha
        Vector3 parent = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.localScale = new Vector3(Inverse(parent.x), Inverse(parent.y), Inverse(parent.z));

        Vector3 s = Vector3.Scale(local.size, t.lossyScale);
        return new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
    }

    private static float Inverse(float v) => Mathf.Abs(v) < 0.0001f ? 1f : 1f / v;

    // Điểm trên đường bo góc theo độ dài cung, bắt đầu từ đầu cạnh trước, chạy sang phải
    private void Sample(float distance, out Vector3 position, out Vector3 normal)
    {
        float d = Mathf.Repeat(distance, perimeter);
        float cx = halfX - radius, cz = halfZ - radius;
        for (int side = 0; side < 4; side++)
        {
            float straight = side % 2 == 0 ? straightX : straightZ;
            // Hướng đi và pháp tuyến của cạnh: trước, phải, sau, trái
            Vector3 dir = side == 0 ? Vector3.right : side == 1 ? Vector3.forward : side == 2 ? Vector3.left : Vector3.back;
            Vector3 n = side == 0 ? Vector3.back : side == 1 ? Vector3.right : side == 2 ? Vector3.forward : Vector3.left;
            Vector3 start = side == 0 ? new Vector3(-cx, 0f, -halfZ)
                          : side == 1 ? new Vector3(halfX, 0f, -cz)
                          : side == 2 ? new Vector3(cx, 0f, halfZ)
                          : new Vector3(-halfX, 0f, cz);
            if (d <= straight)
            {
                position = start + dir * d;
                normal = n;
                return;
            }
            d -= straight;
            if (d <= arcLength)
            {
                float a = d / radius;
                Vector3 center = start + dir * straight - n * radius;
                normal = n * Mathf.Cos(a) + dir * Mathf.Sin(a);
                position = center + normal * radius;
                return;
            }
            d -= arcLength;
        }
        position = new Vector3(-cx, 0f, -halfZ);
        normal = Vector3.back;
    }

    private void BuildLine(float centerY, bool reverse)
    {
        var stops = new List<float> { 0f };
        float d = 0f;
        for (int side = 0; side < 4; side++)
        {
            d += side % 2 == 0 ? straightX : straightZ;
            stops.Add(d);
            for (int i = 1; i <= 12; i++) stops.Add(d + arcLength * i / 12f);
            d += arcLength;
        }

        float half = lineHeight * (0.5f + GlowPad);
        for (int i = 0; i < stops.Count; i++)
        {
            Sample(i == stops.Count - 1 ? 0f : stops[i], out Vector3 p, out _);
            float u = (reverse ? perimeter - stops[i] : stops[i]) / lineHeight;
            AddPair(p, centerY - half, centerY + half,
                    new Vector2(u, -0.5f - GlowPad), new Vector2(u, 0.5f + GlowPad), Color.white);
            if (i > 0) AddQuad(bandTriangles, vertices.Count - 4);
        }
    }

    private void AddPair(Vector3 p, float y0, float y1, Vector2 uv0, Vector2 uv1, Color color)
    {
        vertices.Add(p + Vector3.up * y0);
        vertices.Add(p + Vector3.up * y1);
        uvs.Add(uv0); uvs.Add(uv1);
        colors.Add(color); colors.Add(color);
    }

    // Thứ tự đỉnh: dưới-trái, trên-trái, dưới-phải, trên-phải
    private static void AddQuad(List<int> list, int v)
    {
        list.Add(v); list.Add(v + 1); list.Add(v + 3);
        list.Add(v); list.Add(v + 3); list.Add(v + 2);
    }

    private float Advance(string word)
    {
        float width = 0f;
        foreach (char c in word)
            if (activeFont.GetCharacterInfo(c, out CharacterInfo info, FontPixels, fontStyle))
                width += info.advance;
        return width;
    }

    private void BuildText(WarningBandStyle style)
    {
        if (activeFont == null || string.IsNullOrWhiteSpace(message)) return;
        activeFont.RequestCharactersInTexture(message + "H ", FontPixels, fontStyle);

        string[] words = message.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        activeFont.GetCharacterInfo('H', out CharacterInfo cap, FontPixels, fontStyle);
        float capHeight = Mathf.Max(1f, cap.maxY - cap.minY);
        float baseline = (cap.maxY + cap.minY) * 0.5f;
        float space = Mathf.Max(Advance(" "), capHeight * 0.3f);

        float width = space * (words.Length - 1);
        foreach (string word in words) width += Advance(word);
        if (width <= 0f) return;

        float scale = textHeight / capHeight;         // pixel font -> world
        float gap = textHeight * 2f;
        int repeat = textRepeat > 0 ? textRepeat : Mathf.Max(2, Mathf.FloorToInt(perimeter / (width * scale + gap)));
        float period = perimeter / repeat;
        if (width * scale > period - gap * 0.5f) scale = Mathf.Max(0.0001f, period - gap * 0.5f) / width;

        float start = Mathf.Repeat(travelled * lineHeight * textSpeed, perimeter);

        // Vẽ theo 3 lớp: nền sáng -> quầng chữ -> chữ
        for (int layer = 0; layer < 3; layer++)
            for (int k = 0; k < repeat; k++)
            {
                float pen = start + k * period + (period - width * scale) * 0.5f;
                for (int w = 0; w < words.Length; w++)
                {
                    Color color = WordColor(style, w, pen);
                    float wordWidth = Advance(words[w]) * scale;
                    if (layer == 0) AddBackdrop(pen - textHeight * 0.6f, wordWidth + textHeight * 1.2f, color);
                    else
                    {
                        float x = pen;
                        foreach (char c in words[w])
                        {
                            if (!activeFont.GetCharacterInfo(c, out CharacterInfo g, FontPixels, fontStyle)) continue;
                            if (layer == 1) AddGlow(g, x, scale, baseline, color);
                            else
                            {
                                // Lõi chữ pha trắng cho giống đèn neon
                                Color core = Color.Lerp(color, Color.white, w == 1 ? 0.7f : w == 0 ? 0.4f : 0.1f);
                                core.a = 1f;
                                AddGlyph(g, x, scale, baseline, Vector2.zero, core, 0.004f);
                            }
                            x += g.advance * scale;
                        }
                    }
                    pen += wordWidth + space * scale;
                }
            }
    }

    private Color WordColor(WarningBandStyle style, int index, float distance)
    {
        Color color = index == 0 ? style.word1 : index == 1 ? style.word2 : style.word3;
        if (style.rainbow > 0f)
        {
            float time = Application.isPlaying ? Time.time : 0f;
            Color rain = Color.HSVToRGB(Mathf.Repeat(distance / perimeter + time * 0.15f, 1f), 0.8f, 1f);
            color = Color.Lerp(color, rain, style.rainbow);
        }
        return color;
    }

    private void AddGlow(CharacterInfo g, float pen, float scale, float baseline, Color color)
    {
        if (textGlow <= 0f) return;
        for (int ring = 0; ring < 2; ring++)
        {
            float radius = textHeight * (ring == 0 ? 0.045f : 0.11f);
            color.a = Mathf.Min(0.45f, (ring == 0 ? 0.11f : 0.05f) * textGlow);
            for (int i = 0; i < 8; i++)
            {
                float a = (i + ring * 0.5f) * Mathf.PI / 4f;
                var shift = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                AddGlyph(g, pen, scale, baseline, shift, color, 0.002f);
            }
        }
    }

    // Vùng sáng mờ phía sau mỗi từ (uv.x âm để shader nhận ra)
    private void AddBackdrop(float from, float length, Color color)
    {
        const int slices = 24;
        color.a = Mathf.Min(0.45f, 0.16f * textGlow);
        for (int i = 0; i <= slices; i++)
        {
            float t = i / (float)slices;
            Sample(from + length * t, out Vector3 p, out Vector3 n);
            AddPair(p + n * 0.001f, heightOffset - textHeight * 1.3f, heightOffset + textHeight * 1.3f,
                    new Vector2(-1f - t, 0f), new Vector2(-1f - t, 1f), color);
            if (i > 0) AddQuad(textTriangles, vertices.Count - 4);
        }
    }

    // Cắt mỗi ký tự thành nhiều lát để chữ uốn mượt qua góc bo
    private void AddGlyph(CharacterInfo g, float pen, float scale, float baseline,
                          Vector2 shift, Color color, float lift)
    {
        if (g.maxX <= g.minX) return;
        float y0 = heightOffset + shift.y + (g.minY - baseline) * scale;
        float y1 = heightOffset + shift.y + (g.maxY - baseline) * scale;
        for (int i = 0; i <= GlyphSlices; i++)
        {
            float t = i / (float)GlyphSlices;
            Sample(pen + shift.x + Mathf.Lerp(g.minX, g.maxX, t) * scale, out Vector3 p, out Vector3 n);
            AddPair(p + n * lift, y0, y1,
                    Vector2.Lerp(g.uvBottomLeft, g.uvBottomRight, t),
                    Vector2.Lerp(g.uvTopLeft, g.uvTopRight, t), color);
            if (i > 0) AddQuad(textTriangles, vertices.Count - 4);
        }
    }
}
