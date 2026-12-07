using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AlchemiesServiceGuard : IAlchemiesService
{
    private readonly AlchemiesService _inner;
    private readonly ServiceGuard _guard;

    public AlchemiesServiceGuard(AlchemiesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueAlchemiesTypesAsync()
    {
        return _guard.RunAsync(
            "alchemies.view.getUniqueAlchemiesTypesAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetUniqueAlchemiesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueAlchemiesIdAsync()
    {
        return _guard.RunAsync(
            "alchemies.view.getUniqueAlchemiesIdAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetUniqueAlchemiesIdAsync(),
            null);
    }

    public Task<List<Alchemies>> GetAlchemiesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Alchemies>> GetAlchemiesSimpleAsync()
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesSimpleAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesSimpleAsync(),
            null);
    }

    public Task<List<Alchemies>> GetAlchemiesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesWithoutLimitAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetAlchemiesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesCountAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAlchemyAsync(AlchemyCreateDTO dto)
    {
        return _guard.RunAsync(
            "alchemies.create.insertAlchemyAsync",
            Perm.Of(Module.ALCHEMIES, Action.CREATE),
            () => _inner.InsertAlchemyAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAlchemyAsync(AlchemyUpdateDTO dto)
    {
        return _guard.RunAsync(
            "alchemies.update.updateAlchemyAsync",
            Perm.Of(Module.ALCHEMIES, Action.UPDATE),
            () => _inner.UpdateAlchemyAsync(dto),
            dto);
    }

    public Task<bool> IsAlchemyDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "alchemies.view.isAlchemyDeletedOrInactiveAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.IsAlchemyDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Alchemies>> GetAlchemiesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesWithPriceAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetAlchemiesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemiesWithPriceCountAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemiesWithPriceCountAsync(type),
            null);
    }

    public Task<Alchemies> GetAlchemyByIdAsync(string id)
    {
        return _guard.RunAsync(
            "alchemies.view.getAlchemyByIdAsync",
            Perm.Of(Module.ALCHEMIES, Action.VIEW),
            () => _inner.GetAlchemyByIdAsync(id),
            null);
    }

    public Task<Alchemies> SumPowerAlchemiesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "alchemies.view.sumPowerAlchemiesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerAlchemiesPercentAsync(userId),
            null);
    }

}
