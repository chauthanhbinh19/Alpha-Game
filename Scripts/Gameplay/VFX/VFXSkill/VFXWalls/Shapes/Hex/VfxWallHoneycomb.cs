// Sàn tổ ong thấp, gồ ghề.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallHoneycomb : VfxWall
    {
        public static VfxWallHoneycomb Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallHoneycomb>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 16; i++)
            {
                float x = (i % 4) * 0.24f - 0.39f + (Mathf.Floor(i / 4f) % 2f) * 0.06f;
                float z = Mathf.Floor(i / 4f) * 0.23f - 0.35f;
                k.Column(x, z, 0.125f, 0.12f + k.R(i) * 0.33f, 0f, 0f, 0f, 1f + k.R(i + 16) * 0.9f);
            }
        }
    }
}
