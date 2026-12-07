using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MechaBeastsGalleryServiceGuard : IMechaBeastsGalleryService
{
    private readonly MechaBeastsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public MechaBeastsGalleryServiceGuard(MechaBeastsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<MechaBeasts>> GetMechaBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.view.getMechaBeastsCollectionAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetMechaBeastsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetMechaBeastsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "mecha_beasts_gallery.view.getMechaBeastsCountAsync",
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetMechaBeastsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMechaBeastGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.create.insertMechaBeastGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.CREATE),
            () => _inner.InsertMechaBeastGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusMechaBeastGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateStatusMechaBeastGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusMechaBeastGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMechaBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateBatchStatusMechaBeastsGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusMechaBeastsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMechaBeastGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateTempStarMechaBeastGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarMechaBeastGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMechaBeastGalleryAsync(string userId, string mechaBeastId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateCurrentStarMechaBeastGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarMechaBeastGalleryAsync(userId, mechaBeastId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMechaBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateBatchCurrentStarMechaBeastsGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarMechaBeastsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchMechaBeastsGalleryAsync(string userId, List<MechaBeasts> mechaBeasts)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.create.insertBatchMechaBeastsGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchMechaBeastsGalleryAsync(userId, mechaBeasts),
            null);
    }

    public Task<MechaBeasts> GetMechaBeastCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.view.getMechaBeastCollectionByIdAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetMechaBeastCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMechaBeastGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.update.updateMechaBeastGalleryPowerAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateMechaBeastGalleryPowerAsync(userId, id),
            null);
    }

    public Task<MechaBeasts> SumPowerMechaBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts_gallery.view.sumPowerMechaBeastsGalleryAsync",
            userId,
            Perm.Of(Module.MECHA_BEASTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerMechaBeastsGalleryAsync(userId),
            null);
    }

}
