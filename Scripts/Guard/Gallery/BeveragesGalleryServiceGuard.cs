using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BeveragesGalleryServiceGuard : IBeveragesGalleryService
{
    private readonly BeveragesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public BeveragesGalleryServiceGuard(BeveragesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Beverages>> GetBeveragesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.view.getBeveragesCollectionAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.VIEW),
            () => _inner.GetBeveragesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetBeveragesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "beverages_gallery.view.getBeveragesCountAsync",
            Perm.Of(Module.BEVERAGES_GALLERY, Action.VIEW),
            () => _inner.GetBeveragesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBeverageGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.create.insertBeverageGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.CREATE),
            () => _inner.InsertBeverageGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusBeverageGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateStatusBeverageGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusBeverageGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBeveragesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateBatchStatusBeveragesGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusBeveragesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBeverageGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateTempStarBeverageGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarBeverageGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBeverageGalleryAsync(string userId, string beverageId)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateCurrentStarBeverageGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarBeverageGalleryAsync(userId, beverageId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBeveragesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateBatchCurrentStarBeveragesGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarBeveragesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchBeveragesGalleryAsync(string userId, List<Beverages> beverages)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.create.insertBatchBeveragesGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchBeveragesGalleryAsync(userId, beverages),
            null);
    }

    public Task<Beverages> GetBeverageCollectionByIdAsync(string userId, string beverageId)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.view.getBeverageCollectionByIdAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.VIEW),
            () => _inner.GetBeverageCollectionByIdAsync(userId, beverageId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBeverageGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.update.updateBeverageGalleryPowerAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBeverageGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Beverages> SumPowerBeveragesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "beverages_gallery.view.sumPowerBeveragesGalleryAsync",
            userId,
            Perm.Of(Module.BEVERAGES_GALLERY, Action.VIEW),
            () => _inner.SumPowerBeveragesGalleryAsync(userId),
            null);
    }

}
