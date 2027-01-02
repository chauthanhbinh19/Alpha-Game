// Đá vụn chất thành gò.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallRubble : VfxWall
    {
        public static VfxWallRubble Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallRubble>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 34; i++)
            {
                float r = Mathf.Sqrt(k.R(i)) * 0.4f;
                float a = i * 2.4f;
                float w = 0.07f + k.R(i + 40) * 0.07f;
                k.Stone(Mathf.Cos(a) * r, w * 0.6f + (0.4f - r) * k.R(i + 80), Mathf.Sin(a) * r, w, w * 0.8f, w, 0.35f, 0.5f, i * 37f, 1f + k.R(i + 90) * 0.9f);
            }
        }
    }
}
