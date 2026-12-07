using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBeveragesServiceGuard : IUserBeveragesService
{
    private readonly UserBeveragesService _inner;
    private readonly ServiceGuard _guard;

    public UserBeveragesServiceGuard(UserBeveragesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Beverages>> GetUserBeveragesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_beverages.view.getUserBeveragesAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.VIEW),
            () => _inner.GetUserBeveragesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserBeveragesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_beverages.view.getUserBeveragesCountAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.VIEW),
            () => _inner.GetUserBeveragesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeverageAsync(string userId, Beverages beverage)
    {
        return _guard.RunForUserAsync(
            "user_beverages.create.insertOrUpdateUserBeverageAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserBeverageAsync(userId, beverage),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeveragesBatchAsync(string userId, List<Beverages> beverages)
    {
        return _guard.RunForUserAsync(
            "user_beverages.create.insertOrUpdateUserBeveragesBatchAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.CREATE),
            () => _inner.InsertOrUpdateUserBeveragesBatchAsync(userId, beverages),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageLevelAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_beverages.update.updateUserBeverageLevelAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.UPDATE),
            () => _inner.UpdateUserBeverageLevelAsync(userId, beverage, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageStarAsync(string userId, Beverages beverage)
    {
        return _guard.RunForUserAsync(
            "user_beverages.update.updateUserBeverageStarAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.UPDATE),
            () => _inner.UpdateUserBeverageStarAsync(userId, beverage),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageQuantityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_beverages.update.updateUserBeverageQuantityAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.UPDATE),
            () => _inner.UpdateUserBeverageQuantityAsync(userId, beverage, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageAffinityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_beverages.update.updateUserBeverageAffinityAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.UPDATE),
            () => _inner.UpdateUserBeverageAffinityAsync(userId, beverage, totalDeductions),
            null);
    }

    public Task<Beverages> GetUserBeverageByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_beverages.view.getUserBeverageByIdAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.VIEW),
            () => _inner.GetUserBeverageByIdAsync(userId, Id),
            null);
    }

    public Task<Beverages> SumPowerUserBeveragesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_beverages.view.sumPowerUserBeveragesAsync",
            userId,
            Perm.Of(Module.USER_BEVERAGES, Action.VIEW),
            () => _inner.SumPowerUserBeveragesAsync(userId),
            null);
    }

}
