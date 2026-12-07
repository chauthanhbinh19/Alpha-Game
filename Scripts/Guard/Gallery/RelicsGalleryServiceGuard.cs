using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RelicsGalleryServiceGuard : IRelicsGalleryService
{
    private readonly RelicsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public RelicsGalleryServiceGuard(RelicsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Relics>> GetRelicsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.view.getRelicsCollectionAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.VIEW),
            () => _inner.GetRelicsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetRelicsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "relics_gallery.view.getRelicsCountAsync",
            Perm.Of(Module.RELICS_GALLERY, Action.VIEW),
            () => _inner.GetRelicsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRelicGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.create.insertRelicGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.CREATE),
            () => _inner.InsertRelicGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusRelicGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateStatusRelicGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusRelicGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRelicsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateBatchStatusRelicsGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusRelicsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRelicGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateTempStarRelicGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarRelicGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRelicGalleryAsync(string userId, string relicId)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateCurrentStarRelicGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarRelicGalleryAsync(userId, relicId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRelicsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateBatchCurrentStarRelicsGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarRelicsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchRelicsGalleryAsync(string userId, List<Relics> relics)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.create.insertBatchRelicsGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchRelicsGalleryAsync(userId, relics),
            null);
    }

    public Task<Relics> GetRelicCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.view.getRelicCollectionByIdAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.VIEW),
            () => _inner.GetRelicCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRelicGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.update.updateRelicGalleryPowerAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.UPDATE),
            () => _inner.UpdateRelicGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Relics> SumPowerRelicsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "relics_gallery.view.sumPowerRelicsGalleryAsync",
            userId,
            Perm.Of(Module.RELICS_GALLERY, Action.VIEW),
            () => _inner.SumPowerRelicsGalleryAsync(userId),
            null);
    }

}
