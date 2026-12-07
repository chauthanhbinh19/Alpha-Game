using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CollaborationEquipmentsGalleryServiceGuard : ICollaborationEquipmentsGalleryService
{
    private readonly CollaborationEquipmentsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CollaborationEquipmentsGalleryServiceGuard(CollaborationEquipmentsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CollaborationEquipments>> GetCollaborationEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.view.getCollaborationEquipmentsCollectionAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCollaborationEquipmentsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "collaboration_equipments_gallery.view.getCollaborationEquipmentsCountAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCollaborationEquipmentGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.create.insertCollaborationEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertCollaborationEquipmentGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCollaborationEquipmentGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateStatusCollaborationEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCollaborationEquipmentGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCollaborationEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateBatchStatusCollaborationEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCollaborationEquipmentsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCollaborationEquipmentGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateTempStarCollaborationEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCollaborationEquipmentGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCollaborationEquipmentGalleryAsync(string userId, string collaborationEquipmentId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateCurrentStarCollaborationEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCollaborationEquipmentGalleryAsync(userId, collaborationEquipmentId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCollaborationEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateBatchCurrentStarCollaborationEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCollaborationEquipmentsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCollaborationEquipmentsGalleryAsync(string userId, List<CollaborationEquipments> collaborationEquipments)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.create.insertBatchCollaborationEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCollaborationEquipmentsGalleryAsync(userId, collaborationEquipments),
            null);
    }

    public Task<CollaborationEquipments> GetCollaborationEquipmentCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.view.getCollaborationEquipmentCollectionByIdAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetCollaborationEquipmentCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationEquipmentGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.update.updateCollaborationEquipmentGalleryPowerAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCollaborationEquipmentGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CollaborationEquipments> SumPowerCollaborationEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments_gallery.view.sumPowerCollaborationEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.COLLABORATION_EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCollaborationEquipmentsGalleryAsync(userId),
            null);
    }

}
