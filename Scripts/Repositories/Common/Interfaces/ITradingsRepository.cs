using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;

public interface ITradingsRepository
{
    Task<Tradings> GetTradingAsync(string codeName, string tradingType, string userId);
    Task<List<Tradings>> GetAllAsync();
    Task<DatabaseResponseResultDTO<Tradings>> InsertTradingAsync(Tradings model);
    Task<DatabaseResponseResultDTO<Tradings>> UpdateTradingAsync(Tradings model);
    Task<bool> DeleteAsync(string id);
    Task<DatabaseResponseResultDTO<TradingDTO>> ExecuteTradingAsync(
        string userId,
        TradingDTO tradingDto,
        IEnumerable<TradingInventoryItemDTO> requiredItems,
        IEnumerable<TradingInventoryItemDTO> producedItems);
}