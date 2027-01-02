// Cổng đá vòm.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallArch : VfxWall
    {
        public static VfxWallArch Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallArch>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 9; i++)
            {
                float a = i * Mathf.PI / 8f;
                k.Stone(Mathf.Cos(a) * 0.36f, 0.22f + Mathf.Sin(a) * 0.65f, 0f, 0.13f, 0.13f, 0.17f, 0.3f, 0.2f, 0f, 1f + k.R(i) * 0.9f);
            }
            k.Stone(-0.36f, 0.08f, 0f, 0.14f, 0.1f, 0.22f, 0.3f, 0.2f, 0f, 0.3f);
            k.Stone(0.36f, 0.08f, 0f, 0.14f, 0.1f, 0.22f, 0.3f, 0.2f, 0f, 0.3f);
        }
    }
}
