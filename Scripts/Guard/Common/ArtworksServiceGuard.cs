using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArtworksServiceGuard : IArtworksService
{
    private readonly ArtworksService _inner;
    private readonly ServiceGuard _guard;

    public ArtworksServiceGuard(ArtworksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueArtworksTypesAsync()
    {
        return _guard.RunAsync(
            "artworks.view.getUniqueArtworksTypesAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetUniqueArtworksTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueArtworksIdAsync()
    {
        return _guard.RunAsync(
            "artworks.view.getUniqueArtworksIdAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetUniqueArtworksIdAsync(),
            null);
    }

    public Task<List<Artworks>> GetArtworksAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Artworks>> GetArtworksSimpleAsync()
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksSimpleAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksSimpleAsync(),
            null);
    }

    public Task<List<Artworks>> GetArtworksWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksWithoutLimitAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksWithoutLimitAsync(),
            null);
    }

    public Task<int> GetArtworksCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksCountAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArtworkAsync(ArtworkCreateDTO dto)
    {
        return _guard.RunAsync(
            "artworks.create.insertArtworkAsync",
            Perm.Of(Module.ARTWORKS, Action.CREATE),
            () => _inner.InsertArtworkAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArtworkAsync(ArtworkUpdateDTO dto)
    {
        return _guard.RunAsync(
            "artworks.update.updateArtworkAsync",
            Perm.Of(Module.ARTWORKS, Action.UPDATE),
            () => _inner.UpdateArtworkAsync(dto),
            dto);
    }

    public Task<bool> IsArtworkDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "artworks.view.isArtworkDeletedOrInactiveAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.IsArtworkDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Artworks>> GetArtworksWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksWithPriceAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetArtworksWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "artworks.view.getArtworksWithPriceCountAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworksWithPriceCountAsync(type),
            null);
    }

    public Task<Artworks> GetArtworkByIdAsync(string id)
    {
        return _guard.RunAsync(
            "artworks.view.getArtworkByIdAsync",
            Perm.Of(Module.ARTWORKS, Action.VIEW),
            () => _inner.GetArtworkByIdAsync(id),
            null);
    }

    public Task<Artworks> SumPowerArtworksPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artworks.view.sumPowerArtworksPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerArtworksPercentAsync(userId),
            null);
    }

}
