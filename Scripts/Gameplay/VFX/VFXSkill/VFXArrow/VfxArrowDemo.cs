// VfxArrowDemo.cs - bắn từ vị trí GameObject này đến ô đích.
// Space = bắn, mũi tên trái/phải = đổi theme, phím 1-4 = đổi độ lớn vùng trúng.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxArrowDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.BlueFlame;
    [Range(0, 3)] public int range = 0;
    [Tooltip("Ô đích tính từ object này")] public Vector2Int targetCell = new Vector2Int(3, 3);
    [Tooltip("Nếu gán, mũi tên bay đến object này")] public Transform target;
    public float loopEvery = 2.5f;

    private float next;

    private void Update()
    {
        bool fire = Input.GetKeyDown(KeyCode.Space);

        int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        if (step != 0)
        {
            theme = (VfxThemeId)(((int)theme + step + VfxConstants.Count) % VfxConstants.Count);
            Debug.Log($"[VFX] theme: {theme}");
            fire = true;
        }

        for (int i = 0; i <= 3; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { range = i; fire = true; }

        if (fire || Time.unscaledTime >= next)
        {
            next = Time.unscaledTime + loopEvery;
            var vfx = VfxSystem.Instance;
            vfx.origin = transform.position; // ô (0,0) là người bắn
            Vector2Int cell = target != null ? vfx.WorldToCell(target.position) : targetCell;
            vfx.Play<VfxArrow>(cell, theme, range, CellShape.Circle, from: Vector2Int.zero);
        }
    }

    private void OnDrawGizmos()
    {
        var vfx = GetComponent<VfxSystem>();
        if (vfx == null) return;
        Vector3 end = target != null ? target.position : transform.position + (vfx.plane == GridPlane.XZ
            ? new Vector3(targetCell.x, 0, targetCell.y)
            : new Vector3(targetCell.x, targetCell.y, 0)) * vfx.cellSize;
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, end);
        Gizmos.DrawWireSphere(end, vfx.cellSize * (range + 0.5f));
    }
}
