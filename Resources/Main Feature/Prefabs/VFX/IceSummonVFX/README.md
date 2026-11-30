# Ice Summon VFX (Unity)

Hiệu ứng triệu hồi gai băng: tụ năng lượng → luồng sáng lao về phía trước → gai băng mọc dần từ nhỏ đến lớn,
mặt đất đóng băng nứt phát sáng, sương lạnh và bụi tuyết lấp lánh → gai tan biến từ gần ra xa.

## Dùng nhanh
1. Import `IceSummonVFX.unitypackage` (hoặc chép thư mục `Assets/IceSummonVFX` vào project).
2. Kéo `Assets/IceSummonVFX/Prefabs/IceSummon.prefab` vào scene và bấm **Play**.
   - Hiệu ứng chạy theo trục **+Z (mũi tên xanh dương)** của object. Xoay object để đổi hướng.
   - Mặc định lặp lại liên tục (`Loop`). Tắt `Loop` và bật `Destroy When Finished` để dùng như skill một lần.
3. Nếu prefab báo "missing script": vào menu **Tools > Ice Summon VFX > Recreate Prefab**.

## Gọi từ code
```csharp
public GameObject iceSummonPrefab;

void CastIce(Vector3 pos, Vector3 dir)
{
    var go = Instantiate(iceSummonPrefab, pos, Quaternion.LookRotation(dir));
    var fx = go.GetComponent<IceSummonVFX>();
    fx.loop = false;
    fx.destroyWhenFinished = true;   // playOnStart = true nên tự chạy
}
```
Có thể gọi `fx.Play()` / `fx.Stop()` và nghe sự kiện `fx.Finished`.

## Để giống video nhất
- **Bloom**: rất quan trọng cho vẻ phát sáng.
  - URP: Camera > Rendering > Post Processing = bật; tạo Global Volume, thêm Bloom (Threshold ~0.9, Intensity ~1.5–2.5).
    URP Asset bật **HDR**.
  - Built-in: cài package *Post Processing* (v2), thêm Post-process Layer lên camera + Post-process Volume có Bloom.
- Nền tối, ánh sáng môi trường xanh tím đậm (Camera Background ~ #121633), có thể thêm Fog cùng màu.

## Render pipeline
- Hỗ trợ **Built-in** và **URP** (Unity 2019.4 → Unity 6).
- HDRP: shader dạng unlit CG không chạy trên HDRP.

## Tuỳ chỉnh (Inspector)
- Shape: `Effect Length`, `Spike Rows`, `Min/Max Spike Height`, `Forward Tilt`, `Spread`, `Random Seed`.
- Timing: `Charge`, `Travel`, `Spike Grow`, `Hold`, `Dissolve Spread`, `Dissolve Time`, `Ground Fade`.
- Colors: màu băng, viền, vết nứt, glow, sương.
- Extras: đèn point light đi theo hiệu ứng, rung camera (mặc định tắt).

## Cấu trúc
- `Scripts/IceSummonVFX.cs`: tạo mesh pha lê procedural, particle system, ánh sáng và điều khiển timeline.
- `Resources/IceSummonVFX/`: shader (IceCrystal, IceGround, ParticleAdditive, ParticleAlpha) và texture.
- `Editor/IceSummonVFXMenu.cs`: menu Tools và nút Play/Stop trong Inspector.
