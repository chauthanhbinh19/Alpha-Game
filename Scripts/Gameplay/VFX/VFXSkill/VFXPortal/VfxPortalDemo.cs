// VfxPortalDemo.cs - mở cổng tại vị trí GameObject này.
// Space = mở / đóng, mũi tên trái/phải = đổi theme, phím 1-4 = đổi độ lớn.
using UnityEngine;
using GameVfx;

[RequireComponent(typeof(VfxSystem))]
public class VfxPortalDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Void;
    [Range(0, 3)] public int range = 1;

    private VfxPortal portal;

    private void Start() => Open();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (portal != null) { portal.Close(); portal = null; }
            else Open();
        }

        int step = Input.GetKeyDown(KeyCode.RightArrow) ? 1 : Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : 0;
        if (step != 0)
        {
            theme = (VfxThemeId)(((int)theme + step + VfxConstants.Count) % VfxConstants.Count);
            Debug.Log($"[VFX] theme: {theme}");
            Open();
        }
        for (int i = 0; i <= 3; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { range = i; Open(); }
    }

    private void Open()
    {
        if (portal != null) portal.Close();
        var vfx = VfxSystem.Instance;
        vfx.origin = transform.position;
        portal = vfx.Play<VfxPortal>(Vector2Int.zero, theme, range, CellShape.Circle);
        portal.Duration = 0f; // mở đến khi đóng
    }
}
