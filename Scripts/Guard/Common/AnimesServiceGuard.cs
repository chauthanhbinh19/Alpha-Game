using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AnimesServiceGuard : IAnimesService
{
    private readonly AnimesService _inner;
    private readonly ServiceGuard _guard;

    public AnimesServiceGuard(AnimesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Animes> GetAnimeByIdAsync(string id)
    {
        return _guard.RunAsync(
            "animes.view.getAnimeByIdAsync",
            Perm.Of(Module.ANIMES, Action.VIEW),
            () => _inner.GetAnimeByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAnimeAsync(AnimeCreateDTO dto)
    {
        return _guard.RunAsync(
            "animes.create.insertAnimeAsync",
            Perm.Of(Module.ANIMES, Action.CREATE),
            () => _inner.InsertAnimeAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAnimeAsync(AnimeUpdateDTO dto)
    {
        return _guard.RunAsync(
            "animes.update.updateAnimeAsync",
            Perm.Of(Module.ANIMES, Action.UPDATE),
            () => _inner.UpdateAnimeAsync(dto),
            dto);
    }

}
