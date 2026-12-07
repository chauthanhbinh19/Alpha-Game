using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PuppetsServiceGuard : IPuppetsService
{
    private readonly PuppetsService _inner;
    private readonly ServiceGuard _guard;

    public PuppetsServiceGuard(PuppetsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniquePuppetsTypesAsync()
    {
        return _guard.RunAsync(
            "puppets.view.getUniquePuppetsTypesAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetUniquePuppetsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniquePuppetsIdAsync()
    {
        return _guard.RunAsync(
            "puppets.view.getUniquePuppetsIdAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetUniquePuppetsIdAsync(),
            null);
    }

    public Task<List<Puppets>> GetPuppetsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Puppets>> GetPuppetsSimpleAsync()
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsSimpleAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsSimpleAsync(),
            null);
    }

    public Task<List<Puppets>> GetPuppetsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsWithoutLimitAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetPuppetsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsCountAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPuppetAsync(PuppetCreateDTO dto)
    {
        return _guard.RunAsync(
            "puppets.create.insertPuppetAsync",
            Perm.Of(Module.PUPPETS, Action.CREATE),
            () => _inner.InsertPuppetAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePuppetAsync(PuppetUpdateDTO dto)
    {
        return _guard.RunAsync(
            "puppets.update.updatePuppetAsync",
            Perm.Of(Module.PUPPETS, Action.UPDATE),
            () => _inner.UpdatePuppetAsync(dto),
            dto);
    }

    public Task<bool> IsPuppetDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "puppets.view.isPuppetDeletedOrInactiveAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.IsPuppetDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Puppets>> GetPuppetsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsWithPriceAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetPuppetsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetsWithPriceCountAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetsWithPriceCountAsync(type),
            null);
    }

    public Task<Puppets> GetPuppetByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "puppets.view.getPuppetByIdAsync",
            Perm.Of(Module.PUPPETS, Action.VIEW),
            () => _inner.GetPuppetByIdAsync(Id),
            null);
    }

    public Task<Puppets> SumPowerPuppetsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "puppets.view.sumPowerPuppetsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerPuppetsPercentAsync(userId),
            null);
    }

}
