using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HICAsServiceGuard : IHICAsService
{
    private readonly HICAsService _inner;
    private readonly ServiceGuard _guard;

    public HICAsServiceGuard(HICAsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HICAs> GetHICAByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hicas.view.getHICAByIdAsync",
            Perm.Of(Module.HICAS, Action.VIEW),
            () => _inner.GetHICAByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHICAAsync(HICACreateDTO dto)
    {
        return _guard.RunAsync(
            "hicas.create.insertHICAAsync",
            Perm.Of(Module.HICAS, Action.CREATE),
            () => _inner.InsertHICAAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHICAAsync(HICAUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hicas.update.updateHICAAsync",
            Perm.Of(Module.HICAS, Action.UPDATE),
            () => _inner.UpdateHICAAsync(dto),
            dto);
    }

}
