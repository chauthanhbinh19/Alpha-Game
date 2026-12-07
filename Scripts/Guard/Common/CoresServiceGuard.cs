using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CoresServiceGuard : ICoresService
{
    private readonly CoresService _inner;
    private readonly ServiceGuard _guard;

    public CoresServiceGuard(CoresService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCoresIdAsync()
    {
        return _guard.RunAsync(
            "cores.view.getUniqueCoresIdAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetUniqueCoresIdAsync(),
            null);
    }

    public Task<List<Cores>> GetCoresAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "cores.view.getCoresAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Cores>> GetCoresSimpleAsync()
    {
        return _guard.RunAsync(
            "cores.view.getCoresSimpleAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresSimpleAsync(),
            null);
    }

    public Task<List<Cores>> GetCoresWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "cores.view.getCoresWithoutLimitAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCoresCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "cores.view.getCoresCountAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCoreAsync(CoreCreateDTO dto)
    {
        return _guard.RunAsync(
            "cores.create.insertCoreAsync",
            Perm.Of(Module.CORES, Action.CREATE),
            () => _inner.InsertCoreAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCoreAsync(CoreUpdateDTO dto)
    {
        return _guard.RunAsync(
            "cores.update.updateCoreAsync",
            Perm.Of(Module.CORES, Action.UPDATE),
            () => _inner.UpdateCoreAsync(dto),
            dto);
    }

    public Task<bool> IsCoreDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "cores.view.isCoreDeletedOrInactiveAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.IsCoreDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Cores>> GetCoresWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "cores.view.getCoresWithPriceAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetCoresWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "cores.view.getCoresWithPriceCountAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoresWithPriceCountAsync(),
            null);
    }

    public Task<Cores> GetCoreByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "cores.view.getCoreByIdAsync",
            Perm.Of(Module.CORES, Action.VIEW),
            () => _inner.GetCoreByIdAsync(Id),
            null);
    }

    public Task<Cores> SumPowerCoresPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "cores.view.sumPowerCoresPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerCoresPercentAsync(userId),
            null);
    }

}
