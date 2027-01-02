// Tường đổ: các cột đá xếp chồng cao thấp, gạch vụn dưới chân.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallRuin : VfxWall
    {
        public static VfxWallRuin Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallRuin>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.23f : 0.23f;
                float z = i < 2 ? -0.23f : 0.23f;
                int count = i == 2 ? 3 : 1 + (int)(k.R(i) * 2f);
                for (int j = 0; j < count; j++)
                    k.Stone(x, 0.16f + j * 0.29f, z, 0.23f, 0.15f, 0.23f, 0.18f, 0.16f + j * 0.06f, (k.R(i * 5 + j) - 0.5f) * 20f, 1f + k.R(i + j * 7) * 0.9f);
            }
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f + k.R(i + 20);
                float w = 0.06f + k.R(i + 30) * 0.07f;
                k.Stone(Mathf.Cos(a) * 0.42f, w * 0.7f, Mathf.Sin(a) * 0.42f, w, w * 0.7f, w, 0.35f, 0.5f, i * 47f, 1.1f);
            }
        }
    }
}
