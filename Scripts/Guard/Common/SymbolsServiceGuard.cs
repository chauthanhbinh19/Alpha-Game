using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SymbolsServiceGuard : ISymbolsService
{
    private readonly SymbolsService _inner;
    private readonly ServiceGuard _guard;

    public SymbolsServiceGuard(SymbolsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueSymbolsTypesAsync()
    {
        return _guard.RunAsync(
            "symbols.view.getUniqueSymbolsTypesAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetUniqueSymbolsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueSymbolsIdAsync()
    {
        return _guard.RunAsync(
            "symbols.view.getUniqueSymbolsIdAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetUniqueSymbolsIdAsync(),
            null);
    }

    public Task<List<Symbols>> GetSymbolsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Symbols>> GetSymbolsSimpleAsync()
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsSimpleAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsSimpleAsync(),
            null);
    }

    public Task<List<Symbols>> GetSymbolsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsWithoutLimitAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetSymbolsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsCountAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSymbolAsync(SymbolCreateDTO dto)
    {
        return _guard.RunAsync(
            "symbols.create.insertSymbolAsync",
            Perm.Of(Module.SYMBOLS, Action.CREATE),
            () => _inner.InsertSymbolAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSymbolAsync(SymbolUpdateDTO dto)
    {
        return _guard.RunAsync(
            "symbols.update.updateSymbolAsync",
            Perm.Of(Module.SYMBOLS, Action.UPDATE),
            () => _inner.UpdateSymbolAsync(dto),
            dto);
    }

    public Task<bool> IsSymbolDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "symbols.view.isSymbolDeletedOrInactiveAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.IsSymbolDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Symbols>> GetSymbolsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsWithPriceAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetSymbolsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolsWithPriceCountAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolsWithPriceCountAsync(type),
            null);
    }

    public Task<Symbols> GetSymbolByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "symbols.view.getSymbolByIdAsync",
            Perm.Of(Module.SYMBOLS, Action.VIEW),
            () => _inner.GetSymbolByIdAsync(Id),
            null);
    }

    public Task<Symbols> SumPowerSymbolsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "symbols.view.sumPowerSymbolsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerSymbolsPercentAsync(userId),
            null);
    }

}
