using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HIENsServiceGuard : IHIENsService
{
    private readonly HIENsService _inner;
    private readonly ServiceGuard _guard;

    public HIENsServiceGuard(HIENsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HIENs> GetHIENByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hiens.view.getHIENByIdAsync",
            Perm.Of(Module.HIENS, Action.VIEW),
            () => _inner.GetHIENByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHIENAsync(HIENCreateDTO dto)
    {
        return _guard.RunAsync(
            "hiens.create.insertHIENAsync",
            Perm.Of(Module.HIENS, Action.CREATE),
            () => _inner.InsertHIENAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHIENAsync(HIENUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hiens.update.updateHIENAsync",
            Perm.Of(Module.HIENS, Action.UPDATE),
            () => _inner.UpdateHIENAsync(dto),
            dto);
    }

}
