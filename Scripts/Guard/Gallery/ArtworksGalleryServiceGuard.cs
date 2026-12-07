using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArtworksGalleryServiceGuard : IArtworksGalleryService
{
    private readonly ArtworksGalleryService _inner;
    private readonly ServiceGuard _guard;

    public ArtworksGalleryServiceGuard(ArtworksGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Artworks>> GetArtworksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.view.getArtworksCollectionAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.VIEW),
            () => _inner.GetArtworksCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetArtworksCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "artworks_gallery.view.getArtworksCountAsync",
            Perm.Of(Module.ARTWORKS_GALLERY, Action.VIEW),
            () => _inner.GetArtworksCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArtworkGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.create.insertArtworkGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.CREATE),
            () => _inner.InsertArtworkGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtworkGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateStatusArtworkGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusArtworkGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtworksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateBatchStatusArtworksGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusArtworksGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArtworkGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateTempStarArtworkGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarArtworkGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArtworkGalleryAsync(string userId, string artworkId)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateCurrentStarArtworkGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarArtworkGalleryAsync(userId, artworkId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArtworksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateBatchCurrentStarArtworksGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarArtworksGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchArtworksGalleryAsync(string userId, List<Artworks> artworks)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.create.insertBatchArtworksGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchArtworksGalleryAsync(userId, artworks),
            null);
    }

    public Task<Artworks> GetArtworkCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.view.getArtworkCollectionByIdAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.VIEW),
            () => _inner.GetArtworkCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArtworkGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.update.updateArtworkGalleryPowerAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateArtworkGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Artworks> SumPowerArtworksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artworks_gallery.view.sumPowerArtworksGalleryAsync",
            userId,
            Perm.Of(Module.ARTWORKS_GALLERY, Action.VIEW),
            () => _inner.SumPowerArtworksGalleryAsync(userId),
            null);
    }

}
