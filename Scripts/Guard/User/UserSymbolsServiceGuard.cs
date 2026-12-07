using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSymbolsServiceGuard : IUserSymbolsService
{
    private readonly UserSymbolsService _inner;
    private readonly ServiceGuard _guard;

    public UserSymbolsServiceGuard(UserSymbolsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Symbols>> GetUserSymbolsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_symbols.view.getUserSymbolsAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.VIEW),
            () => _inner.GetUserSymbolsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserSymbolsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_symbols.view.getUserSymbolsCountAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.VIEW),
            () => _inner.GetUserSymbolsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSymbolAsync(string userId, Symbols symbol)
    {
        return _guard.RunForUserAsync(
            "user_symbols.create.insertOrUpdateUserSymbolAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSymbolAsync(userId, symbol),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSymbolsBatchAsync(string userId, List<Symbols> symbols)
    {
        return _guard.RunForUserAsync(
            "user_symbols.create.insertOrUpdateUserSymbolsBatchAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSymbolsBatchAsync(userId, symbols),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolLevelAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_symbols.update.updateUserSymbolLevelAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.UPDATE),
            () => _inner.UpdateUserSymbolLevelAsync(userId, symbol, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolStarAsync(string userId, Symbols symbol)
    {
        return _guard.RunForUserAsync(
            "user_symbols.update.updateUserSymbolStarAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.UPDATE),
            () => _inner.UpdateUserSymbolStarAsync(userId, symbol),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolQuantityAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_symbols.update.updateUserSymbolQuantityAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.UPDATE),
            () => _inner.UpdateUserSymbolQuantityAsync(userId, symbol, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolAffinityAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_symbols.update.updateUserSymbolAffinityAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.UPDATE),
            () => _inner.UpdateUserSymbolAffinityAsync(userId, symbol, totalDeductions),
            null);
    }

    public Task<Symbols> GetUserSymbolByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_symbols.view.getUserSymbolByIdAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.VIEW),
            () => _inner.GetUserSymbolByIdAsync(userId, Id),
            null);
    }

    public Task<Symbols> SumPowerUserSymbolsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_symbols.view.sumPowerUserSymbolsAsync",
            userId,
            Perm.Of(Module.USER_SYMBOLS, Action.VIEW),
            () => _inner.SumPowerUserSymbolsAsync(userId),
            null);
    }

}
