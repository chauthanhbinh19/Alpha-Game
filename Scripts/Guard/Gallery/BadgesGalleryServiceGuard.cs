using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BadgesGalleryServiceGuard : IBadgesGalleryService
{
    private readonly BadgesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public BadgesGalleryServiceGuard(BadgesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Badges>> GetBadgesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.view.getBadgesCollectionAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.VIEW),
            () => _inner.GetBadgesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetBadgesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "badges_gallery.view.getBadgesCountAsync",
            Perm.Of(Module.BADGES_GALLERY, Action.VIEW),
            () => _inner.GetBadgesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBadgeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.create.insertBadgeGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.CREATE),
            () => _inner.InsertBadgeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusBadgeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateStatusBadgeGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusBadgeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBadgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateBatchStatusBadgesGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusBadgesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBadgeGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateTempStarBadgeGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarBadgeGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBadgeGalleryAsync(string userId, string badgeId)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateCurrentStarBadgeGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarBadgeGalleryAsync(userId, badgeId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBadgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateBatchCurrentStarBadgesGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarBadgesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchBadgesGalleryAsync(string userId, List<Badges> badges)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.create.insertBatchBadgesGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchBadgesGalleryAsync(userId, badges),
            null);
    }

    public Task<Badges> GetBadgeCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.view.getBadgeCollectionByIdAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.VIEW),
            () => _inner.GetBadgeCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBadgeGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.update.updateBadgeGalleryPowerAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBadgeGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Badges> SumPowerBadgesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "badges_gallery.view.sumPowerBadgesGalleryAsync",
            userId,
            Perm.Of(Module.BADGES_GALLERY, Action.VIEW),
            () => _inner.SumPowerBadgesGalleryAsync(userId),
            null);
    }

}
