# Hướng dẫn cho AI: tạo VFX mới

Dán file này cho AI, kèm `GridVfx.cs` và `GridVfxEffects.cs`, rồi mô tả hiệu ứng bạn muốn.

## Quy tắc
1. Tạo một class kế thừa `GridVfx` trong namespace `GameVfx`, mỗi class một file trùng tên.
2. Override `Build()`. Override `ImpactDelay` nếu trúng đòn không xảy ra ngay.
3. Không viết màu cứng. Màu lấy theo vai trò: Core, Primary, Secondary, Smoke.
4. Kích thước tính từ `Ctx.CellSize` (1 ô) hoặc `Ctx.Span` (cả vùng). Không dùng số tuyệt đối.
5. Khác biệt theo quy mô dùng `Ctx.Tier`: Single gọn nhẹ, Large thêm lớp.
6. Vị trí ô: `Ctx.System.CellToWorld(cell)`. Danh sách ô: `Ctx.Cells`.
7. Không tính sát thương trong VFX; gameplay làm trong `onImpact`.
8. Không sửa `GridVfx` trừ khi thiếu khối thật sự.

## Khối có sẵn
`Flash`, `Orb`, `Ring`, `Sparks`, `Smoke`, `Debris`, `Rise`, `Prefab`, `CellRipple`, `Glow`, `Shake`, `Emit(Layer)`, `KeepAlive`, `After`.

## Mẫu
```csharp
namespace GameVfx
{
    public class GridMeteor : GridVfx
    {
        protected override float ImpactDelay => 0.5f;

        protected override void Build()
        {
            var p = Ctx.Center;
            Ring(p, Ctx.Span, 0.5f, shrink: true);
            Flash(p, Ctx.Span * 1.2f, ImpactDelay);
            Debris(p, 20, Ctx.Span * 0.5f, ImpactDelay);
            CellRipple(0.05f, ImpactDelay);
            Shake(ImpactDelay);
        }
    }
}
```

Gọi: `VfxSystem.Instance.Play<GridMeteor>(cell, VfxThemeId.Meteor, range: 2);`
