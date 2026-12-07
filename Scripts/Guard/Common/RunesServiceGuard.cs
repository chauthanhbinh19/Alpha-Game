using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RunesServiceGuard : IRunesService
{
    private readonly RunesService _inner;
    private readonly ServiceGuard _guard;

    public RunesServiceGuard(RunesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueRunesIdAsync()
    {
        return _guard.RunAsync(
            "runes.view.getUniqueRunesIdAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetUniqueRunesIdAsync(),
            null);
    }

    public Task<List<Runes>> GetRunesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "runes.view.getRunesAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Runes>> GetRunesSimpleAsync()
    {
        return _guard.RunAsync(
            "runes.view.getRunesSimpleAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesSimpleAsync(),
            null);
    }

    public Task<List<Runes>> GetRunesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "runes.view.getRunesWithoutLimitAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetRunesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "runes.view.getRunesCountAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRuneAsync(RuneCreateDTO dto)
    {
        return _guard.RunAsync(
            "runes.create.insertRuneAsync",
            Perm.Of(Module.RUNES, Action.CREATE),
            () => _inner.InsertRuneAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRuneAsync(RuneUpdateDTO dto)
    {
        return _guard.RunAsync(
            "runes.update.updateRuneAsync",
            Perm.Of(Module.RUNES, Action.UPDATE),
            () => _inner.UpdateRuneAsync(dto),
            dto);
    }

    public Task<bool> IsRuneDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "runes.view.isRuneDeletedOrInactiveAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.IsRuneDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Runes>> GetRunesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "runes.view.getRunesWithPriceAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetRunesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "runes.view.getRunesWithPriceCountAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRunesWithPriceCountAsync(),
            null);
    }

    public Task<Runes> GetRuneByIdAsync(string id)
    {
        return _guard.RunAsync(
            "runes.view.getRuneByIdAsync",
            Perm.Of(Module.RUNES, Action.VIEW),
            () => _inner.GetRuneByIdAsync(id),
            null);
    }

    public Task<Runes> SumPowerRunesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "runes.view.sumPowerRunesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerRunesPercentAsync(userId),
            null);
    }

}
