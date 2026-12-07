using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserAchievementsServiceGuard : IUserAchievementsService
{
    private readonly UserAchievementsService _inner;
    private readonly ServiceGuard _guard;

    public UserAchievementsServiceGuard(UserAchievementsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Achievements>> GetUserAchievementsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_achievements.view.getUserAchievementsAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.VIEW),
            () => _inner.GetUserAchievementsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserAchievementsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_achievements.view.getUserAchievementsCountAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.VIEW),
            () => _inner.GetUserAchievementsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAchievementAsync(string userId, Achievements achievement)
    {
        return _guard.RunForUserAsync(
            "user_achievements.create.insertOrUpdateUserAchievementAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserAchievementAsync(userId, achievement),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAchievementsBatchAsync(string userId, List<Achievements> achievements)
    {
        return _guard.RunForUserAsync(
            "user_achievements.create.insertOrUpdateUserAchievementsBatchAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserAchievementsBatchAsync(userId, achievements),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementLevelAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_achievements.update.updateUserAchievementLevelAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.UPDATE),
            () => _inner.UpdateUserAchievementLevelAsync(userId, achievement, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementStarAsync(string userId, Achievements achievement)
    {
        return _guard.RunForUserAsync(
            "user_achievements.update.updateUserAchievementStarAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.UPDATE),
            () => _inner.UpdateUserAchievementStarAsync(userId, achievement),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementQuantityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_achievements.update.updateUserAchievementQuantityAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.UPDATE),
            () => _inner.UpdateUserAchievementQuantityAsync(userId, achievement, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementAffinityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_achievements.update.updateUserAchievementAffinityAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.UPDATE),
            () => _inner.UpdateUserAchievementAffinityAsync(userId, achievement, totalDeductions),
            null);
    }

    public Task<Achievements> GetUserAchievementByIdAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_achievements.view.getUserAchievementByIdAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.VIEW),
            () => _inner.GetUserAchievementByIdAsync(userId, id),
            null);
    }

    public Task<Achievements> SumPowerUserAchievementsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_achievements.view.sumPowerUserAchievementsAsync",
            userId,
            Perm.Of(Module.USER_ACHIEVEMENTS, Action.VIEW),
            () => _inner.SumPowerUserAchievementsAsync(userId),
            null);
    }

}
