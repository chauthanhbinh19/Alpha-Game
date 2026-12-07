using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HIDCsServiceGuard : IHIDCsService
{
    private readonly HIDCsService _inner;
    private readonly ServiceGuard _guard;

    public HIDCsServiceGuard(HIDCsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HIDCs> GetHIDCByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hidcs.view.getHIDCByIdAsync",
            Perm.Of(Module.HIDCS, Action.VIEW),
            () => _inner.GetHIDCByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHIDCAsync(HIDCCreateDTO dto)
    {
        return _guard.RunAsync(
            "hidcs.create.insertHIDCAsync",
            Perm.Of(Module.HIDCS, Action.CREATE),
            () => _inner.InsertHIDCAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHIDCAsync(HIDCUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hidcs.update.updateHIDCAsync",
            Perm.Of(Module.HIDCS, Action.UPDATE),
            () => _inner.UpdateHIDCAsync(dto),
            dto);
    }

}
