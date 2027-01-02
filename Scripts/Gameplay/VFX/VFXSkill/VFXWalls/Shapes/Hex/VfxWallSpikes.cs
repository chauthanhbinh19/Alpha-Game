// Cụm tinh thể nhọn xoè ra từ tâm.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallSpikes : VfxWall
    {
        public static VfxWallSpikes Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallSpikes>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Column(0f, 0f, 0.14f, 0.95f + k.R(0) * 0.3f, 0.2f, 0f, 0f, 1.6f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + k.R(i) * 0.5f;
                float x = Mathf.Cos(a);
                float z = Mathf.Sin(a);
                k.Column(x * 0.18f, z * 0.18f, 0.075f + k.R(i + 5) * 0.035f, 0.35f + k.R(i + 10) * 0.4f, 0.14f, x * 0.18f, z * 0.18f, 1f + k.R(i + 20) * 0.9f);
                k.Shard(x * 0.28f, z * 0.28f, a + 0.5f, 0.15f, 0.2f + k.R(i + 30) * 0.15f, 0.07f, 0.2f);
            }
        }
    }
}
