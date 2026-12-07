using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICurrenciesRepository
{
    Task<List<Currencies>> GetCurrencyListAsync();
    Task<DatabaseResponseResultDTO<bool>> InsertCurrencyAsync(Currencies currency);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrencyAsync(Currencies currency);
    Task<Currencies> GetCurrencyByIdAsync(string id);
}
