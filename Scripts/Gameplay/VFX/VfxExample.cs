// VfxExample.cs - cách gọi. Nhấn phím 1, 2, 3 khi đang Play.
// Dùng Input cũ: nếu project chỉ bật Input System mới thì đổi phần đọc phím.
using UnityEngine;
using GameVfx;

public class VfxExample : MonoBehaviour
{
    public VfxManager vfx;
    public Transform enemy;
    public ProjectileVfx arrow;   // gán prefab, speed, damage... trên Inspector
    public SlashVfx slash;
    public ExplosionVfx explosion;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            // Mũi tên từ người chơi đến giữa thân địch
            arrow.owner = gameObject;
            arrow.from = VfxLocation.On(transform, VfxAnchor.Center);
            arrow.to = VfxLocation.On(enemy, VfxAnchor.Center, follow: true);
            vfx.PlayProjectile(arrow);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            // Chém: tầm chém = 1.5 lần chiều cao người chơi
            slash.owner = gameObject;
            slash.origin = VfxLocation.On(transform, VfxAnchor.Center, follow: true);
            slash.forward = transform.forward;
            slash.radius = VfxSize.Fit(gameObject, SizeMeasure.Height, 1.5f);
            vfx.PlaySlash(slash);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            // Nổ dưới chân địch: bán kính theo size địch, giới hạn 1..8
            explosion.owner = gameObject;
            explosion.center = VfxLocation.On(enemy, VfxAnchor.Bottom);
            explosion.radius = VfxSize.Fit(enemy.gameObject, SizeMeasure.BoundingRadius, 2f, min: 1f, max: 8f);
            vfx.PlayExplosion(explosion).Finished += _ => Debug.Log("Nổ xong");
        }
    }
}
