using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FoodsGalleryServiceGuard : IFoodsGalleryService
{
    private readonly FoodsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public FoodsGalleryServiceGuard(FoodsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Foods>> GetFoodsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.view.getFoodsCollectionAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.VIEW),
            () => _inner.GetFoodsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetFoodsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "foods_gallery.view.getFoodsCountAsync",
            Perm.Of(Module.FOODS_GALLERY, Action.VIEW),
            () => _inner.GetFoodsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFoodGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.create.insertFoodGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.CREATE),
            () => _inner.InsertFoodGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusFoodGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateStatusFoodGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusFoodGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFoodsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateBatchStatusFoodsGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusFoodsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFoodGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateTempStarFoodGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarFoodGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFoodGalleryAsync(string userId, string foodId)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateCurrentStarFoodGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarFoodGalleryAsync(userId, foodId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFoodsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateBatchCurrentStarFoodsGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarFoodsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchFoodsGalleryAsync(string userId, List<Foods> foods)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.create.insertBatchFoodsGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchFoodsGalleryAsync(userId, foods),
            null);
    }

    public Task<Foods> GetFoodCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.view.getFoodCollectionByIdAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.VIEW),
            () => _inner.GetFoodCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFoodGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.update.updateFoodGalleryPowerAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.UPDATE),
            () => _inner.UpdateFoodGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Foods> SumPowerFoodsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "foods_gallery.view.sumPowerFoodsGalleryAsync",
            userId,
            Perm.Of(Module.FOODS_GALLERY, Action.VIEW),
            () => _inner.SumPowerFoodsGalleryAsync(userId),
            null);
    }

}
