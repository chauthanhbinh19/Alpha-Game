using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TrainsServiceGuard : ITrainsService
{
    private readonly TrainsService _inner;
    private readonly ServiceGuard _guard;

    public TrainsServiceGuard(TrainsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueTrainsIdAsync()
    {
        return _guard.RunAsync(
            "trains.view.getUniqueTrainsIdAsync",
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetUniqueTrainsIdAsync(),
            null);
    }

    public Task<List<Trains>> GetTrainsAsync(string userId, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "trains.view.getTrainsAsync",
            userId,
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetTrainsAsync(userId, pageSize, offset),
            null);
    }

    public Task<int> GetTrainsCountAsync(string rare)
    {
        return _guard.RunAsync(
            "trains.view.getTrainsCountAsync",
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetTrainsCountAsync(rare),
            null);
    }

    public Task<List<Trains>> GetTrainsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "trains.view.getTrainsWithPriceAsync",
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetTrainsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetTrainsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "trains.view.getTrainsWithPriceCountAsync",
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetTrainsWithPriceCountAsync(),
            null);
    }

    public Task<Trains> GetTrainByIdAsync(string id)
    {
        return _guard.RunAsync(
            "trains.view.getTrainByIdAsync",
            Perm.Of(Module.TRAINS, Action.VIEW),
            () => _inner.GetTrainByIdAsync(id),
            null);
    }

    public Task<Trains> SumPowerTrainsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "trains.view.sumPowerTrainsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerTrainsPercentAsync(userId),
            null);
    }

}
