using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserTalismansServiceGuard : IUserTalismansService
{
    private readonly UserTalismansService _inner;
    private readonly ServiceGuard _guard;

    public UserTalismansServiceGuard(UserTalismansService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Talismans>> GetUserTalismansAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_talismans.view.getUserTalismansAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.VIEW),
            () => _inner.GetUserTalismansAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserTalismansCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_talismans.view.getUserTalismansCountAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.VIEW),
            () => _inner.GetUserTalismansCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTalismanAsync(string userId, Talismans talisman)
    {
        return _guard.RunForUserAsync(
            "user_talismans.create.insertOrUpdateUserTalismanAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.CREATE),
            () => _inner.InsertOrUpdateUserTalismanAsync(userId, talisman),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTalismansBatchAsync(string userId, List<Talismans> talismans)
    {
        return _guard.RunForUserAsync(
            "user_talismans.create.insertOrUpdateUserTalismansBatchAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.CREATE),
            () => _inner.InsertOrUpdateUserTalismansBatchAsync(userId, talismans),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanLevelAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_talismans.update.updateUserTalismanLevelAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.UPDATE),
            () => _inner.UpdateUserTalismanLevelAsync(userId, talisman, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanStarAsync(string userId, Talismans talisman)
    {
        return _guard.RunForUserAsync(
            "user_talismans.update.updateUserTalismanStarAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.UPDATE),
            () => _inner.UpdateUserTalismanStarAsync(userId, talisman),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanQuantityAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_talismans.update.updateUserTalismanQuantityAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.UPDATE),
            () => _inner.UpdateUserTalismanQuantityAsync(userId, talisman, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanAffinityAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_talismans.update.updateUserTalismanAffinityAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.UPDATE),
            () => _inner.UpdateUserTalismanAffinityAsync(userId, talisman, totalDeductions),
            null);
    }

    public Task<Talismans> GetUserTalismanByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_talismans.view.getUserTalismanByIdAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.VIEW),
            () => _inner.GetUserTalismanByIdAsync(userId, Id),
            null);
    }

    public Task<Talismans> SumPowerUserTalismansAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_talismans.view.sumPowerUserTalismansAsync",
            userId,
            Perm.Of(Module.USER_TALISMANS, Action.VIEW),
            () => _inner.SumPowerUserTalismansAsync(userId),
            null);
    }

}
