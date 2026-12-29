// VfxGridDemo.cs - bấm Play rồi nhấn: 1-4 nổ theo cấp, 5 chém, 6 tên, 7 hồi máu, T đổi theme
using UnityEngine;
using GameVfx;

public class VfxGridDemo : MonoBehaviour
{
    public VfxThemeId theme = VfxThemeId.Fire;
    public Vector2Int target = new Vector2Int(4, 4);

    private void Update()
    {
        var vfx = VfxSystem.Instance;
        if (Input.GetKeyDown(KeyCode.T))
        {
            theme = (VfxThemeId)(((int)theme + 1) % VfxConstants.Count);
            Debug.Log(theme);
        }

        for (int range = 0; range <= 3; range++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + range))
                vfx.Play<GridExplosion>(target, theme, range, CellShape.Diamond,
                    onImpact: cells => Debug.Log($"Trúng {cells.Count} ô"));

        if (Input.GetKeyDown(KeyCode.Alpha5))
            vfx.Play<GridSlash>(target, theme, 1, CellShape.Front, direction: Vector2Int.up);
        if (Input.GetKeyDown(KeyCode.Alpha6))
            vfx.Play<GridArrow>(target, theme, from: Vector2Int.zero);
        if (Input.GetKeyDown(KeyCode.Alpha7))
            vfx.Play<GridHeal>(target, theme, 1);
    }
}
