using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EquipmentsGalleryServiceGuard : IEquipmentsGalleryService
{
    private readonly EquipmentsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public EquipmentsGalleryServiceGuard(EquipmentsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Equipments>> GetEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.view.getEquipmentsCollectionAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetEquipmentsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetEquipmentsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "equipments_gallery.view.getEquipmentsCountAsync",
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetEquipmentsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertEquipmentGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.create.insertEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertEquipmentGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusEquipmentGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateStatusEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusEquipmentGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateBatchStatusEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusEquipmentsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarEquipmentGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateTempStarEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarEquipmentGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarEquipmentGalleryAsync(string userId, string equipmentId)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateCurrentStarEquipmentGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarEquipmentGalleryAsync(userId, equipmentId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateBatchCurrentStarEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarEquipmentsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchEquipmentsGalleryAsync(string userId, List<Equipments> equipments)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.create.insertBatchEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchEquipmentsGalleryAsync(userId, equipments),
            null);
    }

    public Task<Equipments> GetEquipmentCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.view.getEquipmentCollectionByIdAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.GetEquipmentCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.update.updateEquipmentGalleryPowerAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateEquipmentGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Equipments> SumPowerEquipmentsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "equipments_gallery.view.sumPowerEquipmentsGalleryAsync",
            userId,
            Perm.Of(Module.EQUIPMENTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerEquipmentsGalleryAsync(userId),
            null);
    }

}
