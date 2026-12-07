using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HITNsServiceGuard : IHITNsService
{
    private readonly HITNsService _inner;
    private readonly ServiceGuard _guard;

    public HITNsServiceGuard(HITNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HITNs> GetHITNByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hitns.view.getHITNByIdAsync",
            Perm.Of(Module.HITNS, Action.VIEW),
            () => _inner.GetHITNByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHITNAsync(HITNCreateDTO dto)
    {
        return _guard.RunAsync(
            "hitns.create.insertHITNAsync",
            Perm.Of(Module.HITNS, Action.CREATE),
            () => _inner.InsertHITNAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHITNAsync(HITNUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hitns.update.updateHITNAsync",
            Perm.Of(Module.HITNS, Action.UPDATE),
            () => _inner.UpdateHITNAsync(dto),
            dto);
    }

}
