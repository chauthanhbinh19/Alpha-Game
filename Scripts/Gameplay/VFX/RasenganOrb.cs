using System;
using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Gắn vào 1 GameObject trống. Kích thước quả cầu = Scale của object.
[ExecuteAlways]
public class RasenganOrb : MonoBehaviour
{
    public enum ShellElement { Lava, Leaf, Wind, Water, Lightning, Ice, Rock, Sand, Shadow, Holy, Poison, Crystal, Magnet, Scorch, Plasma, Galaxy }
    public enum CoreColor { Azure, Crimson, Emerald, Gold, Violet, Rose, Cyan, Orange, White, Black, Lime, Indigo }
    public enum CoreStyle { Pulse, Vortex, Turbulent, Crystal, Orbits, Starburst }
    public enum SurfacePattern { Swirl, Rings, Hexagon, Cracks, Runes, Waves, Dots, Helix, Stars, Veins }
    public enum BladeShape { Classic, Slim, Wide, Hooked, Saw, Flame }
    public enum AuraStyle { None, Glow, Flame, Swirl, Spark, Rings }

    public const int VariantCount = 5;
    public const int ThemeCount = 16 * 12 * VariantCount;   // 960

    [HideInInspector] public int theme;

    [Header("Lõi")]
    public CoreColor coreColor = CoreColor.Azure;
    public CoreStyle coreStyle = CoreStyle.Vortex;

    [Header("Vỏ bảo vệ")]
    public ShellElement shellElement = ShellElement.Wind;
    public SurfacePattern pattern = SurfacePattern.Swirl;
    public bool darkPattern;

    [Header("Shuriken 4 cánh")]
    public bool showShuriken = true;
    public BladeShape bladeShape = BladeShape.Classic;
    [Range(2f, 4f)] public float starSize = 2.8f;
    [Range(-6f, 6f), Tooltip("Tốc độ xoay, 0 = đứng yên")] public float starSpin = 0.8f;
    [Range(0f, 1f), Tooltip("1 = lưỡi trắng, 0 = theo màu vỏ")] public float starWhite = 0.85f;
    [Range(0f, 75f)] public float starTilt = 0f;

    [Header("Aura")]
    public AuraStyle aura = AuraStyle.Glow;

    [Header("Khi trúng mục tiêu")]
    public float growTime = 0.25f;    // thời gian phình to
    public float holdTime = 0.4f;     // giữ nguyên cỡ to
    public float fadeTime = 0.35f;    // mờ dần rồi biến mất

    [Range(0f, 3f)] public float speed = 1f;
    [SerializeField] Shader shader;

    // màu tối, màu sáng, màu tâm của lõi
    static readonly string[] CorePalette =
    {
        "0A3FD0 4FC8FF FFFFFF", "8A0008 FF3B30 FFE0C0", "04702E 3CFF8A E8FFF0", "C06A00 FFD230 FFFDE0",
        "4A0A9A B45CFF F6E0FF", "B0105A FF6CB4 FFE8F4", "007080 30F0E8 F0FFFF", "B83A00 FF8A1E FFF0C8",
        "8FA8C8 F0F8FF FFFFFF", "000000 2A0A3A 050008", "3A7A00 B8FF20 FAFFD0", "10107A 5A62FF DCE0FF"
    };

    // màu tối, màu sáng của từng nguyên tố vỏ
    static readonly string[] ShellPalette =
    {
        "7A1000 FF9A1E", "0F5A14 9CFF4A", "7FB8C8 F2FFFF", "0A4AB8 6AE0FF", "2A50E0 E0F4FF", "4A9AD8 F0FDFF",
        "3A2A1E C8A878", "9A6A20 FFE0A0", "0A0014 8A30C8", "D89A10 FFF8D0", "2A6A00 C8FF30", "8A3AB8 FFC8F8",
        "2A2A36 E8C860", "B81E00 FFD040", "8A00B8 40F0FF", "14105A D8A0FF"
    };

    Renderer core, shell, blade, auraQuad;
    Transform holder;
    float alpha = 1f;

    public static string ThemeName(int index)
    {
        index = Mathf.Clamp(index, 0, ThemeCount - 1);
        return (ShellElement)(index / 60) + " / " + (CoreColor)(index % 60 / VariantCount) + " / " + (index % VariantCount + 1);
    }

    /// Đặt toàn bộ các lớp theo theme 0..959 (sau đó vẫn chỉnh riêng từng lớp được)
    public void SetTheme(int index)
    {
        theme = Mathf.Clamp(index, 0, ThemeCount - 1);
        int e = theme / 60, c = theme % 60 / VariantCount, v = theme % VariantCount;
        shellElement = (ShellElement)e;
        coreColor = (CoreColor)c;
        coreStyle = (CoreStyle)((c + v + e) % 6);
        pattern = (SurfacePattern)((v * 2 + e + c) % 10);
        darkPattern = v % 2 == 1;
        bladeShape = (BladeShape)((v + c + e) % 6);
        aura = (AuraStyle)(1 + (v + e) % 5);
        Refresh();
    }

    void Reset() { shader = Shader.Find("Custom/RasenganOrb"); SetTheme(0); }

    void OnEnable() { Build(); Refresh(); }

    void OnDisable() { ResetFlight(); Clear(); }

    void OnValidate() { Refresh(); }

    static void Kill(UnityEngine.Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o); else DestroyImmediate(o);
    }

    void Build()
    {
        if (holder != null) return;
        if (shader == null) shader = Shader.Find("Custom/RasenganOrb");
        if (shader == null) return;

        holder = new GameObject("OrbParts") { hideFlags = HideFlags.DontSave }.transform;
        holder.SetParent(transform, false);
        auraQuad = Part("Aura", PrimitiveType.Quad, 3, 3000);
        core = Part("Core", PrimitiveType.Sphere, 0, 3001);
        shell = Part("Shell", PrimitiveType.Sphere, 1, 3002);
        blade = Part("Shuriken", PrimitiveType.Quad, 2, 3003);
    }

    Renderer Part(string name, PrimitiveType type, int part, int queue)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.hideFlags = HideFlags.DontSave;
        Kill(go.GetComponent<Collider>());
        go.transform.SetParent(holder, false);
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = new Material(shader) { hideFlags = HideFlags.DontSave, renderQueue = queue };
        r.sharedMaterial.SetFloat("_Part", part);
        return r;
    }

    void Clear()
    {
        if (holder == null) return;
        foreach (var r in holder.GetComponentsInChildren<Renderer>(true)) Kill(r.sharedMaterial);
        Kill(holder.gameObject);
        holder = null;
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        return c;
    }

    public void Refresh()
    {
        if (holder == null) return;
        string[] cp = CorePalette[(int)coreColor].Split(' ');
        string[] sp = ShellPalette[(int)shellElement].Split(' ');
        Color shellDark = Hex(sp[0]), shellLight = Hex(sp[1]);

        Apply(core, Hex(cp[0]), Hex(cp[1]), Hex(cp[2]), (int)coreStyle, 1f);
        core.transform.localScale = Vector3.one * 0.66f;

        Apply(shell, shellDark, shellLight, Color.white, (int)shellElement, 0.8f);
        shell.sharedMaterial.SetFloat("_Pattern", (int)pattern);
        shell.sharedMaterial.SetFloat("_PatternDark", darkPattern ? 1f : 0f);

        Apply(blade, shellDark, shellLight, Color.white, (int)bladeShape, 1f);
        blade.sharedMaterial.SetFloat("_Tilt", starTilt * Mathf.Deg2Rad);
        blade.sharedMaterial.SetFloat("_Spin", starSpin);
        blade.sharedMaterial.SetFloat("_Inner", 1f / starSize);
        blade.sharedMaterial.SetFloat("_White", starWhite);
        blade.transform.localScale = Vector3.one * starSize;
        blade.enabled = showShuriken && !impacted;

        Color coreLight = Hex(cp[1]);
        Apply(auraQuad, coreLight, shellLight, Color.white, (int)aura, 1f);
        auraQuad.sharedMaterial.SetFloat("_Tilt", 0f);
        auraQuad.transform.localScale = Vector3.one * 3.1f;
        auraQuad.enabled = aura != AuraStyle.None && !impacted;
    }

    void Apply(Renderer r, Color a, Color b, Color c, int style, float speedScale)
    {
        var m = r.sharedMaterial;
        m.SetColor("_ColorA", a);
        m.SetColor("_ColorB", b);
        m.SetColor("_ColorC", c);
        m.SetFloat("_Style", style);
        m.SetFloat("_Speed", speed * speedScale);
        m.SetFloat("_Alpha", alpha);
    }

    /// Gồng ở from, bay tới to. Trúng đích: shuriken và aura biến mất,
    /// chỉ còn lõi + vỏ phình to explodeScale lần rồi tan (chỉ chạy khi Play)
    public void Launch(Vector3 from, Vector3 to, float flySpeed = 10f, Action<Vector3> onHit = null, float explodeScale = 2f)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        ResetFlight();
        StartCoroutine(Fly(from, to, flySpeed, onHit, explodeScale));
    }

    Vector3 fullScale;
    bool flying, impacted;

    // Trả quả cầu về trạng thái ban đầu (kể cả khi bị ngắt giữa chừng)
    void ResetFlight()
    {
        if (!flying) return;
        flying = false;
        impacted = false;
        alpha = 1f;
        transform.localScale = fullScale;
        Refresh();
    }

    IEnumerator Fly(Vector3 from, Vector3 to, float flySpeed, Action<Vector3> onHit, float explodeScale)
    {
        fullScale = transform.localScale;
        flying = true;
        transform.position = from;

        // 1. Gồng
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f)
        {
            transform.localScale = fullScale * Mathf.SmoothStep(0f, 1f, t);
            yield return null;
        }
        transform.localScale = fullScale;

        // 2. Bay
        float duration = Mathf.Max(0.1f, Vector3.Distance(from, to) / flySpeed);
        for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
        {
            transform.position = Vector3.Lerp(from, to, t);
            yield return null;
        }
        transform.position = to;

        // 3. Trúng đích: chỉ còn lõi + vỏ
        impacted = true;
        Refresh();
        onHit?.Invoke(to);

        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, growTime))
        {
            float ease = 1f - (1f - t) * (1f - t) * (1f - t);
            transform.localScale = fullScale * Mathf.Lerp(1f, explodeScale, ease);
            yield return null;
        }

        for (float t = 0f; t < holdTime; t += Time.deltaTime)
        {
            transform.localScale = fullScale * explodeScale * (1f + Mathf.Sin(t * 40f) * 0.03f);
            yield return null;
        }

        // 4. Tan biến
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(0.01f, fadeTime))
        {
            transform.localScale = fullScale * explodeScale * (1f + t * 0.15f);
            alpha = 1f - t;
            Refresh();
            yield return null;
        }

        gameObject.SetActive(false);   // OnDisable tự trả lại kích thước ban đầu
    }

    [ContextMenu("Test Launch x3 (Play Mode)")]
    void TestLaunch()
    {
        if (Application.isPlaying) Launch(transform.position, transform.position + Vector3.right * 6f, 8f, null, 3f);
    }

}

#if UNITY_EDITOR
[CustomEditor(typeof(RasenganOrb))]
public class RasenganOrbEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var orb = (RasenganOrb)target;
        int i = orb.theme;

        EditorGUI.BeginChangeCheck();
        EditorGUILayout.LabelField("Theme " + i + " / " + (RasenganOrb.ThemeCount - 1), RasenganOrb.ThemeName(i), EditorStyles.boldLabel);
        i = EditorGUILayout.IntSlider("Theme", i, 0, RasenganOrb.ThemeCount - 1);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("< Prev")) i = (i + RasenganOrb.ThemeCount - 1) % RasenganOrb.ThemeCount;
        if (GUILayout.Button("Next >")) i = (i + 1) % RasenganOrb.ThemeCount;
        if (GUILayout.Button("Random")) i = UnityEngine.Random.Range(0, RasenganOrb.ThemeCount);
        EditorGUILayout.EndHorizontal();
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(orb, "Change theme");
            orb.SetTheme(i);
            EditorUtility.SetDirty(orb);
        }

        EditorGUILayout.Space();
        DrawDefaultInspector();
    }
}
#endif
