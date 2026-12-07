using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BuildingsGalleryServiceGuard : IBuildingsGalleryService
{
    private readonly BuildingsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public BuildingsGalleryServiceGuard(BuildingsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Buildings>> GetBuildingsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.view.getBuildingsCollectionAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.VIEW),
            () => _inner.GetBuildingsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetBuildingsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "buildings_gallery.view.getBuildingsCountAsync",
            Perm.Of(Module.BUILDINGS_GALLERY, Action.VIEW),
            () => _inner.GetBuildingsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBuildingGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.create.insertBuildingGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.CREATE),
            () => _inner.InsertBuildingGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusBuildingGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateStatusBuildingGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusBuildingGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBuildingsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateBatchStatusBuildingsGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusBuildingsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBuildingGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateTempStarBuildingGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarBuildingGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBuildingGalleryAsync(string userId, string buildingId)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateCurrentStarBuildingGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarBuildingGalleryAsync(userId, buildingId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBuildingsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateBatchCurrentStarBuildingsGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarBuildingsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchBuildingsGalleryAsync(string userId, List<Buildings> buildings)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.create.insertBatchBuildingsGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchBuildingsGalleryAsync(userId, buildings),
            null);
    }

    public Task<Buildings> GetBuildingCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.view.getBuildingCollectionByIdAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.VIEW),
            () => _inner.GetBuildingCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBuildingGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.update.updateBuildingGalleryPowerAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBuildingGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Buildings> SumPowerBuildingsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "buildings_gallery.view.sumPowerBuildingsGalleryAsync",
            userId,
            Perm.Of(Module.BUILDINGS_GALLERY, Action.VIEW),
            () => _inner.SumPowerBuildingsGalleryAsync(userId),
            null);
    }

}
