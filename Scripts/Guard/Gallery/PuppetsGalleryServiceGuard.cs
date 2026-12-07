using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PuppetsGalleryServiceGuard : IPuppetsGalleryService
{
    private readonly PuppetsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public PuppetsGalleryServiceGuard(PuppetsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Puppets>> GetPuppetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.view.getPuppetsCollectionAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.VIEW),
            () => _inner.GetPuppetsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetPuppetsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "puppets_gallery.view.getPuppetsCountAsync",
            Perm.Of(Module.PUPPETS_GALLERY, Action.VIEW),
            () => _inner.GetPuppetsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPuppetGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.create.insertPuppetGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.CREATE),
            () => _inner.InsertPuppetGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusPuppetGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updateStatusPuppetGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusPuppetGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPuppetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updateBatchStatusPuppetsGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusPuppetsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPuppetGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updateTempStarPuppetGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarPuppetGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPuppetGalleryAsync(string userId, string puppetId)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updateCurrentStarPuppetGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarPuppetGalleryAsync(userId, puppetId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPuppetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updateBatchCurrentStarPuppetsGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarPuppetsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchPuppetsGalleryAsync(string userId, List<Puppets> puppets)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.create.insertBatchPuppetsGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchPuppetsGalleryAsync(userId, puppets),
            null);
    }

    public Task<Puppets> GetPuppetCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.view.getPuppetCollectionByIdAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.VIEW),
            () => _inner.GetPuppetCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePuppetGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.update.updatePuppetGalleryPowerAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.UPDATE),
            () => _inner.UpdatePuppetGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Puppets> SumPowerPuppetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "puppets_gallery.view.sumPowerPuppetsGalleryAsync",
            userId,
            Perm.Of(Module.PUPPETS_GALLERY, Action.VIEW),
            () => _inner.SumPowerPuppetsGalleryAsync(userId),
            null);
    }

}
