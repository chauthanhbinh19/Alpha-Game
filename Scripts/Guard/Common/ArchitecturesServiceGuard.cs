using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArchitecturesServiceGuard : IArchitecturesService
{
    private readonly ArchitecturesService _inner;
    private readonly ServiceGuard _guard;

    public ArchitecturesServiceGuard(ArchitecturesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueArchitecturesIdAsync()
    {
        return _guard.RunAsync(
            "architectures.view.getUniqueArchitecturesIdAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetUniqueArchitecturesIdAsync(),
            null);
    }

    public Task<List<Architectures>> GetArchitecturesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Architectures>> GetArchitecturesSimpleAsync()
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesSimpleAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesSimpleAsync(),
            null);
    }

    public Task<List<Architectures>> GetArchitecturesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesWithoutLimitAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetArchitecturesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesCountAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArchitectureAsync(ArchitectureCreateDTO dto)
    {
        return _guard.RunAsync(
            "architectures.create.insertArchitectureAsync",
            Perm.Of(Module.ARCHITECTURES, Action.CREATE),
            () => _inner.InsertArchitectureAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArchitectureAsync(ArchitectureUpdateDTO dto)
    {
        return _guard.RunAsync(
            "architectures.update.updateArchitectureAsync",
            Perm.Of(Module.ARCHITECTURES, Action.UPDATE),
            () => _inner.UpdateArchitectureAsync(dto),
            dto);
    }

    public Task<bool> IsArchitectureDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "architectures.view.isArchitectureDeletedOrInactiveAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.IsArchitectureDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Architectures>> GetArchitecturesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesWithPriceAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetArchitecturesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "architectures.view.getArchitecturesWithPriceCountAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitecturesWithPriceCountAsync(),
            null);
    }

    public Task<Architectures> GetArchitectureByIdAsync(string id)
    {
        return _guard.RunAsync(
            "architectures.view.getArchitectureByIdAsync",
            Perm.Of(Module.ARCHITECTURES, Action.VIEW),
            () => _inner.GetArchitectureByIdAsync(id),
            null);
    }

    public Task<Architectures> SumPowerArchitecturesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "architectures.view.sumPowerArchitecturesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerArchitecturesPercentAsync(userId),
            null);
    }

}
