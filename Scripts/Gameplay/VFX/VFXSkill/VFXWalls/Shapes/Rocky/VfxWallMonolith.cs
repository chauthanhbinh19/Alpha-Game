// Bia đá đơn độc cao lớn.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallMonolith : VfxWall
    {
        public static VfxWallMonolith Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallMonolith>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.7f, 0f, 0.2f, 0.72f, 0.12f, 0.22f, 0.22f, 15f, 1.2f);
            k.Stone(0f, 0.08f, 0f, 0.4f, 0.09f, 0.34f, 0.3f, 0.15f, 0f, 0.2f);
            for (int i = 0; i < 5; i++)
                k.Stone(Mathf.Cos(i * 1.3f) * 0.36f, 0.2f, Mathf.Sin(i * 1.3f) * 0.32f, 0.08f, 0.1f + k.R(i) * 0.1f, 0.07f, 0.4f, 0.3f, i * 50f, 1.6f);
        }
    }
}
