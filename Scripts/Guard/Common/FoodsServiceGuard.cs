using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FoodsServiceGuard : IFoodsService
{
    private readonly FoodsService _inner;
    private readonly ServiceGuard _guard;

    public FoodsServiceGuard(FoodsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueFoodsIdAsync()
    {
        return _guard.RunAsync(
            "foods.view.getUniqueFoodsIdAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetUniqueFoodsIdAsync(),
            null);
    }

    public Task<List<Foods>> GetFoodsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "foods.view.getFoodsAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Foods>> GetFoodsSimpleAsync()
    {
        return _guard.RunAsync(
            "foods.view.getFoodsSimpleAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsSimpleAsync(),
            null);
    }

    public Task<List<Foods>> GetFoodsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "foods.view.getFoodsWithoutLimitAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetFoodsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "foods.view.getFoodsCountAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFoodAsync(FoodCreateDTO dto)
    {
        return _guard.RunAsync(
            "foods.create.insertFoodAsync",
            Perm.Of(Module.FOODS, Action.CREATE),
            () => _inner.InsertFoodAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFoodAsync(FoodUpdateDTO dto)
    {
        return _guard.RunAsync(
            "foods.update.updateFoodAsync",
            Perm.Of(Module.FOODS, Action.UPDATE),
            () => _inner.UpdateFoodAsync(dto),
            dto);
    }

    public Task<bool> IsFoodDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "foods.view.isFoodDeletedOrInactiveAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.IsFoodDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Foods>> GetFoodsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "foods.view.getFoodsWithPriceAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetFoodsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "foods.view.getFoodsWithPriceCountAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodsWithPriceCountAsync(),
            null);
    }

    public Task<Foods> GetFoodByIdAsync(string id)
    {
        return _guard.RunAsync(
            "foods.view.getFoodByIdAsync",
            Perm.Of(Module.FOODS, Action.VIEW),
            () => _inner.GetFoodByIdAsync(id),
            null);
    }

    public Task<Foods> SumPowerFoodsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "foods.view.sumPowerFoodsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerFoodsPercentAsync(userId),
            null);
    }

}
