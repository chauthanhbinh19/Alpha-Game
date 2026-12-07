using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HICBsServiceGuard : IHICBsService
{
    private readonly HICBsService _inner;
    private readonly ServiceGuard _guard;

    public HICBsServiceGuard(HICBsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HICBs> GetHICBByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hicbs.view.getHICBByIdAsync",
            Perm.Of(Module.HICBS, Action.VIEW),
            () => _inner.GetHICBByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHICBAsync(HICBCreateDTO dto)
    {
        return _guard.RunAsync(
            "hicbs.create.insertHICBAsync",
            Perm.Of(Module.HICBS, Action.CREATE),
            () => _inner.InsertHICBAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHICBAsync(HICBUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hicbs.update.updateHICBAsync",
            Perm.Of(Module.HICBS, Action.UPDATE),
            () => _inner.UpdateHICBAsync(dto),
            dto);
    }

}
