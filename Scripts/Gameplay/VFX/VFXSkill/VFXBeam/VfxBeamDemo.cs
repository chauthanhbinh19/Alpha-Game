// VfxBeamDemo.cs - laser giáng tại vị trí của GameObject này. Không đụng vào camera.
// Space = bắn ngay, mũi tên trái/phải = đổi theme, phím 1-4 = đổi độ lớn.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxBeamDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Plasma;
    [Range(0, 3)] public int range = 1;
    public float loopEvery = 3.2f;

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
            vfx.origin = transform.position; // ô (0,0) chính là object này
            vfx.Play<VfxBeam>(Vector2Int.zero, theme, range, CellShape.Circle);
        }
    }

    private void OnDrawGizmos() // thấy vùng trúng trong Scene kể cả khi chưa Play
    {
        var vfx = GetComponent<VfxSystem>();
        if (vfx == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, vfx.cellSize * (range + 0.5f));
    }
}
