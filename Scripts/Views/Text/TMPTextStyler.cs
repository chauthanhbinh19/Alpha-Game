using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum TextTheme
{
    Custom,
    Default,
    Increase,
    Decrease,
    Gold,
    Title,
    Critical,
    Heal,
    Mana,
    Epic,
    Disabled,
    PhysicalAttack,
    PhysicalCritical,
    Magical,
    Chemical,
    Atomic,
    Mental,
    MagicalCritical,
    ChemicalCritical,
    AtomicCritical,
    MentalCritical
}

public enum GradientDirection
{
    Vertical,
    Horizontal,
    Diagonal
}

[Serializable]
public class TextStyle
{
    [Header("Gradient (A = trên/trái, B = dưới/phải)")]
    public Color colorA = Color.white;
    public Color colorB = new Color(0.8f, 0.85f, 0.9f);
    public GradientDirection direction = GradientDirection.Vertical;

    [Header("Viền")]
    public Color outlineColor = Color.black;
    [Range(0f, 0.5f)] public float outlineWidth = 0.2f;
    [Range(-0.5f, 0.5f)] public float faceDilate = 0.1f;

    [Header("Đổ bóng")]
    public bool shadow = true;
    public Color shadowColor = new Color(0f, 0f, 0f, 0.6f);
    public Vector2 shadowOffset = new Vector2(0.3f, -0.5f);
    [Range(-1f, 1f)] public float shadowDilate = 0.2f;
    [Range(0f, 1f)] public float shadowSoftness = 0.1f;

    [Header("Phát sáng (chỉ shader TextMeshPro/Distance Field)")]
    public bool glow;
    public Color glowColor = new Color(1f, 1f, 1f, 0.5f);
    [Range(0f, 1f)] public float glowOuter = 0.3f;

    [Header("Kiểu chữ")]
    public FontStyles fontStyle = FontStyles.Bold | FontStyles.Italic;
    public float characterSpacing;

    public TextStyle Clone() => (TextStyle)MemberwiseClone();
}

public static class TextStylePresets
{
    public static TextStyle Get(TextTheme theme)
    {
        switch (theme)
        {
            case TextTheme.Increase:
                return Make("#7CF03C", "#138A1E", "#FFFFFF", "#0B4D12");
            case TextTheme.Decrease:
                return Make("#FF7A6B", "#C4101A", "#FFFFFF", "#4D0508");
            case TextTheme.Gold:
            {
                TextStyle s = Make("#FFF36A", "#FF9A12", "#7A2A00", "#000000");
                s.characterSpacing = 12f;
                return s;
            }
            case TextTheme.Title:
                return Make("#FFB12B", "#F0360A", "#4A1200", "#000000");
            case TextTheme.Critical:
            {
                TextStyle s = Make("#FFF04D", "#FF2200", "#3A0000", "#000000");
                s.outlineWidth = 0.28f;
                s.glow = true;
                s.glowColor = Hex("#FF500099");
                return s;
            }
            case TextTheme.Heal:
            {
                TextStyle s = Make("#E8FFD0", "#3DDC84", "#0F5C38", "#000000");
                s.glow = true;
                s.glowColor = Hex("#5CFF9A80");
                return s;
            }
            case TextTheme.Mana:
                return Make("#A8F0FF", "#1C6CFF", "#06205C", "#000000");
            case TextTheme.Epic:
            {
                TextStyle s = Make("#F6C4FF", "#8A2BE2", "#2A0550", "#000000");
                s.glow = true;
                s.glowColor = Hex("#C060FF99");
                return s;
            }
            case TextTheme.Disabled:
            {
                TextStyle s = Make("#C4C4C4", "#7A7A7A", "#2B2B2B", "#000000");
                s.shadow = false;
                return s;
            }
            case TextTheme.PhysicalAttack:
                return Make("#FFF0DC", "#F08A2C", "#4A2000", "#000000");
            case TextTheme.PhysicalCritical:
            {
                TextStyle s = Make("#FFF6D0", "#FF4D00", "#5A0A00", "#000000");
                s.outlineWidth = 0.3f;
                s.glow = true;
                s.glowColor = Hex("#FF7A00B0");
                return s;
            }
            case TextTheme.Magical:
                return Glowing("#B8E4FF", "#6A3CFF", "#160A4D", "#5A6CFF99");
            case TextTheme.Chemical:
                return Glowing("#F2FF5A", "#3E9E0A", "#1E3300", "#9CFF0099");
            case TextTheme.Atomic:
                return Glowing("#FFFFFF", "#00DCC0", "#00363F", "#00FFE0B0");
            case TextTheme.Mental:
                return Glowing("#FFD0F2", "#D4218F", "#400032", "#FF4FC899");
            case TextTheme.MagicalCritical:
                return Strong("#F0F8FF", "#4B14FF", "#22006B", "#7A5CFFD0");
            case TextTheme.ChemicalCritical:
                return Strong("#FFFFC0", "#1F8F00", "#0F2B00", "#B6FF00D0");
            case TextTheme.AtomicCritical:
                return Strong("#FFFFFF", "#00A8FF", "#002A5C", "#00F6FFE0");
            case TextTheme.MentalCritical:
                return Strong("#FFF0FA", "#C00070", "#52002E", "#FF2DB4D0");
            default:
                return Make("#FFFFFF", "#C9D6E8", "#1B2433", "#000000");
        }
    }

    private static TextStyle Make(string top, string bottom, string outline, string shadow)
    {
        Color shadowColor = Hex(shadow);
        shadowColor.a = 0.6f;
        return new TextStyle
        {
            colorA = Hex(top),
            colorB = Hex(bottom),
            outlineColor = Hex(outline),
            shadowColor = shadowColor
        };
    }

    private static TextStyle Glowing(string top, string bottom, string outline, string glow)
    {
        TextStyle s = Make(top, bottom, outline, "#000000");
        s.glow = true;
        s.glowColor = Hex(glow);
        return s;
    }

    private static TextStyle Strong(string top, string bottom, string outline, string glow)
    {
        TextStyle s = Glowing(top, bottom, outline, glow);
        s.outlineWidth = 0.3f;
        s.glowOuter = 0.45f;
        return s;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color color);
        return color;
    }
}

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TMPTextStyler : MonoBehaviour
{
    private const string MaterialSuffix = " (Styled)";

    // Các text cùng style dùng chung 1 material để không tăng draw call
    private static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();

    [SerializeField] private TextTheme theme = TextTheme.Default;
    [Tooltip("Chỉ dùng khi Theme = Custom")]
    [SerializeField] private TextStyle customStyle = new TextStyle();
    [SerializeField] private bool applyFontStyle = true;

    [Header("Vệt sáng quét qua chữ")]
    [SerializeField] private bool shine;
    [SerializeField] private float shineDuration = 0.6f;
    [SerializeField] private float shineInterval = 2f;
    [SerializeField, Range(0.05f, 0.5f)] private float shineWidth = 0.2f;
    [SerializeField, Range(0f, 1f)] private float shineStrength = 0.8f;

    [Header("Hiệu ứng khi đổi số (SetValue)")]
    [SerializeField] private string numberFormat = "0";
    [SerializeField] private float countDuration = 0.5f;
    [SerializeField] private float punchScale = 1.25f;
    [Tooltip("Sau bao lâu trở về theme ban đầu. 0 = giữ nguyên")]
    [SerializeField] private float revertDelay = 1f;

    [SerializeField, HideInInspector] private Material baseMaterial;

    private TMP_Text label;
    private TextStyle style;
    private Coroutine valueRoutine;
    private long currentValue;
    private bool hasValue;
    private bool wasShining;
    private float shineProgress = -1f;
    private Vector3 originalScale;
    private TextTheme restTheme;

    public TextTheme Theme => theme;

    private void Awake()
    {
        originalScale = transform.localScale;
        restTheme = theme;
    }

    private void OnEnable()
    {
        label = GetComponent<TMP_Text>();
        label.OnPreRenderText += ApplyVertexColors;
        Apply();
    }

    private void OnDisable()
    {
        if (valueRoutine != null)
        {
            StopCoroutine(valueRoutine);
            valueRoutine = null;
            label.text = currentValue.ToString(numberFormat);
            theme = restTheme;
        }

        if (Application.isPlaying) transform.localScale = originalScale;

        label.OnPreRenderText -= ApplyVertexColors;
        if (baseMaterial != null) label.fontSharedMaterial = baseMaterial;
        label.ForceMeshUpdate();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Không đổi material trực tiếp trong OnValidate để tránh warning của Unity
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null && isActiveAndEnabled)
            {
                if (valueRoutine == null) restTheme = theme;
                Apply();
            }
        };
    }
#endif

    private void Update()
    {
        if (!Application.isPlaying || !shine)
        {
            if (wasShining) StopShine();
            return;
        }

        float cycle = shineDuration + shineInterval;
        float time = Time.unscaledTime % cycle;

        if (time < shineDuration)
        {
            shineProgress = time / shineDuration;
            wasShining = true;
            label.ForceMeshUpdate();
        }
        else if (wasShining)
        {
            StopShine();
        }
    }

    private void StopShine()
    {
        wasShining = false;
        shineProgress = -1f;
        label.ForceMeshUpdate();
    }

    public void SetTheme(TextTheme newTheme)
    {
        theme = newTheme;
        restTheme = newTheme;
        Apply();
    }

    /// <summary>Đổi số, tự chọn theme Increase/Decrease và chạy hiệu ứng đếm.</summary>
    public void SetValue(long value)
    {
        if (!hasValue || !Application.isPlaying || !isActiveAndEnabled)
        {
            hasValue = true;
            currentValue = value;
            if (label == null) label = GetComponent<TMP_Text>();
            label.text = value.ToString(numberFormat);
            return;
        }

        if (value == currentValue) return;

        long from = currentValue;
        currentValue = value;

        if (valueRoutine != null) StopCoroutine(valueRoutine);
        valueRoutine = StartCoroutine(AnimateValue(from, value));
    }

    /// <summary>Hiện số sát thương theo loại đòn, giữ nguyên theme (dùng cho damage popup).</summary>
    public void ShowDamage(long value, TextTheme damageTheme)
    {
        if (label == null) label = GetComponent<TMP_Text>();
        if (valueRoutine != null) StopCoroutine(valueRoutine);
        valueRoutine = null;

        hasValue = true;
        currentValue = value;
        theme = damageTheme;
        label.text = value.ToString(numberFormat);
        Apply();

        if (!Application.isPlaying || !isActiveAndEnabled) return;

        bool critical = damageTheme.ToString().EndsWith("Critical");
        valueRoutine = StartCoroutine(Punch(critical ? punchScale * 1.3f : punchScale));
    }

    private IEnumerator Punch(float scale)
    {
        const float duration = 0.25f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            transform.localScale = originalScale * Mathf.Lerp(1f, scale, Mathf.Sin(t / duration * Mathf.PI));
            yield return null;
        }

        transform.localScale = originalScale;
        valueRoutine = null;
    }

    private IEnumerator AnimateValue(long from, long to)
    {
        theme = to > from ? TextTheme.Increase : TextTheme.Decrease;
        Apply();

        for (float t = 0f; t < countDuration; t += Time.unscaledDeltaTime)
        {
            float k = t / countDuration;
            double eased = 1d - Math.Pow(1d - k, 3);
            label.text = (from + (long)((to - from) * eased)).ToString(numberFormat);
            transform.localScale = originalScale * Mathf.Lerp(1f, punchScale, Mathf.Sin(k * Mathf.PI));
            yield return null;
        }

        label.text = to.ToString(numberFormat);
        transform.localScale = originalScale;

        if (revertDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(revertDelay);
            theme = restTheme;
            Apply();
        }

        valueRoutine = null;
    }

    [ContextMenu("Apply")]
    public void Apply()
    {
        if (label == null) label = GetComponent<TMP_Text>();
        if (label.font == null) return;

        style = theme == TextTheme.Custom ? customStyle : TextStylePresets.Get(theme);

        if (applyFontStyle)
        {
            label.fontStyle = style.fontStyle;
            label.characterSpacing = style.characterSpacing;
        }

        label.enableVertexGradient = false;
        label.fontSharedMaterial = GetMaterial(style);
        label.UpdateMeshPadding();
        label.ForceMeshUpdate();
    }

    [ContextMenu("Copy theme hiện tại sang Custom")]
    private void CopyThemeToCustom()
    {
        if (theme == TextTheme.Custom) return;

#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, "Copy Text Theme");
#endif
        customStyle = TextStylePresets.Get(theme).Clone();
        theme = TextTheme.Custom;
        restTheme = theme;
        Apply();
    }

    private Material GetMaterial(TextStyle s)
    {
        Material current = label.fontSharedMaterial;
        if (current != null && !current.name.EndsWith(MaterialSuffix)) baseMaterial = current;

        // Đổi font asset thì material cũ không còn đúng atlas
        if (baseMaterial == null || baseMaterial.mainTexture != label.font.material.mainTexture)
            baseMaterial = label.font.material;

        string key = baseMaterial.GetInstanceID() + "|" + JsonUtility.ToJson(s);
        if (MaterialCache.TryGetValue(key, out Material cached) && cached != null) return cached;

        var material = new Material(baseMaterial)
        {
            name = baseMaterial.name + MaterialSuffix,
            hideFlags = HideFlags.DontSave
        };

        material.SetColor(ShaderUtilities.ID_FaceColor, Color.white);
        material.SetFloat(ShaderUtilities.ID_FaceDilate, s.faceDilate);
        material.SetColor(ShaderUtilities.ID_OutlineColor, s.outlineColor);
        material.SetFloat(ShaderUtilities.ID_OutlineWidth, s.outlineWidth);
        SetKeyword(material, "OUTLINE_ON", s.outlineWidth > 0f);

        SetKeyword(material, "UNDERLAY_ON", s.shadow);
        if (s.shadow)
        {
            material.SetColor(ShaderUtilities.ID_UnderlayColor, s.shadowColor);
            material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, s.shadowOffset.x);
            material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, s.shadowOffset.y);
            material.SetFloat(ShaderUtilities.ID_UnderlayDilate, s.shadowDilate);
            material.SetFloat(ShaderUtilities.ID_UnderlaySoftness, s.shadowSoftness);
        }

        bool canGlow = material.HasProperty(ShaderUtilities.ID_GlowColor);
        SetKeyword(material, "GLOW_ON", s.glow && canGlow);
        if (s.glow && canGlow)
        {
            material.SetColor(ShaderUtilities.ID_GlowColor, s.glowColor);
            material.SetFloat(ShaderUtilities.ID_GlowOuter, s.glowOuter);
        }

        MaterialCache[key] = material;
        return material;
    }

    private static void SetKeyword(Material material, string keyword, bool enabled)
    {
        if (enabled) material.EnableKeyword(keyword);
        else material.DisableKeyword(keyword);
    }

    private void ApplyVertexColors(TMP_TextInfo info)
    {
        if (style == null || info.characterCount == 0) return;

        // Tính khung bao của toàn bộ chữ đang hiển thị
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];
            if (!c.isVisible || c.elementType != TMP_TextElementType.Character) continue;

            min = Vector2.Min(min, c.bottomLeft);
            max = Vector2.Max(max, c.topRight);
        }

        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];
            if (!c.isVisible || c.elementType != TMP_TextElementType.Character) continue;

            Color32[] colors = info.meshInfo[c.materialReferenceIndex].colors32;
            Vector3[] vertices = info.meshInfo[c.materialReferenceIndex].vertices;

            // Gradient dọc tính theo từng ký tự, ngang/chéo tính theo cả dòng chữ
            float bottom = c.bottomLeft.y;
            float top = c.topLeft.y;

            for (int v = 0; v < 4; v++)
            {
                int index = c.vertexIndex + v;
                float x = Mathf.InverseLerp(min.x, max.x, vertices[index].x);
                float fromTop = 1f - Mathf.InverseLerp(bottom, top, vertices[index].y);

                float t;
                switch (style.direction)
                {
                    case GradientDirection.Horizontal: t = x; break;
                    case GradientDirection.Diagonal: t = (x + fromTop) * 0.5f; break;
                    default: t = (v == 1 || v == 2) ? 0f : 1f; break;
                }

                Color color = Color.Lerp(style.colorA, style.colorB, t);

                if (shineProgress >= 0f)
                {
                    float center = Mathf.Lerp(-shineWidth, 1f + shineWidth, shineProgress);
                    float power = Mathf.Clamp01(1f - Mathf.Abs(x - center) / shineWidth) * shineStrength;
                    color = Color.Lerp(color, new Color(1f, 1f, 1f, color.a), power);
                }

                // Giữ alpha gốc để fade chữ vẫn hoạt động
                color.a *= colors[index].a / 255f;
                colors[index] = color;
            }
        }
    }
}

#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(TMPTextStyler))]
[UnityEditor.CanEditMultipleObjects]
public class TMPTextStylerEditor : UnityEditor.Editor
{
    private const float ButtonHeight = 26f;
    private const float MinButtonWidth = 140f;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        UnityEditor.SerializedProperty theme = serializedObject.FindProperty("theme");
        UnityEditor.EditorGUILayout.LabelField("Chọn theme", UnityEditor.EditorStyles.boldLabel);
        DrawThemeGrid(theme);

        UnityEditor.EditorGUILayout.Space();

        // Phần cài đặt còn lại. Custom Style chỉ hiện khi đang chọn Custom
        bool custom = !theme.hasMultipleDifferentValues && theme.enumValueIndex == (int)TextTheme.Custom;
        if (custom) DrawPropertiesExcluding(serializedObject, "m_Script", "theme");
        else DrawPropertiesExcluding(serializedObject, "m_Script", "theme", "customStyle");

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawThemeGrid(UnityEditor.SerializedProperty theme)
    {
        var themes = (TextTheme[])System.Enum.GetValues(typeof(TextTheme));
        float width = UnityEditor.EditorGUIUtility.currentViewWidth - 40f;
        int columns = Mathf.Max(1, Mathf.FloorToInt(width / MinButtonWidth));

        for (int i = 0; i < themes.Length; i += columns)
        {
            Rect row = UnityEditor.EditorGUILayout.GetControlRect(false, ButtonHeight);
            float cell = row.width / columns;

            for (int c = 0; c < columns && i + c < themes.Length; c++)
            {
                var rect = new Rect(row.x + c * cell, row.y, cell - 3f, row.height);
                DrawThemeButton(rect, themes[i + c], theme);
            }
        }
    }

    private void DrawThemeButton(Rect rect, TextTheme value, UnityEditor.SerializedProperty theme)
    {
        bool selected = !theme.hasMultipleDifferentValues && theme.enumValueIndex == (int)value;

        if (GUI.Button(rect, GUIContent.none))
            theme.enumValueIndex = (int)value;

        // Viền vàng quanh nút đang chọn
        if (selected)
        {
            var color = new Color(1f, 0.8f, 0.2f);
            UnityEditor.EditorGUI.DrawRect(new Rect(rect.x, rect.y, rect.width, 2f), color);
            UnityEditor.EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 2f, rect.width, 2f), color);
            UnityEditor.EditorGUI.DrawRect(new Rect(rect.x, rect.y, 2f, rect.height), color);
            UnityEditor.EditorGUI.DrawRect(new Rect(rect.xMax - 2f, rect.y, 2f, rect.height), color);
        }

        // Ô màu xem trước: viền, nửa trên màu A, nửa dưới màu B
        TextStyle style = value == TextTheme.Custom ? null : TextStylePresets.Get(value);
        var swatch = new Rect(rect.x + 6f, rect.y + 5f, 16f, 16f);
        if (style != null)
        {
            UnityEditor.EditorGUI.DrawRect(swatch, style.outlineColor);
            UnityEditor.EditorGUI.DrawRect(new Rect(swatch.x + 2f, swatch.y + 2f, 12f, 6f), style.colorA);
            UnityEditor.EditorGUI.DrawRect(new Rect(swatch.x + 2f, swatch.y + 8f, 12f, 6f), style.colorB);
        }

        var labelRect = new Rect(swatch.xMax + 5f, rect.y, rect.xMax - swatch.xMax - 7f, rect.height);
        GUI.Label(labelRect, value.ToString(), UnityEditor.EditorStyles.label);
    }
}
#endif