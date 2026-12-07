using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserFoodsServiceGuard : IUserFoodsService
{
    private readonly UserFoodsService _inner;
    private readonly ServiceGuard _guard;

    public UserFoodsServiceGuard(UserFoodsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Foods>> GetUserFoodsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_foods.view.getUserFoodsAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.VIEW),
            () => _inner.GetUserFoodsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserFoodsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_foods.view.getUserFoodsCountAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.VIEW),
            () => _inner.GetUserFoodsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFoodAsync(string userId, Foods food)
    {
        return _guard.RunForUserAsync(
            "user_foods.create.insertOrUpdateUserFoodAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.CREATE),
            () => _inner.InsertOrUpdateUserFoodAsync(userId, food),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFoodsBatchAsync(string userId, List<Foods> foods)
    {
        return _guard.RunForUserAsync(
            "user_foods.create.insertOrUpdateUserFoodsBatchAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.CREATE),
            () => _inner.InsertOrUpdateUserFoodsBatchAsync(userId, foods),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodLevelAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_foods.update.updateUserFoodLevelAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.UPDATE),
            () => _inner.UpdateUserFoodLevelAsync(userId, food, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodStarAsync(string userId, Foods food)
    {
        return _guard.RunForUserAsync(
            "user_foods.update.updateUserFoodStarAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.UPDATE),
            () => _inner.UpdateUserFoodStarAsync(userId, food),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodQuantityAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_foods.update.updateUserFoodQuantityAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.UPDATE),
            () => _inner.UpdateUserFoodQuantityAsync(userId, food, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodAffinityAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_foods.update.updateUserFoodAffinityAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.UPDATE),
            () => _inner.UpdateUserFoodAffinityAsync(userId, food, totalDeductions),
            null);
    }

    public Task<Foods> GetUserFoodByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_foods.view.getUserFoodByIdAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.VIEW),
            () => _inner.GetUserFoodByIdAsync(userId, Id),
            null);
    }

    public Task<Foods> SumPowerUserFoodsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_foods.view.sumPowerUserFoodsAsync",
            userId,
            Perm.Of(Module.USER_FOODS, Action.VIEW),
            () => _inner.SumPowerUserFoodsAsync(userId),
            null);
    }

}
