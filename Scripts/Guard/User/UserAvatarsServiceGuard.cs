using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserAvatarsServiceGuard : IUserAvatarsService
{
    private readonly UserAvatarsService _inner;
    private readonly ServiceGuard _guard;

    public UserAvatarsServiceGuard(UserAvatarsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Avatars>> GetUserAvatarsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_avatars.view.getUserAvatarsAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.VIEW),
            () => _inner.GetUserAvatarsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserAvatarsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_avatars.view.getUserAvatarsCountAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.VIEW),
            () => _inner.GetUserAvatarsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserAvatarByIdAsync(string avatarId, string userId)
    {
        return _guard.RunForUserAsync(
            "user_avatars.create.insertUserAvatarByIdAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.CREATE),
            () => _inner.InsertUserAvatarByIdAsync(avatarId, userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAvatarAsync(string userId, Avatars avatar)
    {
        return _guard.RunForUserAsync(
            "user_avatars.create.insertOrUpdateUserAvatarAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.CREATE),
            () => _inner.InsertOrUpdateUserAvatarAsync(userId, avatar),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAvatarsBatchAsync(string userId, List<Avatars> avatars)
    {
        return _guard.RunForUserAsync(
            "user_avatars.create.insertOrUpdateUserAvatarsBatchAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.CREATE),
            () => _inner.InsertOrUpdateUserAvatarsBatchAsync(userId, avatars),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarLevelAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_avatars.update.updateUserAvatarLevelAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.UPDATE),
            () => _inner.UpdateUserAvatarLevelAsync(userId, avatar, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarStarAsync(string userId, Avatars avatar)
    {
        return _guard.RunForUserAsync(
            "user_avatars.update.updateUserAvatarStarAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.UPDATE),
            () => _inner.UpdateUserAvatarStarAsync(userId, avatar),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarQuantityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_avatars.update.updateUserAvatarQuantityAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.UPDATE),
            () => _inner.UpdateUserAvatarQuantityAsync(userId, avatar, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarAffinityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_avatars.update.updateUserAvatarAffinityAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.UPDATE),
            () => _inner.UpdateUserAvatarAffinityAsync(userId, avatar, totalDeductions),
            null);
    }

    public Task<Avatars> GetUserAvatarByUsedAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_avatars.view.getUserAvatarByUsedAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.VIEW),
            () => _inner.GetUserAvatarByUsedAsync(userId),
            null);
    }

    public Task<Avatars> GetUserAvatarByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_avatars.view.getUserAvatarByIdAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.VIEW),
            () => _inner.GetUserAvatarByIdAsync(userId, Id),
            null);
    }

    public async Task UpdateIsUsedUserAvatarAsync(string avatarId, string userId, bool is_used)
    {
        await _guard.RunForUserAsync<bool>(
            "user_avatars.update.updateIsUsedUserAvatarAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.UPDATE),
            async () => { await _inner.UpdateIsUsedUserAvatarAsync(avatarId, userId, is_used); return true; },
            null);
    }

    public Task<Avatars> SumPowerUserAvatarsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_avatars.view.sumPowerUserAvatarsAsync",
            userId,
            Perm.Of(Module.USER_AVATARS, Action.VIEW),
            () => _inner.SumPowerUserAvatarsAsync(userId),
            null);
    }

}
