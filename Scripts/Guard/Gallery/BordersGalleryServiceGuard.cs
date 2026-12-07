using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BordersGalleryServiceGuard : IBordersGalleryService
{
    private readonly BordersGalleryService _inner;
    private readonly ServiceGuard _guard;

    public BordersGalleryServiceGuard(BordersGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Borders>> GetBordersCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.view.getBordersCollectionAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.VIEW),
            () => _inner.GetBordersCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetBordersCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "borders_gallery.view.getBordersCountAsync",
            Perm.Of(Module.BORDERS_GALLERY, Action.VIEW),
            () => _inner.GetBordersCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBorderGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.create.insertBorderGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.CREATE),
            () => _inner.InsertBorderGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusBorderGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateStatusBorderGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusBorderGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBordersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateBatchStatusBordersGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusBordersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBorderGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateTempStarBorderGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarBorderGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBorderGalleryAsync(string userId, string borderId)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateCurrentStarBorderGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarBorderGalleryAsync(userId, borderId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBordersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateBatchCurrentStarBordersGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarBordersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchBordersGalleryAsync(string userId, List<Borders> borders)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.create.insertBatchBordersGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchBordersGalleryAsync(userId, borders),
            null);
    }

    public Task<Borders> GetBorderCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.view.getBorderCollectionByIdAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.VIEW),
            () => _inner.GetBorderCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBorderGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.update.updateBorderGalleryPowerAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBorderGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Borders> SumPowerBordersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "borders_gallery.view.sumPowerBordersGalleryAsync",
            userId,
            Perm.Of(Module.BORDERS_GALLERY, Action.VIEW),
            () => _inner.SumPowerBordersGalleryAsync(userId),
            null);
    }

}
