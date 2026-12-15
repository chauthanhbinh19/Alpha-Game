using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Gắn vào Plane / Cube / Quad. Chọn 1 trong 120 theme.
[ExecuteAlways, RequireComponent(typeof(Renderer))]
public class TileVFX : MonoBehaviour
{
    public enum TileShape { LucGiac, LucGiacNgang, Vuong, Tron }

    [HideInInspector] public int theme;          // 0..119
    public TileShape shape = TileShape.LucGiac;
    [Range(0, 3)] public float speed = 1f;
    [Range(0, 1.5f)] public float fill = 0.75f;
    [Range(0, 3)] public float glow = 1.2f;
    [Range(0.005f, 0.05f)] public float borderWidth = 0.018f;
    public bool onlyTopFace = true;
    [Tooltip("-1 = dùng kiểu viền của theme, 0..9 = tự chọn")]
    [Range(-1, 9)] public int borderOverride = -1;
    [SerializeField] Shader shader;

    // Mỗi dòng: Hệ | Tên:màu chính:màu phụ
    static readonly string[] Data =
    {
//BEGIN_DATA
        "Nước|Đại Dương:0A4FC4:6FE8FF|Ngọc Bích:047C74:7CFFE4|Biển Sâu:0B1F6E:3C8CFF|Suối Trong:1590D8:E4FBFF|San Hô:D8486A:FFD0B8|Đầm Lầy:2F6B3A:B7E27A|Thủy Triều Đêm:2A2580:8FA0FF|Bọt Biển:35B7C9:FFFFFF|Hồ Tiên:7A45D6:9CF6FF|Hải Vương:00627A:FFE27A",
        "Gió|Thanh Phong:2FA873:E2FFF0|Bão Cát:A87422:FFE7A8|Lốc Xoáy:4A6178:E8F4FF|Mây Trắng:8FB4D8:FFFFFF|Gió Xuân:5FBF3A:F3FFB0|Hoa Anh Đào:D8609A:FFE3F0|Cuồng Phong:146A6A:8CFFF0|Hoàng Hôn:D8561E:FFC27A|Gió Tím:6A45B8:DCCBFF|Cực Quang:0E8C86:B68CFF",
        "Lửa|Hỏa Ngục:D12A00:FFC23C|Phượng Hoàng:E85A00:FFF08A|Lửa Xanh:0A46E0:8CF0FF|Quỷ Hỏa:0E9A4A:C8FF6A|Hắc Hỏa:5A0A78:FF5AD0|Huyết Diễm:8E0014:FF5A3C|Bạch Viêm:C8A878:FFFFFF|Lửa Hồng:D0145A:FFB0D8|Thái Dương:E89A00:FFFBD0|Tro Tàn:6E4A3A:FF8A40",
        "Sét|Lôi Thần:2450E0:D8F4FF|Tử Lôi:6A1EC8:F0B8FF|Kim Lôi:C89000:FFF9B0|Hồng Lôi:C8105A:FFC8E0|Lục Lôi:0A8A3C:C8FFB0|Huyết Lôi:A00A0A:FF9A8A|Hắc Lôi:1A1A2E:9AB4FF|Bạch Lôi:8090B0:FFFFFF|Plasma:0AA0C0:FF78F0|Giông Bão:34465E:FFE860",
        "Băng|Băng Giá:2C8CD8:EEFCFF|Sông Băng:1A5A9A:9CE8FF|Tuyết Trắng:9AB8D0:FFFFFF|Băng Tím:6A58C8:EADCFF|Lam Ngọc:0A9A9A:D0FFF8|Băng Hồng:C86A9A:FFE8F4|Hàn Đêm:14306A:6CB4FF|Pha Lê:5AA8E0:FFF4C0|Băng Lục:2A8A6A:DCFFE8|Vĩnh Cửu:3A4A78:C8F0FF",
        "Đất|Dung Nham:8A1E00:FF9A1E|Sa Mạc:A87830:FFE0A0|Hổ Phách:B86A00:FFD050|Đá Cổ:5A5248:D8CCB0|Ngọc Lục Bảo:0A6A3A:5CFFA0|Hồng Ngọc:8A0A2A:FF5A7A|Lam Thạch:1A3A8A:5AB0FF|Thạch Anh:6A2A8A:E890FF|Mỏ Vàng:7A5200:FFEC70|Hắc Diện:2A1E30:FF6A2A",
        "Rừng|Rừng Xanh:1E7A28:C0FF70|Hoa Đào:C83C78:FFD8E8|Lá Thu:B8500A:FFD24A|Sen Hồ:1A8A7A:FFB8DC|Tre Trúc:4A8A1A:F0FF90|Oải Hương:6A4AB8:E8D0FF|Hướng Dương:C88A00:FFF46A|Nấm Phát Quang:106A8A:80FFD8|Cổ Thụ:4A5A20:E0C870|Huyết Hoa:901030:FF7888",
        "Độc|Kịch Độc:3A9A00:D8FF3A|Độc Tím:6A0A9A:E070FF|Axit:7AA800:FAFF60|Chướng Khí:4A6A2A:B8D880|Nọc Rắn:007A5A:70FFB0|Dịch Bệnh:6A6A10:E8D848|Độc Hồng:A8107A:FF80E0|Thủy Ngân:5A6A7A:E0F0FF|Huyết Độc:7A0A20:C8FF40|Sương Độc:2A5A6A:90F0D0",
        "Ánh Sáng|Thánh Quang:D8A000:FFFBE0|Thiên Thần:90A8D8:FFFFFF|Bình Minh:E86A3A:FFE8A0|Ánh Trăng:4A6AC0:E0ECFF|Thần Thánh:C87800:FFE060|Cầu Nguyện:C86A90:FFF0D0|Linh Quang:10A890:E0FFF0|Tử Quang:8A50D8:FFE0FF|Lam Quang:1A70E0:D0F4FF|Vinh Quang:C02020:FFD860",
        "Bóng Tối|Hư Không:3A0A7A:B060FF|Địa Ngục:6A0000:FF3A20|Ám Ảnh:14142A:7A7AB8|Huyết Nguyệt:8A0A3A:FF6A8A|Vực Thẳm:06284A:2AB0D8|Lời Nguyền:2A4A0A:9AE030|Tử Linh:0A4A3A:50FFC0|Hắc Kim:2A1E00:E8B830|Ma Mị:5A1068:FF70C8|Sương Đen:202830:A8C0D0",
        "Vũ Trụ|Ngân Hà:2A2A9A:C8B0FF|Tinh Vân:8A1A8A:FFA0E8|Sao Băng:0A3A8A:A0F0FF|Siêu Tân Tinh:C04A0A:FFF0A0|Lỗ Sâu:1A0A5A:40E0FF|Thiên Hà Lục:0A5A4A:A0FFC0|Sao Đỏ:7A0A1A:FFB070|Chòm Sao:14204A:FFE890|Vũ Trụ Hồng:A0286A:FFD0F0|Bụi Sao:4A4A6A:FFFFFF",
        "Công Nghệ|Cyber Xanh:0060C0:40F0FF|Ma Trận:006A10:40FF60|Neon Hồng:A00A6A:FF50D0|Cyber Vàng:8A7A00:FCEE0A|Cảnh Báo:9A1000:FF5040|Hologram:1A8AA0:D0FFFF|Synthwave:5A1AA8:FF8AD8|Hextech:0A5A8A:FFD878|Thép:3A4A5A:C0D8F0|Lò Phản Ứng:A85000:FFC060",
//END_DATA
    };
    public static readonly string[] BorderNames = "Dòng Chảy,Sao Chổi,Liếm Lửa,Gợn Sóng,Vòng Đôi,Tia Điện,Cổ Ngữ,Xung Nhịp,Gai Tinh Thể,Linh Cầu".Split(',');

    static Material shared;
    MaterialPropertyBlock block;

    public static int ThemeCount => Data.Length * 10;

    static void Read(int index, out string element, out string name, out string main, out string accent, out int border)
    {
        index = Mathf.Clamp(index, 0, ThemeCount - 1);
        int e = index / 10, v = index % 10;
        string[] row = Data[e].Split('|');
        string[] item = row[v + 1].Split(':');
        element = row[0];
        name = item[0];
        main = item[1];
        accent = item[2];
        border = (v + e * 3) % 10;
    }

    public static string ThemeName(int index)
    {
        Read(index, out var element, out var name, out _, out _, out var border);
        return element + "/" + name + " - " + BorderNames[border];
    }

    public void SetTheme(int index) { theme = Mathf.Clamp(index, 0, ThemeCount - 1); Apply(); }

    void Reset() { shader = Shader.Find("Custom/TileVFX"); Apply(); }
    void OnEnable() { Apply(); }
    void OnValidate() { if (isActiveAndEnabled) Apply(); }

    public void Apply()
    {
        if (shader == null) shader = Shader.Find("Custom/TileVFX");
        if (shader == null) return;
        if (shared == null) shared = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };

        var r = GetComponent<Renderer>();
        r.sharedMaterial = shared;

        Read(theme, out _, out _, out var main, out var accent, out var border);
        ColorUtility.TryParseHtmlString("#" + main, out var mainColor);
        ColorUtility.TryParseHtmlString("#" + accent, out var accentColor);

        if (block == null) block = new MaterialPropertyBlock();
        block.SetColor("_MainColor", mainColor);
        block.SetColor("_AccentColor", accentColor);
        block.SetFloat("_Element", theme / 10);
        block.SetFloat("_Border", borderOverride < 0 ? border : borderOverride);
        block.SetFloat("_Shape", (int)shape);
        block.SetFloat("_Speed", speed);
        block.SetFloat("_Fill", fill);
        block.SetFloat("_Glow", glow);
        block.SetFloat("_Width", borderWidth);
        block.SetFloat("_TopOnly", onlyTopFace ? 1 : 0);
        r.SetPropertyBlock(block);
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(TileVFX)), CanEditMultipleObjects]
public class TileVFXEditor : Editor
{
    string[] names;

    public override void OnInspectorGUI()
    {
        if (names == null)
        {
            names = new string[TileVFX.ThemeCount];
            for (int i = 0; i < names.Length; i++) names[i] = TileVFX.ThemeName(i);
        }

        serializedObject.Update();
        var p = serializedObject.FindProperty("theme");
        EditorGUI.showMixedValue = p.hasMultipleDifferentValues;
        EditorGUI.BeginChangeCheck();
        int value = EditorGUILayout.Popup("Theme", p.intValue, names);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("< Trước")) value = (p.intValue + names.Length - 1) % names.Length;
        if (GUILayout.Button("Sau >")) value = (p.intValue + 1) % names.Length;
        EditorGUILayout.EndHorizontal();
        if (EditorGUI.EndChangeCheck()) p.intValue = value;
        EditorGUI.showMixedValue = false;
        serializedObject.ApplyModifiedProperties();

        DrawDefaultInspector();
        foreach (var t in targets) ((TileVFX)t).Apply();
    }
}
#endif
