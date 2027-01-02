// Pháo đài: thân thấp, bốn tháp góc.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallFort : VfxWall
    {
        public static VfxWallFort Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallFort>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.28f, 0f, 0.34f, 0.28f, 0.34f, 0.08f, 0f, 0f, 0f);
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.34f : 0.34f;
                float z = i < 2 ? -0.34f : 0.34f;
                k.Column(x, z, 0.14f, 0.82f, 0f, 0f, 0f, 1.4f);
                k.Stone(x, 0.88f, z, 0.16f, 0.06f, 0.16f, 0.3f, 0f, 45f, 0.2f);
                k.Stone(x * 0.9f, 0.6f, 0f, i < 2 ? 0.07f : 0.07f, 0.07f, 0.11f, 0.3f, 0.2f, 0f, 1.2f);
            }
        }
    }
}
