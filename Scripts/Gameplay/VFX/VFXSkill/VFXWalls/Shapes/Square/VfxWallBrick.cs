// Tường gạch đá: ba hàng so le, đỉnh có răng lược.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallBrick : VfxWall
    {
        public static VfxWallBrick Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallBrick>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.38f, 0f, 0.4f, 0.38f, 0.4f, 0.05f, 0f, 0f, 0f);
            for (int row = 0; row < 3; row++)
            for (int s = 0; s < 4; s++)
            for (int i = 0; i < 2; i++)
            {
                float a = s * Mathf.PI / 2f;
                float cut = row % 2 == 0 ? 0f : (s % 2 == 0 ? 0.12f : -0.12f);
                float u = i == 0 ? -0.24f + cut * 0.5f : 0.24f + cut * 0.5f;
                float half = i == 0 ? 0.23f + cut * 0.5f : 0.23f - cut * 0.5f;
                k.Stone(Mathf.Cos(a) * 0.42f - Mathf.Sin(a) * u, 0.13f + row * 0.26f, Mathf.Sin(a) * 0.42f + Mathf.Cos(a) * u, 0.08f, 0.12f, half, 0.22f, 0.12f, -s * 90f, 1f + k.R(row * 8 + s * 2 + i) * 0.9f);
            }
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.31f : 0.31f;
                float z = i < 2 ? -0.31f : 0.31f;
                k.Stone(x, 0.9f, z, 0.17f, 0.13f + k.R(i + 40) * 0.05f, 0.17f, 0.2f, 0.12f, 0f, 1.2f + i * 0.15f);
            }
            k.Stone(0f, 0.76f, 0f, 0.4f, 0.04f, 0.4f, 0.1f, 0f, 0f, 0.2f);
        }
    }
}
