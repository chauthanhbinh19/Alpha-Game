using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserForgesServiceGuard : IUserForgesService
{
    private readonly UserForgesService _inner;
    private readonly ServiceGuard _guard;

    public UserForgesServiceGuard(UserForgesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Forges>> GetUserForgesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_forges.view.getUserForgesAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.VIEW),
            () => _inner.GetUserForgesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserForgesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_forges.view.getUserForgesCountAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.VIEW),
            () => _inner.GetUserForgesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserForgeAsync(string userId, Forges forge)
    {
        return _guard.RunForUserAsync(
            "user_forges.create.insertOrUpdateUserForgeAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserForgeAsync(userId, forge),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserForgesBatchAsync(string userId, List<Forges> forges)
    {
        return _guard.RunForUserAsync(
            "user_forges.create.insertOrUpdateUserForgesBatchAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserForgesBatchAsync(userId, forges),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeLevelAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_forges.update.updateUserForgeLevelAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.UPDATE),
            () => _inner.UpdateUserForgeLevelAsync(userId, forge, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeStarAsync(string userId, Forges forge)
    {
        return _guard.RunForUserAsync(
            "user_forges.update.updateUserForgeStarAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.UPDATE),
            () => _inner.UpdateUserForgeStarAsync(userId, forge),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeQuantityAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_forges.update.updateUserForgeQuantityAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.UPDATE),
            () => _inner.UpdateUserForgeQuantityAsync(userId, forge, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeAffinityAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_forges.update.updateUserForgeAffinityAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.UPDATE),
            () => _inner.UpdateUserForgeAffinityAsync(userId, forge, totalDeductions),
            null);
    }

    public Task<Forges> GetUserForgeByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_forges.view.getUserForgeByIdAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.VIEW),
            () => _inner.GetUserForgeByIdAsync(userId, Id),
            null);
    }

    public Task<Forges> SumPowerUserForgesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_forges.view.sumPowerUserForgesAsync",
            userId,
            Perm.Of(Module.USER_FORGES, Action.VIEW),
            () => _inner.SumPowerUserForgesAsync(userId),
            null);
    }

}
