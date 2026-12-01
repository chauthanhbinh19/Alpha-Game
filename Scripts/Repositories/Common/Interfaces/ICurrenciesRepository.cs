using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICurrenciesRepository
{
    Task<List<Currencies>> GetCurrencyListAsync();
    Task<InsertOrUpdateResult<bool>> InsertCurrencyAsync(Currencies currency);
    Task<InsertOrUpdateResult<bool>> UpdateCurrencyAsync(Currencies currency);
    Task<Currencies> GetCurrencyByIdAsync(string id);
}
