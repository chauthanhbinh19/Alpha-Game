using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICurrenciesService
{
    Task<List<Currencies>> GetCurrencyListAsync();
    Task<InsertOrUpdateResult<bool>> InsertCurrencyAsync(CurrencyCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateCurrencyAsync(CurrencyUpdateDTO dto);
    Task<Currencies> GetCurrencyByIdAsync(string id);
}
    
