using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HIHNsServiceGuard : IHIHNsService
{
    private readonly HIHNsService _inner;
    private readonly ServiceGuard _guard;

    public HIHNsServiceGuard(HIHNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HIHNs> GetHIHNByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hihns.view.getHIHNByIdAsync",
            Perm.Of(Module.HIHNS, Action.VIEW),
            () => _inner.GetHIHNByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHIHNAsync(HIHNCreateDTO dto)
    {
        return _guard.RunAsync(
            "hihns.create.insertHIHNAsync",
            Perm.Of(Module.HIHNS, Action.CREATE),
            () => _inner.InsertHIHNAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHIHNAsync(HIHNUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hihns.update.updateHIHNAsync",
            Perm.Of(Module.HIHNS, Action.UPDATE),
            () => _inner.UpdateHIHNAsync(dto),
            dto);
    }

}
