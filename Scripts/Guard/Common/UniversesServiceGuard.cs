using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UniversesServiceGuard : IUniversesService
{
    private readonly UniversesService _inner;
    private readonly ServiceGuard _guard;

    public UniversesServiceGuard(UniversesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Universes> GetUniverseByIdAsync(string id)
    {
        return _guard.RunAsync(
            "universes.view.getUniverseByIdAsync",
            Perm.Of(Module.UNIVERSES, Action.VIEW),
            () => _inner.GetUniverseByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUniverseAsync(UniverseCreateDTO dto)
    {
        return _guard.RunAsync(
            "universes.create.insertUniverseAsync",
            Perm.Of(Module.UNIVERSES, Action.CREATE),
            () => _inner.InsertUniverseAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUniverseAsync(UniverseUpdateDTO dto)
    {
        return _guard.RunAsync(
            "universes.update.updateUniverseAsync",
            Perm.Of(Module.UNIVERSES, Action.UPDATE),
            () => _inner.UpdateUniverseAsync(dto),
            dto);
    }

}
