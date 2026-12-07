using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BeveragesServiceGuard : IBeveragesService
{
    private readonly BeveragesService _inner;
    private readonly ServiceGuard _guard;

    public BeveragesServiceGuard(BeveragesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBeveragesIdAsync()
    {
        return _guard.RunAsync(
            "beverages.view.getUniqueBeveragesIdAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetUniqueBeveragesIdAsync(),
            null);
    }

    public Task<List<Beverages>> GetBeveragesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Beverages>> GetBeveragesSimpleAsync()
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesSimpleAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesSimpleAsync(),
            null);
    }

    public Task<List<Beverages>> GetBeveragesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesWithoutLimitAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetBeveragesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesCountAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBeverageAsync(BeverageCreateDTO dto)
    {
        return _guard.RunAsync(
            "beverages.create.insertBeverageAsync",
            Perm.Of(Module.BEVERAGES, Action.CREATE),
            () => _inner.InsertBeverageAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBeverageAsync(BeverageUpdateDTO dto)
    {
        return _guard.RunAsync(
            "beverages.update.updateBeverageAsync",
            Perm.Of(Module.BEVERAGES, Action.UPDATE),
            () => _inner.UpdateBeverageAsync(dto),
            dto);
    }

    public Task<bool> IsBeverageDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "beverages.view.isBeverageDeletedOrInactiveAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.IsBeverageDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Beverages>> GetBeveragesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesWithPriceAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetBeveragesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "beverages.view.getBeveragesWithPriceCountAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeveragesWithPriceCountAsync(),
            null);
    }

    public Task<Beverages> GetBeverageByIdAsync(string id)
    {
        return _guard.RunAsync(
            "beverages.view.getBeverageByIdAsync",
            Perm.Of(Module.BEVERAGES, Action.VIEW),
            () => _inner.GetBeverageByIdAsync(id),
            null);
    }

    public Task<Beverages> SumPowerBeveragesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "beverages.view.sumPowerBeveragesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBeveragesPercentAsync(userId),
            null);
    }

}
