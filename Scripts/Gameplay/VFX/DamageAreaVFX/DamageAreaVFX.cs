using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum SkillVfxType { Attack, Defense, Buff, Debuff, Heal, Summon }

[System.Serializable]
public class SkillVfxStyle
{
    public SkillVfxType type;
    public Texture2D tileImage;
    [ColorUsage(true, true)] public Color wallColor;
    [ColorUsage(true, true)] public Color accentColor;

    public SkillVfxStyle(SkillVfxType type, Color wallColor, Color accentColor)
    {
        this.type = type;
        this.wallColor = wallColor;
        this.accentColor = accentColor;
    }
}

// VFX vùng sát thương, chạy độc lập. Đặt GameObject tại GÓC của ô (0,0).
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DamageAreaVFX : MonoBehaviour
{
    [Header("Bàn cờ")]
    [SerializeField] private Vector2Int boardSize = new Vector2Int(12, 12);
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float yOffset = 0.03f;

    [Header("Texture ô")]
    [SerializeField] private Shader shader;
    [SerializeField, Range(0.5f, 1f)] private float tileScale = 0.96f;
    [SerializeField, Range(0f, 1f)] private float opacity = 0.9f;
    [SerializeField] private bool showTargetMarker = true;

    [Header("Tường ánh sáng cyberpunk")]
    [SerializeField] private Shader wallShader;
    [SerializeField] private float wallHeight = 0.6f;

    [Header("Màu theo loại skill (kéo DamageTile_*.png vào Tile Image)")]
    [SerializeField] private SkillVfxStyle[] styles =
    {
        new SkillVfxStyle(SkillVfxType.Attack,  new Color(1f, 0.12f, 0.4f),   new Color(0f, 0.9f, 1f)),
        new SkillVfxStyle(SkillVfxType.Defense, new Color(0.15f, 0.45f, 1f),  new Color(0.6f, 0.95f, 1f)),
        new SkillVfxStyle(SkillVfxType.Buff,    new Color(1f, 0.5f, 0.05f),   new Color(1f, 0.95f, 0.3f)),
        new SkillVfxStyle(SkillVfxType.Debuff,  new Color(0.6f, 0.15f, 1f),   new Color(0.6f, 1f, 0.2f)),
        new SkillVfxStyle(SkillVfxType.Heal,    new Color(0.1f, 0.9f, 0.35f), new Color(0.75f, 1f, 0.45f)),
        new SkillVfxStyle(SkillVfxType.Summon,  new Color(0f, 0.85f, 0.75f),  new Color(1f, 0.3f, 0.85f))
    };

    [Header("Mẫu sát thương (ô phụ tính từ ô chính, +Y là phía trước)")]
    [SerializeField] private List<Vector2Int> secondaryOffsets = new List<Vector2Int>
    {
        new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(-1, 0), new Vector2Int(1, 0)
    };
    [SerializeField] private bool rotateToDirection = false;

    private Mesh mesh;
    private Material material;
    private Material wallMaterial;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        mesh = new Mesh { name = "DamageArea" };
        GetComponent<MeshFilter>().sharedMesh = mesh;

        material = new Material(shader != null ? shader : Shader.Find("VFX/DamageTile"));
        material.renderQueue = (int)RenderQueue.Transparent + 10; // vẽ đè lên lớp tầm đánh
        meshRenderer = GetComponent<MeshRenderer>();
        wallMaterial = new Material(wallShader != null ? wallShader : Shader.Find("VFX/DamageWall"));
        wallMaterial.renderQueue = (int)RenderQueue.Transparent + 11;
        meshRenderer.sharedMaterials = new[] { material, wallMaterial };
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.enabled = false;
    }

    private void OnDestroy()
    {
        Destroy(mesh);
        Destroy(material);
        Destroy(wallMaterial);
    }

    // target: ô đang nhắm, attacker: ô đang đứng
    public void Show(Vector2Int target, Vector2Int attacker, SkillVfxType type = SkillVfxType.Attack)
    {
        Vector2Int forward = rotateToDirection ? Facing(target - attacker) : Vector2Int.up;
        Vector2Int right = new Vector2Int(forward.y, -forward.x);

        var cells = new HashSet<Vector2Int> { target };
        foreach (var o in secondaryOffsets) cells.Add(target + right * o.x + forward * o.y);
        cells.RemoveWhere(c => c.x < 0 || c.y < 0 || c.x >= boardSize.x || c.y >= boardSize.y);

        SkillVfxStyle style = System.Array.Find(styles, s => s.type == type);
        if (style == null) { Hide(); return; }

        material.mainTexture = style.tileImage;
        material.SetFloat("_Opacity", opacity);
        wallMaterial.SetColor("_Color", style.wallColor);
        wallMaterial.SetColor("_Accent", style.accentColor);
        BuildMesh(cells, target);
        meshRenderer.enabled = cells.Count > 0;
    }

    public void Hide() => meshRenderer.enabled = false;

    // Đổi mẫu lúc chạy (ví dụ theo skill đang chọn)
    public void SetPattern(IEnumerable<Vector2Int> offsets, bool rotate)
    {
        secondaryOffsets = new List<Vector2Int>(offsets);
        rotateToDirection = rotate;
    }

    private void BuildMesh(HashSet<Vector2Int> cells, Vector2Int target)
    {
        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var marks = new List<Vector2>(); // x = 1 nếu là ô chính
        var triangles = new List<int>();
        float half = cellSize * tileScale * 0.5f;

        foreach (var c in cells)
        {
            var mid = new Vector3((c.x + 0.5f) * cellSize, yOffset, (c.y + 0.5f) * cellSize);
            var mark = new Vector2(showTargetMarker && c == target ? 1f : 0f, 0f);
            int i = vertices.Count;

            vertices.Add(mid + new Vector3(-half, 0f, -half));
            vertices.Add(mid + new Vector3(half, 0f, -half));
            vertices.Add(mid + new Vector3(half, 0f, half));
            vertices.Add(mid + new Vector3(-half, 0f, half));
            uvs.Add(new Vector2(0, 0)); uvs.Add(new Vector2(1, 0));
            uvs.Add(new Vector2(1, 1)); uvs.Add(new Vector2(0, 1));
            for (int k = 0; k < 4; k++) marks.Add(mark);

            triangles.Add(i); triangles.Add(i + 2); triangles.Add(i + 1);
            triangles.Add(i); triangles.Add(i + 3); triangles.Add(i + 2);
        }

        // Tường chỉ dựng ở viền ngoài của vùng
        var wallTriangles = new List<int>();
        foreach (var c in cells)
        {
            float x0 = c.x * cellSize, x1 = x0 + cellSize;
            float z0 = c.y * cellSize, z1 = z0 + cellSize;
            if (!cells.Contains(c + Vector2Int.up)) AddWall(new Vector3(x0, yOffset, z1), new Vector3(x1, yOffset, z1), c.x);
            if (!cells.Contains(c + Vector2Int.down)) AddWall(new Vector3(x0, yOffset, z0), new Vector3(x1, yOffset, z0), c.x);
            if (!cells.Contains(c + Vector2Int.left)) AddWall(new Vector3(x0, yOffset, z0), new Vector3(x0, yOffset, z1), c.y);
            if (!cells.Contains(c + Vector2Int.right)) AddWall(new Vector3(x1, yOffset, z0), new Vector3(x1, yOffset, z1), c.y);
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, marks);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(triangles, 0);
        mesh.SetTriangles(wallTriangles, 1);
        mesh.RecalculateBounds();

        void AddWall(Vector3 a, Vector3 b, float start)
        {
            int i = vertices.Count;
            Vector3 up = Vector3.up * wallHeight;
            vertices.Add(a); vertices.Add(b); vertices.Add(b + up); vertices.Add(a + up);
            uvs.Add(new Vector2(start, 0)); uvs.Add(new Vector2(start + 1, 0));
            uvs.Add(new Vector2(start + 1, 1)); uvs.Add(new Vector2(start, 1));
            for (int k = 0; k < 4; k++) marks.Add(Vector2.zero);

            wallTriangles.Add(i); wallTriangles.Add(i + 2); wallTriangles.Add(i + 1);
            wallTriangles.Add(i); wallTriangles.Add(i + 3); wallTriangles.Add(i + 2);
        }
    }

    private static Vector2Int Facing(Vector2Int d)
    {
        if (Mathf.Abs(d.x) > Mathf.Abs(d.y)) return d.x > 0 ? Vector2Int.right : Vector2Int.left;
        return d.y < 0 ? Vector2Int.down : Vector2Int.up;
    }
}

// Đổi mã SkillSubType trong database sang loại VFX
public static class SkillVfxTypes
{
    public static SkillVfxType FromCode(string code)
    {
        switch (code?.Trim().ToUpperInvariant())
        {
            case "DEFENSE": return SkillVfxType.Defense;
            case "BUFF": return SkillVfxType.Buff;
            case "DEBUFF":
            case "CONTROL": return SkillVfxType.Debuff;
            case "HEAL":
            case "CLEANSE": return SkillVfxType.Heal;
            case "SUMMON": return SkillVfxType.Summon;
            default: return SkillVfxType.Attack; // ATTACK, DAMAGE, đánh thường
        }
    }
}
