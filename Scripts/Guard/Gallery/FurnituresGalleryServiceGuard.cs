using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FurnituresGalleryServiceGuard : IFurnituresGalleryService
{
    private readonly FurnituresGalleryService _inner;
    private readonly ServiceGuard _guard;

    public FurnituresGalleryServiceGuard(FurnituresGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Furnitures>> GetFurnituresCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.view.getFurnituresCollectionAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.VIEW),
            () => _inner.GetFurnituresCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetFurnituresCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "furnitures_gallery.view.getFurnituresCountAsync",
            Perm.Of(Module.FURNITURES_GALLERY, Action.VIEW),
            () => _inner.GetFurnituresCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFurnitureGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.create.insertFurnitureGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.CREATE),
            () => _inner.InsertFurnitureGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusFurnitureGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateStatusFurnitureGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusFurnitureGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFurnituresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateBatchStatusFurnituresGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusFurnituresGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFurnitureGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateTempStarFurnitureGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarFurnitureGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFurnitureGalleryAsync(string userId, string furnitureId)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateCurrentStarFurnitureGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarFurnitureGalleryAsync(userId, furnitureId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFurnituresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateBatchCurrentStarFurnituresGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarFurnituresGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchFurnituresGalleryAsync(string userId, List<Furnitures> furnitures)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.create.insertBatchFurnituresGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchFurnituresGalleryAsync(userId, furnitures),
            null);
    }

    public Task<Furnitures> GetFurnitureCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.view.getFurnitureCollectionByIdAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.VIEW),
            () => _inner.GetFurnitureCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.update.updateFurnitureGalleryPowerAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateFurnitureGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Furnitures> SumPowerFurnituresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "furnitures_gallery.view.sumPowerFurnituresGalleryAsync",
            userId,
            Perm.Of(Module.FURNITURES_GALLERY, Action.VIEW),
            () => _inner.SumPowerFurnituresGalleryAsync(userId),
            null);
    }

}
