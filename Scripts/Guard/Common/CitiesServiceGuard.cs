using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CitiesServiceGuard : ICitiesService
{
    private readonly CitiesService _inner;
    private readonly ServiceGuard _guard;

    public CitiesServiceGuard(CitiesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Cities>> GetCitiesAsync(string userId, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "cities.view.getCitiesAsync",
            userId,
            Perm.Of(Module.CITIES, Action.VIEW),
            () => _inner.GetCitiesAsync(userId, pageSize, offset),
            null);
    }

    public Task<int> GetCitiesCountAsync(string rare)
    {
        return _guard.RunAsync(
            "cities.view.getCitiesCountAsync",
            Perm.Of(Module.CITIES, Action.VIEW),
            () => _inner.GetCitiesCountAsync(rare),
            null);
    }

    public Task<List<Cities>> GetCitiesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "cities.view.getCitiesWithPriceAsync",
            Perm.Of(Module.CITIES, Action.VIEW),
            () => _inner.GetCitiesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetCitiesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "cities.view.getCitiesWithPriceCountAsync",
            Perm.Of(Module.CITIES, Action.VIEW),
            () => _inner.GetCitiesWithPriceCountAsync(),
            null);
    }

    public Task<Cities> GetCityByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "cities.view.getCityByIdAsync",
            Perm.Of(Module.CITIES, Action.VIEW),
            () => _inner.GetCityByIdAsync(Id),
            null);
    }

    public Task<Cities> SumPowerCitiesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "cities.view.sumPowerCitiesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerCitiesPercentAsync(userId),
            null);
    }

}
