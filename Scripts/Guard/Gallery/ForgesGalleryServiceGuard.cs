using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ForgesGalleryServiceGuard : IForgesGalleryService
{
    private readonly ForgesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public ForgesGalleryServiceGuard(ForgesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Forges>> GetForgesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.view.getForgesCollectionAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.VIEW),
            () => _inner.GetForgesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetForgesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "forges_gallery.view.getForgesCountAsync",
            Perm.Of(Module.FORGES_GALLERY, Action.VIEW),
            () => _inner.GetForgesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertForgeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.create.insertForgeGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.CREATE),
            () => _inner.InsertForgeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusForgeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateStatusForgeGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusForgeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusForgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateBatchStatusForgesGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusForgesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarForgeGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateTempStarForgeGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarForgeGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarForgeGalleryAsync(string userId, string forgeId)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateCurrentStarForgeGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarForgeGalleryAsync(userId, forgeId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarForgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateBatchCurrentStarForgesGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarForgesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchForgesGalleryAsync(string userId, List<Forges> forges)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.create.insertBatchForgesGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchForgesGalleryAsync(userId, forges),
            null);
    }

    public Task<Forges> GetForgeCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.view.getForgeCollectionByIdAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.VIEW),
            () => _inner.GetForgeCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateForgeGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.update.updateForgeGalleryPowerAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateForgeGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Forges> SumPowerForgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "forges_gallery.view.sumPowerForgesGalleryAsync",
            userId,
            Perm.Of(Module.FORGES_GALLERY, Action.VIEW),
            () => _inner.SumPowerForgesGalleryAsync(userId),
            null);
    }

}
