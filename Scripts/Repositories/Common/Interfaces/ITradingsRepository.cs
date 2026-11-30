using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public interface ITradingsRepository
{
    Task<Tradings> GetTradingAsync(string codeName, string tradingType, string userId);
    Task<List<Tradings>> GetAllAsync();
    Task<InsertOrUpdateResult<Tradings>> InsertTradingAsync(Tradings model);
    Task<InsertOrUpdateResult<Tradings>> UpdateTradingAsync(Tradings model);
    Task<bool> DeleteAsync(string id);
    Task<InsertOrUpdateResult<TradingDTO>> ExecuteTradingAsync(
        string userId,
        TradingDTO tradingDto,
        IEnumerable<TradingInventoryItemDTO> requiredItems,
        IEnumerable<TradingInventoryItemDTO> producedItems);
}