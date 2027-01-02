// Móng vuốt khum vào giữa.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallClaws : VfxWall
    {
        public static VfxWallClaws Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallClaws>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2f / 7f;
                k.Shard(Mathf.Cos(a) * 0.4f, Mathf.Sin(a) * 0.4f, a + Mathf.PI, 0.3f, 0.75f + k.R(i) * 0.35f, 0.085f, 1f + k.R(i + 7) * 0.9f);
            }
            k.Stone(0f, 0.18f, 0f, 0.15f, 0.18f, 0.15f, 0.5f, 0.3f, 0f, 1.9f);
        }
    }
}
