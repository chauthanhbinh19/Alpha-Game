using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum AttackShape { Rhombus, Square, Line, Cross }

// Đặt GameObject tại GÓC của ô (0,0). Ô (x,y) nằm theo trục X và Z.
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class AttackRangeVFX : MonoBehaviour
{
    [Header("Bàn cờ")]
    [SerializeField] private Vector2Int boardSize = new Vector2Int(12, 12);
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float yOffset = 0.02f;

    [Header("Hình dạng viền")]
    [SerializeField] private float beamHeight = 0.7f;
    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private float glowWidth = 0.22f;

    [Header("Hiệu ứng")]
    [SerializeField] private Shader shader;
    [SerializeField, ColorUsage(true, true)] private Color color = new Color(0.45f, 0.8f, 1f, 1f);
    [SerializeField] private float beamDensity = 7f;   // số tia trên mỗi đơn vị chiều dài
    [SerializeField] private float riseSpeed = 0.9f;
    [SerializeField, Range(0f, 2f)] private float glowStrength = 1f;
    [SerializeField, Range(0f, 2f)] private float fillStrength = 1f;

    [Header("Xem thử khi Play")]
    [SerializeField] private bool previewOnStart = true;
    [SerializeField] private Vector2Int previewCenter = new Vector2Int(5, 5);
    [SerializeField] private int previewRange = 2;
    [SerializeField] private AttackShape previewShape = AttackShape.Rhombus;
    [SerializeField] private Vector2Int previewFacing = new Vector2Int(0, 1);

    private Mesh mesh;
    private Material material;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        mesh = new Mesh { name = "AttackRange" };
        GetComponent<MeshFilter>().sharedMesh = mesh;

        material = new Material(shader != null ? shader : Shader.Find("VFX/AttackRangeBeam"));
        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
        meshRenderer.enabled = false;
        ApplyMaterial();
    }

    private void Start()
    {
        if (previewOnStart) Show(previewCenter, previewRange, previewShape, previewFacing);
    }

    private void OnValidate()
    {
        if (!Application.isPlaying || material == null) return;
        ApplyMaterial();
        if (previewOnStart) Show(previewCenter, previewRange, previewShape, previewFacing);
    }

    private void OnDestroy()
    {
        Destroy(mesh);
        Destroy(material);
    }

    public void Show(Vector2Int center, int range, AttackShape shape, Vector2Int facing)
    {
        Show(GetCells(center, range, shape, facing));
        SetCenter(new Vector2(center.x + 0.5f, center.y + 0.5f)); // ghi đè: lấy vị trí đứng làm tâm
    }

    // Hiện viền ngoài của một tập ô bất kỳ
    public void Show(IEnumerable<Vector2Int> cells)
    {
        var set = new HashSet<Vector2Int>(cells);
        set.RemoveWhere(c => c.x < 0 || c.y < 0 || c.x >= boardSize.x || c.y >= boardSize.y);
        BuildMesh(set);

        // Tâm để đốm sáng chạy vòng quanh viền
        Vector2 sum = Vector2.zero;
        foreach (var c in set) sum += new Vector2(c.x + 0.5f, c.y + 0.5f);
        Vector2 middle = set.Count > 0 ? sum / set.Count : sum;
        SetCenter(middle);
        meshRenderer.enabled = set.Count > 0;
    }

    private void SetCenter(Vector2 center) => material.SetVector("_Center", center);

    public void Hide() => meshRenderer.enabled = false;

    // facing chỉ dùng cho Line, ví dụ (0,1) là hướng +Z
    public static List<Vector2Int> GetCells(Vector2Int center, int range, AttackShape shape, Vector2Int facing)
    {
        var cells = new List<Vector2Int>();
        for (int dx = -range; dx <= range; dx++)
        {
            for (int dy = -range; dy <= range; dy++)
            {
                var d = new Vector2Int(dx, dy);
                bool inside;
                switch (shape)
                {
                    case AttackShape.Square:
                        inside = true;
                        break;
                    case AttackShape.Line:
                        int step = dx * facing.x + dy * facing.y;
                        inside = step >= 0 && d == facing * step;
                        break;
                    case AttackShape.Cross:
                        inside = dx == 0 || dy == 0;
                        break;
                    default: // Rhombus
                        inside = Mathf.Abs(dx) + Mathf.Abs(dy) <= range;
                        break;
                }
                if (inside) cells.Add(center + d);
            }
        }
        return cells;
    }

    private void ApplyMaterial()
    {
        material.SetColor("_Color", color);
        material.SetFloat("_Density", beamDensity);
        material.SetFloat("_Speed", riseSpeed);
        material.SetFloat("_Glow", glowStrength);
        material.SetFloat("_Fill", fillStrength);
        material.SetFloat("_CellSize", cellSize);
    }

    private void BuildMesh(HashSet<Vector2Int> cells)
    {
        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        foreach (var c in cells)
        {
            float x0 = c.x * cellSize, x1 = x0 + cellSize;
            float z0 = c.y * cellSize, z1 = z0 + cellSize;

            // Nền năng lượng trong ô: uv.x = 2
            AddQuad(new Vector3(x0, yOffset, z0), new Vector3(x1, yOffset, z0),
                    new Vector3(x1, yOffset, z1), new Vector3(x0, yOffset, z1), 2f, 0f, 0f);

            // Chỉ tạo cạnh khi ô bên cạnh không thuộc phạm vi
            if (!cells.Contains(c + Vector2Int.up)) AddEdge(new Vector3(x0, yOffset, z1), new Vector3(x1, yOffset, z1));
            if (!cells.Contains(c + Vector2Int.down)) AddEdge(new Vector3(x0, yOffset, z0), new Vector3(x1, yOffset, z0));
            if (!cells.Contains(c + Vector2Int.left)) AddEdge(new Vector3(x0, yOffset, z0), new Vector3(x0, yOffset, z1));
            if (!cells.Contains(c + Vector2Int.right)) AddEdge(new Vector3(x1, yOffset, z0), new Vector3(x1, yOffset, z1));
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();

        void AddEdge(Vector3 a, Vector3 b)
        {
            // Tường ánh sáng: uv.x = 0, uv.y = độ cao 0..1
            Vector3 up = Vector3.up * beamHeight;
            AddQuad(a, b, b + up, a + up, 0f, 0f, 1f);

            // Đường viền trên mặt sàn: uv.x = 1
            Vector3 dir = (b - a).normalized;
            Vector3 side = new Vector3(-dir.z, 0f, dir.x) * (lineWidth * 0.5f);
            Vector3 cap = dir * (lineWidth * 0.5f);
            AddQuad(a - cap - side, b + cap - side, b + cap + side, a - cap + side, 1f, 0f, 0f);

            // Quầng glow: uv.x = 3, uv.y = 0 ở viền và 1 ở mép ngoài
            Vector3 wide = new Vector3(-dir.z, 0f, dir.x) * glowWidth;
            AddQuad(a, b, b + wide, a + wide, 3f, 0f, 1f);
            AddQuad(a, b, b - wide, a - wide, 3f, 0f, 1f);
        }

        void AddQuad(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float kind, float low, float high)
        {
            int i = vertices.Count;
            vertices.Add(p0); vertices.Add(p1); vertices.Add(p2); vertices.Add(p3);
            uvs.Add(new Vector2(kind, low)); uvs.Add(new Vector2(kind, low));
            uvs.Add(new Vector2(kind, high)); uvs.Add(new Vector2(kind, high));
            triangles.Add(i); triangles.Add(i + 2); triangles.Add(i + 1);
            triangles.Add(i); triangles.Add(i + 3); triangles.Add(i + 2);
        }
    }
}
