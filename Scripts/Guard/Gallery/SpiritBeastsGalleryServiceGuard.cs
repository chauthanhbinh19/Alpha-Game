using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SpiritBeastsGalleryServiceGuard : ISpiritBeastsGalleryService
{
    private readonly SpiritBeastsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public SpiritBeastsGalleryServiceGuard(SpiritBeastsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<SpiritBeasts>> GetSpiritBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.view.getSpiritBeastsCollectionAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritBeastsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetSpiritBeastsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "spirit_beasts_gallery.view.getSpiritBeastsCountAsync",
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritBeastsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.create.insertSpiritBeastGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.CREATE),
            () => _inner.InsertSpiritBeastGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritBeastGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateStatusSpiritBeastGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusSpiritBeastGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateBatchStatusSpiritBeastsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusSpiritBeastsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSpiritBeastGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateTempStarSpiritBeastGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarSpiritBeastGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSpiritBeastGalleryAsync(string userId, string spiritBeastId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateCurrentStarSpiritBeastGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarSpiritBeastGalleryAsync(userId, spiritBeastId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSpiritBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateBatchCurrentStarSpiritBeastsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarSpiritBeastsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchSpiritBeastsGalleryAsync(string userId, List<SpiritBeasts> spiritBeasts)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.create.insertBatchSpiritBeastsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchSpiritBeastsGalleryAsync(userId, spiritBeasts),
            null);
    }

    public Task<SpiritBeasts> GetSpiritBeastCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.view.getSpiritBeastCollectionByIdAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritBeastCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.update.updateSpiritBeastGalleryPowerAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateSpiritBeastGalleryPowerAsync(userId, id),
            null);
    }

    public Task<SpiritBeasts> SumPowerSpiritBeastsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts_gallery.view.sumPowerSpiritBeastsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_BEASTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerSpiritBeastsGalleryAsync(userId),
            null);
    }

}
