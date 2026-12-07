using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBadgesServiceGuard : IUserBadgesService
{
    private readonly UserBadgesService _inner;
    private readonly ServiceGuard _guard;

    public UserBadgesServiceGuard(UserBadgesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Badges>> GetUserBadgesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_badges.view.getUserBadgesAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.VIEW),
            () => _inner.GetUserBadgesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserBadgesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_badges.view.getUserBadgesCountAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.VIEW),
            () => _inner.GetUserBadgesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBadgeAsync(string userId, Badges badge)
    {
        return _guard.RunForUserAsync(
            "user_badges.create.insertOrUpdateUserBadgeAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserBadgeAsync(userId, badge),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBadgesBatchAsync(string userId, List<Badges> badges)
    {
        return _guard.RunForUserAsync(
            "user_badges.create.insertOrUpdateUserBadgesBatchAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserBadgesBatchAsync(userId, badges),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeLevelAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_badges.update.updateUserBadgeLevelAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.UPDATE),
            () => _inner.UpdateUserBadgeLevelAsync(userId, badge, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeStarAsync(string userId, Badges badge)
    {
        return _guard.RunForUserAsync(
            "user_badges.update.updateUserBadgeStarAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.UPDATE),
            () => _inner.UpdateUserBadgeStarAsync(userId, badge),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeQuantityAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_badges.update.updateUserBadgeQuantityAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.UPDATE),
            () => _inner.UpdateUserBadgeQuantityAsync(userId, badge, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeAffinityAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_badges.update.updateUserBadgeAffinityAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.UPDATE),
            () => _inner.UpdateUserBadgeAffinityAsync(userId, badge, totalDeductions),
            null);
    }

    public Task<Badges> GetUserBadgeByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_badges.view.getUserBadgeByIdAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.VIEW),
            () => _inner.GetUserBadgeByIdAsync(userId, Id),
            null);
    }

    public Task<Badges> SumPowerUserBadgesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_badges.view.sumPowerUserBadgesAsync",
            userId,
            Perm.Of(Module.USER_BADGES, Action.VIEW),
            () => _inner.SumPowerUserBadgesAsync(userId),
            null);
    }

}
