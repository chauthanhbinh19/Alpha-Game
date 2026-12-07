using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CollaborationsGalleryServiceGuard : ICollaborationsGalleryService
{
    private readonly CollaborationsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CollaborationsGalleryServiceGuard(CollaborationsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Collaborations>> GetCollaborationsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.view.getCollaborationsCollectionAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCollaborationsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "collaborations_gallery.view.getCollaborationsCountAsync",
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCollaborationGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.create.insertCollaborationGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.CREATE),
            () => _inner.InsertCollaborationGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCollaborationGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateStatusCollaborationGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCollaborationGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCollaborationsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateBatchStatusCollaborationsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCollaborationsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCollaborationGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateTempStarCollaborationGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCollaborationGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCollaborationGalleryAsync(string userId, string collaborationId)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateCurrentStarCollaborationGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCollaborationGalleryAsync(userId, collaborationId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCollaborationsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateBatchCurrentStarCollaborationsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCollaborationsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCollaborationsGalleryAsync(string userId, List<Collaborations> collaborations)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.create.insertBatchCollaborationsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCollaborationsGalleryAsync(userId, collaborations),
            null);
    }

    public Task<Collaborations> GetCollaborationCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.view.getCollaborationCollectionByIdAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.update.updateCollaborationGalleryPowerAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCollaborationGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Collaborations> SumPowerCollaborationsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaborations_gallery.view.sumPowerCollaborationsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATIONS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCollaborationsGalleryAsync(userId),
            null);
    }

}
