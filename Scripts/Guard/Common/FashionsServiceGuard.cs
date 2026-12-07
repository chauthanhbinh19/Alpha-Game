using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class FashionsServiceGuard : IFashionsService
{
    private readonly FashionsService _inner;
    private readonly ServiceGuard _guard;

    public FashionsServiceGuard(FashionsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueFashionsTypesAsync()
    {
        return _guard.RunAsync(
            "fashions.view.getUniqueFashionsTypesAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetUniqueFashionsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueFashionsIdAsync()
    {
        return _guard.RunAsync(
            "fashions.view.getUniqueFashionsIdAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetUniqueFashionsIdAsync(),
            null);
    }

    public Task<List<Fashions>> GetFashionsAsync(string search, string rare, string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsAsync(search, rare, type, pageSize, offset),
            null);
    }

    public Task<List<Fashions>> GetFashionsSimpleAsync()
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsSimpleAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsSimpleAsync(),
            null);
    }

    public Task<List<Fashions>> GetFashionsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsWithoutLimitAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetFashionsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsCountAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertFashionAsync(FashionCreateDTO dto)
    {
        return _guard.RunAsync(
            "fashions.create.insertFashionAsync",
            Perm.Of(Module.FASHIONS, Action.CREATE),
            () => _inner.InsertFashionAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateFashionAsync(FashionUpdateDTO dto)
    {
        return _guard.RunAsync(
            "fashions.update.updateFashionAsync",
            Perm.Of(Module.FASHIONS, Action.UPDATE),
            () => _inner.UpdateFashionAsync(dto),
            dto);
    }

    public Task<bool> IsFashionDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "fashions.view.isFashionDeletedOrInactiveAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.IsFashionDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Fashions>> GetFashionsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsWithPriceAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetFashionsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "fashions.view.getFashionsWithPriceCountAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionsWithPriceCountAsync(type),
            null);
    }

    public Task<Fashions> GetFashionByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "fashions.view.getFashionByIdAsync",
            Perm.Of(Module.FASHIONS, Action.VIEW),
            () => _inner.GetFashionByIdAsync(Id),
            null);
    }

    public Task<Fashions> SumPowerFashionsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "fashions.view.sumPowerFashionsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerFashionsPercentAsync(userId),
            null);
    }

}
