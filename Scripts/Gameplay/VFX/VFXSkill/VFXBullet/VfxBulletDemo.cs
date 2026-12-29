// VfxBulletDemo.cs - bắn từ vị trí GameObject này đến ô đích.
// Space = bắn, mũi tên trái/phải = đổi theme, phím 1/2/3 = đơn/loạt/shotgun.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxBulletDemo : MonoBehaviour
{
    public enum Gun { Single, Burst, Shotgun }
    public Gun gun = Gun.Burst;
    public VfxThemeId theme = VfxThemeId.Overload;
    [Tooltip("Ô đích tính từ object này")] public Vector2Int targetCell = new Vector2Int(3, 3);
    [Tooltip("Nếu gán, đạn bay đến object này")] public Transform target;
    public float loopEvery = 1.5f;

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

        for (int i = 0; i <= 2; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { gun = (Gun)i; fire = true; }

        if (!fire && Time.unscaledTime < next) return;
        next = Time.unscaledTime + loopEvery;

        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position; // ô (0,0) là người bắn
        Vector2Int cell = target != null ? vfx.WorldToCell(target.position) : targetCell;

        if (gun == Gun.Single) vfx.Play<VfxBullet>(cell, theme, from: Vector2Int.zero);
        else if (gun == Gun.Burst) vfx.Play<VfxBulletBurst>(cell, theme, from: Vector2Int.zero);
        else vfx.Play<VfxBulletShotgun>(cell, theme, from: Vector2Int.zero);
    }

    private void OnDrawGizmos()
    {
        var vfx = GetComponent<VfxSystem>();
        if (vfx == null) return;
        Vector3 end = target != null ? target.position : transform.position + (vfx.plane == GridPlane.XZ
            ? new Vector3(targetCell.x, 0, targetCell.y)
            : new Vector3(targetCell.x, targetCell.y, 0)) * vfx.cellSize;
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, end);
        Gizmos.DrawWireSphere(end, vfx.cellSize * 0.5f);
    }
}
