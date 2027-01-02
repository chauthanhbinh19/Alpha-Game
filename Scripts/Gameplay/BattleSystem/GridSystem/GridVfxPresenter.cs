using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Cầu nối giữa GridManager và 3 VFX. Không tự tính tầm đi / tầm đánh:
// chỉ đọc trạng thái mà GridManager đã đặt lên các GridCell rồi vẽ theo.
// KHÔNG đặt object này (và các VFX) làm con của GridParent.
public class GridVfxPresenter : MonoBehaviour
{
    [Header("VFX (object con của object này, Transform để 0)")]
    [SerializeField] private AttackRangeVFX attackRangeVfx;
    [SerializeField] private AttackRangeVFX moveRangeVfx;
    [SerializeField] private DamageAreaVFX damageVfx;
    [SerializeField] private MovePathVFX pathVfx;

    [Header("Tùy chọn")]
    [SerializeField] private Camera boardCamera;
    [SerializeField] private float heightOffset = 0f;           // chỉnh nếu VFX bị chìm / nổi
    [SerializeField] private bool hideOriginalOverlays = true;  // ẩn lớp tô màu phẳng cũ

    private GridManager grid;
    private Vector2Int min;        // GridPosition nhỏ nhất, ví dụ (-6,-6)
    private Vector2Int size;
    private GridCell[,] cells;
    private bool aligned;
    private int lastState;
    private Vector2Int? hovered;
    private SkillVfxType hoveredType;

    private void LateUpdate()
    {
        if (!aligned && !TryAlign()) return;

        int state = ComputeState();
        if (state != lastState)
        {
            lastState = state;
            Redraw();
        }
        UpdateDamageHover();
    }

    // Gọi lại hàm này nếu sàn đấu được di chuyển hoặc sinh lại
    public void Realign()
    {
        aligned = false;
        lastState = 0;
        hovered = null;
    }

    private bool TryAlign()
    {
        grid = GridManager.Instance;
        if (grid == null || !grid.IsGridReady()) return false;

        min = new Vector2Int(-grid.Width / 2, -grid.Height / 2);
        size = new Vector2Int(grid.Width / 2 - min.x, grid.Height / 2 - min.y);

        cells = new GridCell[size.x, size.y];
        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
                cells[x, y] = grid.GetCellAt(min.x + x, min.y + y);

        GridCell first = cells[0, 0], nextX = cells[1, 0], nextZ = cells[0, 1];
        if (first == null || nextX == null || nextZ == null || first.Platform == null) return false;

        // Lấy vị trí thật của ô, không giả định CellSize
        Vector3 c0 = first.Platform.bounds.center;
        Vector3 dx = nextX.Platform.bounds.center - c0;
        Vector3 dz = nextZ.Platform.bounds.center - c0;
        Quaternion rotation = grid.GridParent != null ? grid.GridParent.rotation : Quaternion.identity;
        float step = dx.magnitude;

        Vector3 localX = Quaternion.Inverse(rotation) * dx / step;
        Vector3 localZ = Quaternion.Inverse(rotation) * dz / step;
        if (Vector3.Dot(localX, Vector3.right) < 0.99f || Vector3.Dot(localZ, Vector3.forward) < 0.99f)
        {
            Debug.LogError("[GridVfxPresenter] Các ô không xếp theo (x → +X, z → +Z). " +
                           "Kiểm tra GridParent có gắn Grid3DLayout / GridRingLayout không.");
            enabled = false;
            return false;
        }

        // VFX giữ cellSize = 1, phóng to cả object theo khoảng cách giữa 2 ô
        Vector3 corner = c0 - rotation * new Vector3(step * 0.5f, 0f, step * 0.5f);
        corner.y = first.Platform.bounds.max.y + heightOffset;
        transform.SetPositionAndRotation(corner, rotation);
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        transform.localScale = new Vector3(step / parentScale.x, step / parentScale.y, step / parentScale.z);

        attackRangeVfx.Hide();
        moveRangeVfx.Hide();
        damageVfx.Hide();
        pathVfx.Hide();
        aligned = true;
        return true;
    }

    // Mã băm trạng thái các ô, để chỉ dựng lại mesh khi có thay đổi
    private int ComputeState()
    {
        int hash = 17;
        foreach (var cell in cells)
        {
            int flags = 0;
            if (cell != null)
            {
                if (cell.IsWalkableRange) flags |= 1;
                if (cell.IsAttackRange) flags |= 2;
            }
            hash = unchecked(hash * 31 + flags);
        }

        if (TryGetShownPath(out List<GridCell> path))
            foreach (var cell in path)
                hash = unchecked(hash * 31 + cell.CellId + 1);

        return hash;
    }

    // Đường đi chỉ được vẽ khi ô đích đang hiển thị là đích (giống HighlightPath)
    private bool TryGetShownPath(out List<GridCell> path)
    {
        path = grid.GetCurrentPath();
        if (path == null || path.Count < 2) return false;

        Renderer r = path[path.Count - 1].MovementPlatform;
        return r != null && r.gameObject.activeSelf && r.sharedMaterial == grid.Palette.DestinationMaterial;
    }

    private void Redraw()
    {
        var walk = new List<Vector2Int>();
        var attack = new List<Vector2Int>();

        foreach (var cell in cells)
        {
            if (cell == null) continue;
            if (cell.IsWalkableRange) walk.Add(ToVfx(cell));
            if (cell.IsAttackRange) attack.Add(ToVfx(cell));

            if (!hideOriginalOverlays) continue;
            // Ô "hết điểm di chuyển" vẫn giữ màu cũ để người chơi thấy
            if (cell.MovementPlatform != null) cell.MovementPlatform.forceRenderingOff = cell.IsWalkableRange;
            if (cell.AttackPlatform != null) cell.AttackPlatform.forceRenderingOff = true;
        }

        ShowOutline(moveRangeVfx, walk);
        ShowOutline(attackRangeVfx, attack);

        if (TryGetShownPath(out List<GridCell> path))
            pathVfx.Show(path.ConvertAll(ToVfx));
        else
            pathVfx.Hide();

        hovered = null;
        damageVfx.Hide();
    }

    private void ShowOutline(AttackRangeVFX vfx, List<Vector2Int> list)
    {
        if (list.Count == 0) { vfx.Hide(); return; }

        // Thêm ô đang đứng để viền không bị thủng ở giữa
        GridCell origin = grid.SelectedCell;
        if (origin != null)
        {
            Vector2Int o = ToVfx(origin);
            if (!list.Contains(o) && list.Exists(c => Mathf.Abs(c.x - o.x) + Mathf.Abs(c.y - o.y) == 1))
                list.Add(o);
        }
        vfx.Show(list);
    }

    // Vùng sát thương đi theo chuột / ngón tay, chỉ hiện trong tầm đánh
    private void UpdateDamageHover()
    {
        Vector2Int? target = null;
        GridCell origin = grid.SelectedCell;

        if (origin != null && TryGetPointerCell(out Vector2Int p) && cells[p.x, p.y] != null && cells[p.x, p.y].IsAttackRange)
            target = p;

        SkillVfxType type = SkillVfxTypes.FromCode(grid.SelectedSkillCode); // null = đánh thường
        if (target == hovered && type == hoveredType) return;
        hovered = target;
        hoveredType = type;

        if (target.HasValue) damageVfx.Show(target.Value, ToVfx(origin), type);
        else damageVfx.Hide();
    }

    private bool TryGetPointerCell(out Vector2Int cell)
    {
        cell = default;
        Camera cam = boardCamera != null ? boardCamera : Camera.main;
        if (cam == null) return false;

#if ENABLE_INPUT_SYSTEM
        if (Pointer.current == null) return false;
        Vector2 screen = Pointer.current.position.ReadValue();
#else
        Vector2 screen = Input.mousePosition;
#endif
        Ray ray = cam.ScreenPointToRay(screen);
        var floor = new Plane(transform.up, transform.position);
        if (!floor.Raycast(ray, out float distance)) return false;

        Vector3 local = transform.InverseTransformPoint(ray.GetPoint(distance));
        cell = new Vector2Int(Mathf.FloorToInt(local.x), Mathf.FloorToInt(local.z));
        return cell.x >= 0 && cell.y >= 0 && cell.x < size.x && cell.y < size.y;
    }

    private Vector2Int ToVfx(GridCell cell) => cell.GridPosition - min;
}
