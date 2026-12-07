using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserAlchemiesServiceGuard : IUserAlchemiesService
{
    private readonly UserAlchemiesService _inner;
    private readonly ServiceGuard _guard;

    public UserAlchemiesServiceGuard(UserAlchemiesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Alchemies>> GetUserAlchemiesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.view.getUserAlchemiesAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.VIEW),
            () => _inner.GetUserAlchemiesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserAlchemiesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.view.getUserAlchemiesCountAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.VIEW),
            () => _inner.GetUserAlchemiesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAlchemyAsync(string userId, Alchemies alchemy)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.create.insertOrUpdateUserAlchemyAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserAlchemyAsync(userId, alchemy),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAlchemiesBatchAsync(string userId, List<Alchemies> alchemies)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.create.insertOrUpdateUserAlchemiesBatchAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserAlchemiesBatchAsync(userId, alchemies),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyLevelAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.update.updateUserAlchemyLevelAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.UPDATE),
            () => _inner.UpdateUserAlchemyLevelAsync(userId, alchemy, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyStarAsync(string userId, Alchemies alchemy)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.update.updateUserAlchemyStarAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.UPDATE),
            () => _inner.UpdateUserAlchemyStarAsync(userId, alchemy),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyQuantityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.update.updateUserAlchemyQuantityAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.UPDATE),
            () => _inner.UpdateUserAlchemyQuantityAsync(userId, alchemy, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyAffinityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.update.updateUserAlchemyAffinityAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.UPDATE),
            () => _inner.UpdateUserAlchemyAffinityAsync(userId, alchemy, totalDeductions),
            null);
    }

    public Task<Alchemies> GetUserAlchemyByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.view.getUserAlchemyByIdAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.VIEW),
            () => _inner.GetUserAlchemyByIdAsync(userId, Id),
            null);
    }

    public Task<Alchemies> SumPowerUserAlchemiesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_alchemies.view.sumPowerUserAlchemiesAsync",
            userId,
            Perm.Of(Module.USER_ALCHEMIES, Action.VIEW),
            () => _inner.SumPowerUserAlchemiesAsync(userId),
            null);
    }

}
