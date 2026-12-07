using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TitlesGalleryServiceGuard : ITitlesGalleryService
{
    private readonly TitlesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public TitlesGalleryServiceGuard(TitlesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Titles>> GetTitlesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.view.getTitlesCollectionAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.VIEW),
            () => _inner.GetTitlesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetTitlesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "titles_gallery.view.getTitlesCountAsync",
            Perm.Of(Module.TITLES_GALLERY, Action.VIEW),
            () => _inner.GetTitlesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTitleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.create.insertTitleGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.CREATE),
            () => _inner.InsertTitleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusTitleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateStatusTitleGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusTitleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTitlesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateBatchStatusTitlesGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusTitlesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTitleGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateTempStarTitleGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarTitleGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTitleGalleryAsync(string userId, string titleId)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateCurrentStarTitleGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarTitleGalleryAsync(userId, titleId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTitlesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateBatchCurrentStarTitlesGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarTitlesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchTitlesGalleryAsync(string userId, List<Titles> titles)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.create.insertBatchTitlesGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchTitlesGalleryAsync(userId, titles),
            null);
    }

    public Task<Titles> GetTitleCollectionByIdAsync(string userId, string titleId)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.view.getTitleCollectionByIdAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.VIEW),
            () => _inner.GetTitleCollectionByIdAsync(userId, titleId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTitleGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.update.updateTitleGalleryPowerAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTitleGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Titles> SumPowerTitlesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "titles_gallery.view.sumPowerTitlesGalleryAsync",
            userId,
            Perm.Of(Module.TITLES_GALLERY, Action.VIEW),
            () => _inner.SumPowerTitlesGalleryAsync(userId),
            null);
    }

}
