using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AchievementsGalleryServiceGuard : IAchievementsGalleryService
{
    private readonly AchievementsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public AchievementsGalleryServiceGuard(AchievementsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Achievements>> GetAchievementsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.view.getAchievementsCollectionAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.VIEW),
            () => _inner.GetAchievementsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetAchievementsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "achievements_gallery.view.getAchievementsCountAsync",
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.VIEW),
            () => _inner.GetAchievementsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAchievementGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.create.insertAchievementGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertAchievementGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusAchievementGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateStatusAchievementGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusAchievementGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAchievementsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateBatchStatusAchievementsGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusAchievementsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAchievementGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateTempStarAchievementGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarAchievementGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAchievementGalleryAsync(string userId, string achievementId)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateCurrentStarAchievementGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarAchievementGalleryAsync(userId, achievementId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAchievementsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateBatchCurrentStarAchievementsGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarAchievementsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchAchievementsGalleryAsync(string userId, List<Achievements> achievements)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.create.insertBatchAchievementsGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchAchievementsGalleryAsync(userId, achievements),
            null);
    }

    public Task<Achievements> GetAchievementCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.view.getAchievementCollectionByIdAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.VIEW),
            () => _inner.GetAchievementCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAchievementGalleryPowerAsync(string userId, string id, Achievements AchievementFromDB)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.update.updateAchievementGalleryPowerAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateAchievementGalleryPowerAsync(userId, id, AchievementFromDB),
            null);
    }

    public Task<Achievements> SumPowerAchievementsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "achievements_gallery.view.sumPowerAchievementsGalleryAsync",
            userId,
            Perm.Of(Module.ACHIEVEMENTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerAchievementsGalleryAsync(userId),
            null);
    }

}
