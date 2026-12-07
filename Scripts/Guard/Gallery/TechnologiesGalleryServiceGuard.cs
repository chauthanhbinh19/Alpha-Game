using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TechnologiesGalleryServiceGuard : ITechnologiesGalleryService
{
    private readonly TechnologiesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public TechnologiesGalleryServiceGuard(TechnologiesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Technologies>> GetTechnologiesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.view.getTechnologiesCollectionAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.VIEW),
            () => _inner.GetTechnologiesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetTechnologiesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "technologies_gallery.view.getTechnologiesCountAsync",
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.VIEW),
            () => _inner.GetTechnologiesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTechnologyGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.create.insertTechnologyGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.CREATE),
            () => _inner.InsertTechnologyGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusTechnologyGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateStatusTechnologyGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusTechnologyGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTechnologiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateBatchStatusTechnologiesGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusTechnologiesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTechnologyGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateTempStarTechnologyGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarTechnologyGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTechnologyGalleryAsync(string userId, string technologyId)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateCurrentStarTechnologyGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarTechnologyGalleryAsync(userId, technologyId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTechnologiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateBatchCurrentStarTechnologiesGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarTechnologiesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchTechnologiesGalleryAsync(string userId, List<Technologies> technologies)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.create.insertBatchTechnologiesGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchTechnologiesGalleryAsync(userId, technologies),
            null);
    }

    public Task<Technologies> GetTechnologyCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.view.getTechnologyCollectionByIdAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.VIEW),
            () => _inner.GetTechnologyCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTechnologyGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.update.updateTechnologyGalleryPowerAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTechnologyGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Technologies> SumPowerTechnologiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "technologies_gallery.view.sumPowerTechnologiesGalleryAsync",
            userId,
            Perm.Of(Module.TECHNOLOGIES_GALLERY, Action.VIEW),
            () => _inner.SumPowerTechnologiesGalleryAsync(userId),
            null);
    }

}
