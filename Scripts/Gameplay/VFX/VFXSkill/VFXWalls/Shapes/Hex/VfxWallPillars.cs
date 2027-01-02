// Cột lục giác cao thấp trên chân gai tinh thể.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallPillars : VfxWall
    {
        public static VfxWallPillars Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallPillars>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = -0.3f + i * 0.2f;
                float z = (i % 2 == 0 ? -0.09f : 0.09f) + (k.R(i) - 0.5f) * 0.06f;
                k.Column(x, z, 0.11f + k.R(i + 5) * 0.025f, 0.6f + k.R(i + 10) * 0.65f, (k.R(i + 15) - 0.5f) * 0.14f, x * 0.08f, z * 0.15f, 1f + k.R(i + 20) * 0.9f);
            }
            for (int i = 0; i < 14; i++)
            {
                float a = i * Mathf.PI / 7f + k.R(i + 30) * 0.3f;
                k.Shard(Mathf.Cos(a) * 0.27f, Mathf.Sin(a) * 0.22f, a, 0.16f + k.R(i + 45) * 0.08f, 0.14f + k.R(i + 60) * 0.24f, 0.08f, 0.2f);
            }
        }
    }
}
