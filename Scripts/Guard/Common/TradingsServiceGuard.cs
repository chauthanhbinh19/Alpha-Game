using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using Game.Core;
using Game.Core.Permissions;

public sealed class TradingsServiceGuard : ITradingsService
{
    private readonly TradingsService _inner;
    private readonly ServiceGuard _guard;

    public TradingsServiceGuard(TradingsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Tradings> GetTradingAsync(string codeName, string tradingType, string userId)
    {
        return _guard.RunForUserAsync(
            "tradings.view.getTradingAsync",
            userId,
            Perm.Of(Module.TRADINGS, Action.VIEW),
            () => _inner.GetTradingAsync(codeName, tradingType, userId),
            null);
    }

    public Task<List<Tradings>> GetAllAsync()
    {
        return _guard.RunAsync(
            "tradings.view.getAllAsync",
            Perm.Of(Module.TRADINGS, Action.VIEW),
            () => _inner.GetAllAsync(),
            null);
    }

    public Task<DatabaseResponseResultDTO<Tradings>> InsertTradingAsync(Tradings model)
    {
        return _guard.RunAsync(
            "tradings.create.insertTradingAsync",
            Perm.Of(Module.TRADINGS, Action.CREATE),
            () => _inner.InsertTradingAsync(model),
            null);
    }

    public Task<DatabaseResponseResultDTO<Tradings>> UpdateTradingAsync(Tradings model)
    {
        return _guard.RunAsync(
            "tradings.update.updateTradingAsync",
            Perm.Of(Module.TRADINGS, Action.UPDATE),
            () => _inner.UpdateTradingAsync(model),
            null);
    }

    public Task<bool> DeleteAsync(string id)
    {
        return _guard.RunAsync(
            "tradings.delete.deleteAsync",
            Perm.Of(Module.TRADINGS, Action.DELETE),
            () => _inner.DeleteAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<TradingDTO>> ExecuteTradingAsync(string userId,
        TradingDTO tradingDto,
        IEnumerable<TradingInventoryItemDTO> requiredItems,
        IEnumerable<TradingInventoryItemDTO> producedItems)
    {
        return _guard.RunForUserAsync(
            "tradings.update.executeTradingAsync",
            userId,
            Perm.Of(Module.TRADINGS, Action.UPDATE),
            () => _inner.ExecuteTradingAsync(userId, tradingDto, requiredItems, producedItems),
            tradingDto);
    }

}
