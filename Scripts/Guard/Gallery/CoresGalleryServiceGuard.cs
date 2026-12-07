using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CoresGalleryServiceGuard : ICoresGalleryService
{
    private readonly CoresGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CoresGalleryServiceGuard(CoresGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Cores>> GetCoresCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.view.getCoresCollectionAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.VIEW),
            () => _inner.GetCoresCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCoresCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "cores_gallery.view.getCoresCountAsync",
            Perm.Of(Module.CORES_GALLERY, Action.VIEW),
            () => _inner.GetCoresCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCoreGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.create.insertCoreGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.CREATE),
            () => _inner.InsertCoreGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCoreGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateStatusCoreGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCoreGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCoresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateBatchStatusCoresGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCoresGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCoreGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateTempStarCoreGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCoreGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCoreGalleryAsync(string userId, string coreId)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateCurrentStarCoreGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCoreGalleryAsync(userId, coreId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCoresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateBatchCurrentStarCoresGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCoresGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCoresGalleryAsync(string userId, List<Cores> cores)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.create.insertBatchCoresGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCoresGalleryAsync(userId, cores),
            null);
    }

    public Task<Cores> GetCoreCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.view.getCoreCollectionByIdAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.VIEW),
            () => _inner.GetCoreCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCoreGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.update.updateCoreGalleryPowerAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCoreGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Cores> SumPowerCoresGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "cores_gallery.view.sumPowerCoresGalleryAsync",
            userId,
            Perm.Of(Module.CORES_GALLERY, Action.VIEW),
            () => _inner.SumPowerCoresGalleryAsync(userId),
            null);
    }

}
