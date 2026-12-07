using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RunesGalleryServiceGuard : IRunesGalleryService
{
    private readonly RunesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public RunesGalleryServiceGuard(RunesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Runes>> GetRunesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.view.getRunesCollectionAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.VIEW),
            () => _inner.GetRunesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetRunesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "runes_gallery.view.getRunesCountAsync",
            Perm.Of(Module.RUNES_GALLERY, Action.VIEW),
            () => _inner.GetRunesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRuneGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.create.insertRuneGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.CREATE),
            () => _inner.InsertRuneGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusRuneGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateStatusRuneGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusRuneGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRunesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateBatchStatusRunesGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusRunesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRuneGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateTempStarRuneGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarRuneGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRuneGalleryAsync(string userId, string runeId)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateCurrentStarRuneGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarRuneGalleryAsync(userId, runeId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRunesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateBatchCurrentStarRunesGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarRunesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchRunesGalleryAsync(string userId, List<Runes> runes)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.create.insertBatchRunesGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchRunesGalleryAsync(userId, runes),
            null);
    }

    public Task<Runes> GetRuneCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.view.getRuneCollectionByIdAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.VIEW),
            () => _inner.GetRuneCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRuneGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.update.updateRuneGalleryPowerAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.UPDATE),
            () => _inner.UpdateRuneGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Runes> SumPowerRunesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "runes_gallery.view.sumPowerRunesGalleryAsync",
            userId,
            Perm.Of(Module.RUNES_GALLERY, Action.VIEW),
            () => _inner.SumPowerRunesGalleryAsync(userId),
            null);
    }

}
