using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ForgesServiceGuard : IForgesService
{
    private readonly ForgesService _inner;
    private readonly ServiceGuard _guard;

    public ForgesServiceGuard(ForgesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueForgesTypesAsync()
    {
        return _guard.RunAsync(
            "forges.view.getUniqueForgesTypesAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetUniqueForgesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueForgesIdAsync()
    {
        return _guard.RunAsync(
            "forges.view.getUniqueForgesIdAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetUniqueForgesIdAsync(),
            null);
    }

    public Task<List<Forges>> GetForgesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "forges.view.getForgesAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Forges>> GetForgesSimpleAsync()
    {
        return _guard.RunAsync(
            "forges.view.getForgesSimpleAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesSimpleAsync(),
            null);
    }

    public Task<List<Forges>> GetForgesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "forges.view.getForgesWithoutLimitAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetForgesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "forges.view.getForgesCountAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertForgeAsync(ForgeCreateDTO dto)
    {
        return _guard.RunAsync(
            "forges.create.insertForgeAsync",
            Perm.Of(Module.FORGES, Action.CREATE),
            () => _inner.InsertForgeAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateForgeAsync(ForgeUpdateDTO dto)
    {
        return _guard.RunAsync(
            "forges.update.updateForgeAsync",
            Perm.Of(Module.FORGES, Action.UPDATE),
            () => _inner.UpdateForgeAsync(dto),
            dto);
    }

    public Task<bool> IsForgeDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "forges.view.isForgeDeletedOrInactiveAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.IsForgeDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Forges>> GetForgesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "forges.view.getForgesWithPriceAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetForgesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "forges.view.getForgesWithPriceCountAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgesWithPriceCountAsync(type),
            null);
    }

    public Task<Forges> GetForgeByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "forges.view.getForgeByIdAsync",
            Perm.Of(Module.FORGES, Action.VIEW),
            () => _inner.GetForgeByIdAsync(Id),
            null);
    }

    public Task<Forges> SumPowerForgesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "forges.view.sumPowerForgesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerForgesPercentAsync(userId),
            null);
    }

}
