using UnityEngine;
using UnityEngine.UI;

// Gắn vào Image / RawImage / TextMeshPro (UI) / SpriteRenderer
public class GlitterFoil : MonoBehaviour
{
    public enum Theme { Yellow, Red, Black, White, Blue, Green, Pink, Gray, Purple, Orange, Silver, Rainbow, Option }

    public Theme theme = Theme.Yellow;
    [SerializeField] Shader shader;

    [Header("Chỉ dùng khi Theme = Option")]
    public Color customColor = new Color(0.1f, 0.8f, 0.8f);

    [Header("Tinh chỉnh")]
    [Range(0, 6)] public float outlineWidth = 2f;
    [Range(1, 12)] public float grainSize = 3.5f;
    [Range(0, 1.5f)] public float grainAmount = 0.9f;
    [Range(15, 150)] public float sparkleSpacing = 42f;
    [Range(0, 3)] public float sparkleAmount = 1.3f;
    [Range(0, 3)] public float speed = 1f;

    Material material;
    Graphic graphic;
    SpriteRenderer spriteRenderer;
    bool isTMP;

    void Reset() { shader = Shader.Find("Custom/GlitterFoil"); }

    void Awake()
    {
        if (shader == null) shader = Shader.Find("Custom/GlitterFoil");
        graphic = GetComponent<Graphic>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // TextMeshPro giữ material ở thuộc tính fontMaterial
        foreach (var c in GetComponents<Component>())
        {
            var prop = c.GetType().GetProperty("fontMaterial");
            if (prop == null) continue;
            material = (Material)prop.GetValue(c);
            material.shader = shader;
            isTMP = true;
            break;
        }

        if (!isTMP)
        {
            material = new Material(shader);
            if (graphic != null) graphic.material = material;
            else if (spriteRenderer != null) spriteRenderer.material = material;
        }
        ApplyTheme();
    }

    void OnValidate() { if (material != null) ApplyTheme(); }

    void OnDestroy() { if (material != null && !isTMP) Destroy(material); }

    public void SetTheme(Theme t) { theme = t; ApplyTheme(); }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }

    void ApplyTheme()
    {
        string dark, baseColor, light, outline;
        float rainbow = 0f;
        switch (theme)
        {
            //BEGIN_THEMES
            case Theme.Red:        dark = "5C0008"; baseColor = "D9121F"; light = "FFA08C"; outline = "2A0003"; break;
            case Theme.Black:       dark = "000000"; baseColor = "1C1C22"; light = "9C9CAE"; outline = "D8B45A"; break;
            case Theme.White:     dark = "A9B4C6"; baseColor = "E9EEF6"; light = "FFFFFF"; outline = "4A5670"; break;
            case Theme.Blue: dark = "05185E"; baseColor = "1668E8"; light = "A6E4FF"; outline = "020A2E"; break;
            case Theme.Green:    dark = "033D1C"; baseColor = "17A84A"; light = "C2FF9E"; outline = "01200E"; break;
            case Theme.Pink:      dark = "8C1454"; baseColor = "FF5CAD"; light = "FFD6EC"; outline = "45062A"; break;
            case Theme.Gray:       dark = "2E3136"; baseColor = "767C85"; light = "D2D6DD"; outline = "15171A"; break;
            case Theme.Purple:       dark = "2D0A5E"; baseColor = "8A34E0"; light = "E3BCFF"; outline = "17032F"; break;
            case Theme.Orange:       dark = "7A2800"; baseColor = "FF7A0F"; light = "FFDB8F"; outline = "3A1200"; break;
            case Theme.Silver:       dark = "4B5563"; baseColor = "B8C2CF"; light = "FFFFFF"; outline = "1F2630"; break;
            case Theme.Rainbow:   dark = "333333"; baseColor = "CCCCCC"; light = "FFFFFF"; outline = "1A1030"; rainbow = 1f; break;
            default:              dark = "6E4304"; baseColor = "E8AE22"; light = "FFF6B0"; outline = "331A00"; break; // Vàng
            //END_THEMES
        }

        Color d = Hex(dark), b = Hex(baseColor), l = Hex(light);
        if (theme == Theme.Option)
        {
            b = customColor;
            d = Color.Lerp(customColor, Color.black, 0.65f);
            l = Color.Lerp(customColor, Color.white, 0.65f);
        }

        foreach (var m in Targets())
        {
            m.SetColor("_DarkColor", d);
            m.SetColor("_BaseColor", b);
            m.SetColor("_LightColor", l);
            m.SetColor("_OutlineColor", Hex(outline));
            m.SetFloat("_Rainbow", rainbow);
            m.SetFloat("_OutlineWidth", outlineWidth);
            m.SetFloat("_GrainSize", grainSize);
            m.SetFloat("_GrainAmount", grainAmount);
            m.SetFloat("_SparkleSize", sparkleSpacing);
            m.SetFloat("_SparkleAmount", sparkleAmount);
            m.SetFloat("_Speed", speed);
            m.SetFloat("_SDF", isTMP ? 1f : 0f);
        }
    }

    // Khi nằm trong Mask, UI dùng thêm một bản sao material khác
    System.Collections.Generic.IEnumerable<Material> Targets()
    {
        yield return material;
        if (graphic != null && !isTMP && graphic.materialForRendering != material)
            yield return graphic.materialForRendering;
    }

    void LateUpdate()
    {
        // Thẻ nghiêng thì ánh kim chạy theo (tự nhận góc xoay của thẻ cha)
        Vector3 n = transform.forward;
        float scale = 1f;
        if (spriteRenderer != null && spriteRenderer.sprite != null) scale = spriteRenderer.sprite.pixelsPerUnit;

        foreach (var m in Targets())
        {
            m.SetVector("_Tilt", new Vector4(n.x, n.y, 0, 0));
            m.SetFloat("_PixelScale", scale);
        }
    }
}
