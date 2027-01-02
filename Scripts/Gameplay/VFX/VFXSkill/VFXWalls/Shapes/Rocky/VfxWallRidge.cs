// Sống núi: các phiến đá nhọn nghiêng, cao dần ở giữa.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallRidge : VfxWall
    {
        public static VfxWallRidge Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallRidge>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 6; i++)
            {
                float x = -0.36f + i * 0.144f;
                float h = 0.25f + (1f - Mathf.Abs(x) * 2f) * 0.42f + k.R(i) * 0.12f;
                k.Stone(x, h * 0.85f, (k.R(i + 10) - 0.5f) * 0.18f, 0.11f, h, 0.15f + k.R(i + 20) * 0.08f, 0.5f, 0.55f, (k.R(i + 30) - 0.5f) * 50f, 0.3f + k.R(i + 40) * 0.2f);
            }
            for (int i = 0; i < 10; i++)
            {
                float x = -0.4f + (i % 5) * 0.2f;
                float z = i < 5 ? -0.3f : 0.3f;
                float w = 0.08f + k.R(i + 50) * 0.08f;
                k.Stone(x, w * 0.8f, z, w, w * (0.9f + k.R(i + 60)), w, 0.4f, 0.45f, i * 53f, 1f + k.R(i + 70) * 0.9f);
            }
        }
    }
}
