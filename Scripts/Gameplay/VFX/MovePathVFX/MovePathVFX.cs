using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Đường dẫn + icon xuất phát/đích. Đặt GameObject tại GÓC của ô (0,0).
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MovePathVFX : MonoBehaviour
{
    [Header("Bàn cờ")]
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float yOffset = 0.04f;

    [Header("Đường dẫn")]
    [SerializeField] private Shader shader;
    [SerializeField, Range(0.1f, 1f)] private float widthRatio = 0.4f; // so với chiều rộng ô
    [SerializeField, ColorUsage(true, true)] private Color color = new Color(1f, 0.9f, 0.35f, 1f);
    [SerializeField] private float arrowSpeed = 1.2f; // 0 = đứng yên

    [Header("Texture ô đường đi (MoveTile.png)")]
    [SerializeField] private Texture2D tileImage;
    [SerializeField, Range(0.5f, 1f)] private float tileScale = 0.96f;
    [SerializeField, Range(0f, 1f)] private float tileOpacity = 0.9f;

    [Header("Tường ánh sáng cyberpunk (dùng DamageWall.shader)")]
    [SerializeField] private Shader wallShader;
    [SerializeField, ColorUsage(true, true)] private Color wallColor = new Color(1f, 0.75f, 0.1f, 1f);
    [SerializeField, ColorUsage(true, true)] private Color accentColor = new Color(0f, 0.9f, 1f, 1f);
    [SerializeField] private float wallHeight = 0.6f;

    [Header("Icon (MoveIcons.png)")]
    [SerializeField] private Texture2D iconAtlas;
    [SerializeField] private float iconSize = 0.95f;
    [SerializeField] private float pinSize = 0.8f;
    [SerializeField] private float pinHeight = 0.9f;

    private readonly List<Vector3> vertices = new List<Vector3>();
    private readonly List<Vector2> uvs = new List<Vector2>();
    private readonly List<Vector2> infos = new List<Vector2>();
    private readonly List<Vector2> offsets = new List<Vector2>();
    private readonly List<int> triangles = new List<int>();
    private readonly List<int> wallTriangles = new List<int>();

    private Mesh mesh;
    private Material material;
    private Material wallMaterial;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        mesh = new Mesh { name = "MovePath" };
        GetComponent<MeshFilter>().sharedMesh = mesh;

        material = new Material(shader != null ? shader : Shader.Find("VFX/MovePath"));
        material.renderQueue = (int)RenderQueue.Transparent + 20;
        meshRenderer = GetComponent<MeshRenderer>();
        wallMaterial = new Material(wallShader != null ? wallShader : Shader.Find("VFX/DamageWall"));
        wallMaterial.renderQueue = (int)RenderQueue.Transparent + 21;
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

    // path: danh sách ô liền kề, từ ô xuất phát đến ô đích (xem MovePathfinder)
    public void Show(IReadOnlyList<Vector2Int> path)
    {
        if (path == null || path.Count == 0) { Hide(); return; }

        material.mainTexture = iconAtlas;
        material.SetTexture("_TileTex", tileImage);
        material.SetFloat("_TileOpacity", tileOpacity);
        material.SetColor("_Color", color);
        material.SetFloat("_Speed", arrowSpeed);
        wallMaterial.SetColor("_Color", wallColor);
        wallMaterial.SetColor("_Accent", accentColor);

        vertices.Clear(); uvs.Clear(); infos.Clear(); offsets.Clear(); triangles.Clear(); wallTriangles.Clear();

        // Thứ tự thêm = thứ tự vẽ: đường, icon phẳng, ghim đích
        if (path.Count > 1)
        {
            AddPathCells(path);
            AddRibbon(Smooth(path));
        }
        AddFlatIcon(Center(path[0]), 0);
        if (path.Count > 1)
        {
            Vector3 end = Center(path[path.Count - 1]);
            AddFlatIcon(end, 1);
            AddPin(end + Vector3.up * pinHeight * cellSize);
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetUVs(1, infos);
        mesh.SetUVs(2, offsets);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(triangles, 0);
        mesh.SetTriangles(wallTriangles, 1);
        mesh.RecalculateBounds();
        meshRenderer.enabled = true;
    }

    public void Hide() => meshRenderer.enabled = false;

    private Vector3 Center(Vector2Int c) => new Vector3((c.x + 0.5f) * cellSize, yOffset, (c.y + 0.5f) * cellSize);

    // Bo tròn các góc rẽ bằng đường cong Bezier bậc 2
    private List<Vector3> Smooth(IReadOnlyList<Vector2Int> path)
    {
        var points = new List<Vector3> { Center(path[0]) };
        for (int i = 1; i < path.Count - 1; i++)
        {
            Vector3 p = Center(path[i]);
            Vector3 into = (p - Center(path[i - 1])).normalized;
            Vector3 outOf = (Center(path[i + 1]) - p).normalized;
            if (Vector3.Dot(into, outOf) > 0.99f) { points.Add(p); continue; }

            Vector3 a = p - into * 0.35f * cellSize, b = p + outOf * 0.35f * cellSize;
            for (int s = 0; s <= 8; s++)
            {
                float t = s / 8f;
                points.Add(Vector3.Lerp(Vector3.Lerp(a, p, t), Vector3.Lerp(p, b, t), t));
            }
        }
        points.Add(Center(path[path.Count - 1]));
        return points;
    }

    // Texture từng ô + tường dựng quanh viền ngoài của cả đường đi
    private void AddPathCells(IReadOnlyList<Vector2Int> path)
    {
        var cells = new HashSet<Vector2Int>(path);
        foreach (var c in cells)
        {
            float x0 = c.x * cellSize, x1 = x0 + cellSize;
            float z0 = c.y * cellSize, z1 = z0 + cellSize;
            float y = yOffset - 0.005f;

            int i = vertices.Count;
            float m = cellSize * (1f - tileScale) * 0.5f; // khe giữa các ô
            Add(new Vector3(x0 + m, y, z0 + m), new Vector2(0, 0), 3, Vector2.zero);
            Add(new Vector3(x1 - m, y, z0 + m), new Vector2(1, 0), 3, Vector2.zero);
            Add(new Vector3(x1 - m, y, z1 - m), new Vector2(1, 1), 3, Vector2.zero);
            Add(new Vector3(x0 + m, y, z1 - m), new Vector2(0, 1), 3, Vector2.zero);
            Quad(i);

            if (!cells.Contains(c + Vector2Int.up)) AddWall(new Vector3(x0, y, z1), new Vector3(x1, y, z1), c.x);
            if (!cells.Contains(c + Vector2Int.down)) AddWall(new Vector3(x0, y, z0), new Vector3(x1, y, z0), c.x);
            if (!cells.Contains(c + Vector2Int.left)) AddWall(new Vector3(x0, y, z0), new Vector3(x0, y, z1), c.y);
            if (!cells.Contains(c + Vector2Int.right)) AddWall(new Vector3(x1, y, z0), new Vector3(x1, y, z1), c.y);
        }
    }

    private void AddWall(Vector3 a, Vector3 b, float start)
    {
        int i = vertices.Count;
        Vector3 up = Vector3.up * wallHeight * cellSize;
        Add(a, new Vector2(start, 0), 0, Vector2.zero);
        Add(b, new Vector2(start + 1, 0), 0, Vector2.zero);
        Add(b + up, new Vector2(start + 1, 1), 0, Vector2.zero);
        Add(a + up, new Vector2(start, 1), 0, Vector2.zero);

        wallTriangles.Add(i); wallTriangles.Add(i + 2); wallTriangles.Add(i + 1);
        wallTriangles.Add(i); wallTriangles.Add(i + 3); wallTriangles.Add(i + 2);
    }

    private void AddRibbon(List<Vector3> points)
    {
        float half = cellSize * widthRatio * 0.5f, length = 0f;
        int first = vertices.Count;

        for (int i = 0; i < points.Count; i++)
        {
            if (i > 0) length += Vector3.Distance(points[i], points[i - 1]) / cellSize;
            Vector3 dir = (points[Mathf.Min(i + 1, points.Count - 1)] - points[Mathf.Max(i - 1, 0)]).normalized;
            Vector3 side = new Vector3(-dir.z, 0f, dir.x) * half;
            Add(points[i] - side, new Vector2(length, -1f), 0, Vector2.zero);
            Add(points[i] + side, new Vector2(length, 1f), 0, Vector2.zero);
        }

        for (int i = 0; i < points.Count - 1; i++)
        {
            int v = first + i * 2;
            triangles.Add(v); triangles.Add(v + 1); triangles.Add(v + 3);
            triangles.Add(v); triangles.Add(v + 3); triangles.Add(v + 2);
        }
    }

    private void AddFlatIcon(Vector3 center, int icon)
    {
        float h = cellSize * iconSize * 0.5f;
        int i = vertices.Count;
        Add(center + new Vector3(-h, 0f, -h), Atlas(icon, 0, 0), 1, Vector2.zero);
        Add(center + new Vector3(h, 0f, -h), Atlas(icon, 1, 0), 1, Vector2.zero);
        Add(center + new Vector3(h, 0f, h), Atlas(icon, 1, 1), 1, Vector2.zero);
        Add(center + new Vector3(-h, 0f, h), Atlas(icon, 0, 1), 1, Vector2.zero);
        Quad(i);
    }

    private void AddPin(Vector3 center)
    {
        float h = cellSize * pinSize * 0.5f;
        int i = vertices.Count;
        Add(center, Atlas(2, 0, 0), 2, new Vector2(-h, -h));
        Add(center, Atlas(2, 1, 0), 2, new Vector2(h, -h));
        Add(center, Atlas(2, 1, 1), 2, new Vector2(h, h));
        Add(center, Atlas(2, 0, 1), 2, new Vector2(-h, h));
        Quad(i);
    }

    private static Vector2 Atlas(int icon, float u, float v) => new Vector2((icon + u) / 3f, v);

    private void Add(Vector3 position, Vector2 uv, int kind, Vector2 offset)
    {
        vertices.Add(position);
        uvs.Add(uv);
        infos.Add(new Vector2(kind, 0f));
        offsets.Add(offset);
    }

    private void Quad(int i)
    {
        triangles.Add(i); triangles.Add(i + 2); triangles.Add(i + 1);
        triangles.Add(i); triangles.Add(i + 3); triangles.Add(i + 2);
    }
}
