using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BasesServiceGuard : IBasesService
{
    private readonly BasesService _inner;
    private readonly ServiceGuard _guard;

    public BasesServiceGuard(BasesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBasesIdAsync()
    {
        return _guard.RunAsync(
            "bases.view.getUniqueBasesIdAsync",
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetUniqueBasesIdAsync(),
            null);
    }

    public Task<List<Bases>> GetBasesAsync(string userId, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "bases.view.getBasesAsync",
            userId,
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetBasesAsync(userId, pageSize, offset),
            null);
    }

    public Task<int> GetBasesCountAsync(string rare)
    {
        return _guard.RunAsync(
            "bases.view.getBasesCountAsync",
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetBasesCountAsync(rare),
            null);
    }

    public Task<List<Bases>> GetBasesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "bases.view.getBasesWithPriceAsync",
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetBasesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetBasesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "bases.view.getBasesWithPriceCountAsync",
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetBasesWithPriceCountAsync(),
            null);
    }

    public Task<Bases> GetBaseByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "bases.view.getBaseByIdAsync",
            Perm.Of(Module.BASES, Action.VIEW),
            () => _inner.GetBaseByIdAsync(Id),
            null);
    }

    public Task<Bases> SumPowerBasesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "bases.view.sumPowerBasesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBasesPercentAsync(userId),
            null);
    }

}
