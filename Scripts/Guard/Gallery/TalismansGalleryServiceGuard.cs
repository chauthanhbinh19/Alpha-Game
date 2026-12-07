using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TalismansGalleryServiceGuard : ITalismansGalleryService
{
    private readonly TalismansGalleryService _inner;
    private readonly ServiceGuard _guard;

    public TalismansGalleryServiceGuard(TalismansGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Talismans>> GetTalismansCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.view.getTalismansCollectionAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.VIEW),
            () => _inner.GetTalismansCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetTalismansCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "talismans_gallery.view.getTalismansCountAsync",
            Perm.Of(Module.TALISMANS_GALLERY, Action.VIEW),
            () => _inner.GetTalismansCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTalismanGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.create.insertTalismanGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.CREATE),
            () => _inner.InsertTalismanGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusTalismanGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateStatusTalismanGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusTalismanGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTalismansGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateBatchStatusTalismansGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusTalismansGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTalismanGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateTempStarTalismanGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarTalismanGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTalismanGalleryAsync(string userId, string talismanId)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateCurrentStarTalismanGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarTalismanGalleryAsync(userId, talismanId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTalismansGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateBatchCurrentStarTalismansGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarTalismansGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchTalismansGalleryAsync(string userId, List<Talismans> talismans)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.create.insertBatchTalismansGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchTalismansGalleryAsync(userId, talismans),
            null);
    }

    public Task<Talismans> GetTalismanCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.view.getTalismanCollectionByIdAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.VIEW),
            () => _inner.GetTalismanCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTalismanGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.update.updateTalismanGalleryPowerAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTalismanGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Talismans> SumPowerTalismansGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "talismans_gallery.view.sumPowerTalismansGalleryAsync",
            userId,
            Perm.Of(Module.TALISMANS_GALLERY, Action.VIEW),
            () => _inner.SumPowerTalismansGalleryAsync(userId),
            null);
    }

}
