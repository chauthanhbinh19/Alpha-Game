using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FurnituresServiceGuard : IFurnituresService
{
    private readonly FurnituresService _inner;
    private readonly ServiceGuard _guard;

    public FurnituresServiceGuard(FurnituresService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueFurnituresTypesAsync()
    {
        return _guard.RunAsync(
            "furnitures.view.getUniqueFurnituresTypesAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetUniqueFurnituresTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueFurnituresIdAsync()
    {
        return _guard.RunAsync(
            "furnitures.view.getUniqueFurnituresIdAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetUniqueFurnituresIdAsync(),
            null);
    }

    public Task<List<Furnitures>> GetFurnituresAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Furnitures>> GetFurnituresSimpleAsync()
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresSimpleAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresSimpleAsync(),
            null);
    }

    public Task<List<Furnitures>> GetFurnituresWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresWithoutLimitAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresWithoutLimitAsync(),
            null);
    }

    public Task<int> GetFurnituresCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresCountAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFurnitureAsync(FurnitureCreateDTO dto)
    {
        return _guard.RunAsync(
            "furnitures.create.insertFurnitureAsync",
            Perm.Of(Module.FURNITURES, Action.CREATE),
            () => _inner.InsertFurnitureAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureAsync(FurnitureUpdateDTO dto)
    {
        return _guard.RunAsync(
            "furnitures.update.updateFurnitureAsync",
            Perm.Of(Module.FURNITURES, Action.UPDATE),
            () => _inner.UpdateFurnitureAsync(dto),
            dto);
    }

    public Task<bool> IsFurnitureDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "furnitures.view.isFurnitureDeletedOrInactiveAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.IsFurnitureDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Furnitures>> GetFurnituresWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresWithPriceAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetFurnituresWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnituresWithPriceCountAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnituresWithPriceCountAsync(type),
            null);
    }

    public Task<Furnitures> GetFurnitureByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "furnitures.view.getFurnitureByIdAsync",
            Perm.Of(Module.FURNITURES, Action.VIEW),
            () => _inner.GetFurnitureByIdAsync(Id),
            null);
    }

    public Task<Furnitures> SumPowerFurnituresPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "furnitures.view.sumPowerFurnituresPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerFurnituresPercentAsync(userId),
            null);
    }

}
