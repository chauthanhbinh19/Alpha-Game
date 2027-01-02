// Bụi gai cong.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallThorns : VfxWall
    {
        public static VfxWallThorns Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallThorns>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 22; i++)
            {
                float a = i * 2.4f;
                float r = 0.05f + k.R(i) * 0.24f;
                k.Shard(Mathf.Cos(a) * r, Mathf.Sin(a) * r, a, 0.14f + k.R(i + 30) * 0.18f, 0.25f + (0.3f - r) * 2f * k.R(i + 60), 0.065f, 1f + k.R(i + 90) * 0.9f);
            }
        }
    }
}
