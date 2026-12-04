using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class WorldsServiceGuard : IWorldsService
{
    private readonly WorldsService _inner;
    private readonly ServiceGuard _guard;

    public WorldsServiceGuard(WorldsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueWorldsIdAsync()
    {
        return _guard.RunAsync(
            "worlds.view.getUniqueWorldsIdAsync",
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetUniqueWorldsIdAsync(),
            null);
    }

    public Task<List<Worlds>> GetWorldsAsync(string userId, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "worlds.view.getWorldsAsync",
            userId,
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetWorldsAsync(userId, pageSize, offset),
            null);
    }

    public Task<int> GetWorldsCountAsync(string rare)
    {
        return _guard.RunAsync(
            "worlds.view.getWorldsCountAsync",
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetWorldsCountAsync(rare),
            null);
    }

    public Task<List<Worlds>> GetWorldsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "worlds.view.getWorldsWithPriceAsync",
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetWorldsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetWorldsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "worlds.view.getWorldsWithPriceCountAsync",
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetWorldsWithPriceCountAsync(),
            null);
    }

    public Task<Worlds> GetWorldByIdAsync(string id)
    {
        return _guard.RunAsync(
            "worlds.view.getWorldByIdAsync",
            Perm.Of(Module.WORLDS, Action.VIEW),
            () => _inner.GetWorldByIdAsync(id),
            null);
    }

    public Task<Worlds> SumPowerWorldsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "worlds.view.sumPowerWorldsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerWorldsPercentAsync(userId),
            null);
    }

}
