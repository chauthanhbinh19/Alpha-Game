using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HIRNsServiceGuard : IHIRNsService
{
    private readonly HIRNsService _inner;
    private readonly ServiceGuard _guard;

    public HIRNsServiceGuard(HIRNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HIRNs> GetHIRNByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hirns.view.getHIRNByIdAsync",
            Perm.Of(Module.HIRNS, Action.VIEW),
            () => _inner.GetHIRNByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHIRNAsync(HIRNCreateDTO dto)
    {
        return _guard.RunAsync(
            "hirns.create.insertHIRNAsync",
            Perm.Of(Module.HIRNS, Action.CREATE),
            () => _inner.InsertHIRNAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHIRNAsync(HIRNUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hirns.update.updateHIRNAsync",
            Perm.Of(Module.HIRNS, Action.UPDATE),
            () => _inner.UpdateHIRNAsync(dto),
            dto);
    }

}
