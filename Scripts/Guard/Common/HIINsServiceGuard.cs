using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class HIINsServiceGuard : IHIINsService
{
    private readonly HIINsService _inner;
    private readonly ServiceGuard _guard;

    public HIINsServiceGuard(HIINsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<HIINs> GetHIINByIdAsync(string id)
    {
        return _guard.RunAsync(
            "hiins.view.getHIINByIdAsync",
            Perm.Of(Module.HIINS, Action.VIEW),
            () => _inner.GetHIINByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertHIINAsync(HIINCreateDTO dto)
    {
        return _guard.RunAsync(
            "hiins.create.insertHIINAsync",
            Perm.Of(Module.HIINS, Action.CREATE),
            () => _inner.InsertHIINAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateHIINAsync(HIINUpdateDTO dto)
    {
        return _guard.RunAsync(
            "hiins.update.updateHIINAsync",
            Perm.Of(Module.HIINS, Action.UPDATE),
            () => _inner.UpdateHIINAsync(dto),
            dto);
    }

}
