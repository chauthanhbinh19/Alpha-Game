using System.Collections.Generic;
using System.Threading.Tasks;

public class TradingsService : ITradingsService
{
    private readonly ITradingsRepository _tradingsRepository;

    public TradingsService(ITradingsRepository tradingsRepository)
    {
        _tradingsRepository = tradingsRepository;
    }

    public static ITradingsService Create() => ServiceContainer.GetService<ITradingsService>();

    public async Task<bool> DeleteAsync(string id)
    {
        return await _tradingsRepository.DeleteAsync(id);
    }

    public async Task<DatabaseResponseResultDTO<TradingDTO>> ExecuteTradingAsync(string userId, TradingDTO tradingDto, IEnumerable<TradingInventoryItemDTO> requiredItems, IEnumerable<TradingInventoryItemDTO> producedItems)
    {
        var result = await _tradingsRepository.ExecuteTradingAsync(userId, tradingDto, requiredItems, producedItems);
        return result;
    }

    public async Task<List<Tradings>> GetAllAsync()
    {
        var result = await _tradingsRepository.GetAllAsync();
        return result;
    }

    public async Task<Tradings> GetTradingAsync(string codeName, string tradingType, string userId)
    {
        var result = await _tradingsRepository.GetTradingAsync(codeName, tradingType, userId);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<Tradings>> InsertTradingAsync(Tradings model)
    {
        var result = await _tradingsRepository.InsertTradingAsync(model);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<Tradings>> UpdateTradingAsync(Tradings model)
    {
        var result = await _tradingsRepository.UpdateTradingAsync(model);
        return result;
    }
}
