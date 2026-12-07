using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HISNsServiceGuard : IHISNsService
{
    private readonly HISNsService _inner;
    private readonly ServiceGuard _guard;

    public HISNsServiceGuard(HISNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HISNs> GetHISNByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hisns.view.getHISNByIdAsync",
            Perm.Of(Module.HISNS, Action.VIEW),
            () => _inner.GetHISNByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHISNAsync(HISNCreateDTO dto)
    {
        return _guard.RunAsync(
            "hisns.create.insertHISNAsync",
            Perm.Of(Module.HISNS, Action.CREATE),
            () => _inner.InsertHISNAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHISNAsync(HISNUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hisns.update.updateHISNAsync",
            Perm.Of(Module.HISNS, Action.UPDATE),
            () => _inner.UpdateHISNAsync(dto),
            dto);
    }

}
