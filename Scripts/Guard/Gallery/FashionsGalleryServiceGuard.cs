using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FashionsGalleryServiceGuard : IFashionsGalleryService
{
    private readonly FashionsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public FashionsGalleryServiceGuard(FashionsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Fashions>> GetFashionsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.view.getFashionsCollectionAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.VIEW),
            () => _inner.GetFashionsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetFashionsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "fashions_gallery.view.getFashionsCountAsync",
            Perm.Of(Module.FASHIONS_GALLERY, Action.VIEW),
            () => _inner.GetFashionsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFashionGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.create.insertFashionGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.CREATE),
            () => _inner.InsertFashionGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusFashionGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateStatusFashionGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusFashionGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFashionsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateBatchStatusFashionsGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusFashionsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFashionGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateTempStarFashionGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarFashionGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFashionGalleryAsync(string userId, string fashionId)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateCurrentStarFashionGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarFashionGalleryAsync(userId, fashionId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFashionsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateBatchCurrentStarFashionsGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarFashionsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchFashionsGalleryAsync(string userId, List<Fashions> fashions)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.create.insertBatchFashionsGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchFashionsGalleryAsync(userId, fashions),
            null);
    }

    public Task<Fashions> GetFashionCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.view.getFashionCollectionByIdAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.VIEW),
            () => _inner.GetFashionCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFashionGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.update.updateFashionGalleryPowerAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateFashionGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Fashions> SumPowerFashionsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "fashions_gallery.view.sumPowerFashionsGalleryAsync",
            userId,
            Perm.Of(Module.FASHIONS_GALLERY, Action.VIEW),
            () => _inner.SumPowerFashionsGalleryAsync(userId),
            null);
    }

}
