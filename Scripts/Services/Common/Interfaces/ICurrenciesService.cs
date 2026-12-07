using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICurrenciesService
{
    Task<List<Currencies>> GetCurrencyListAsync();
    Task<DatabaseResponseResultDTO<bool>> InsertCurrencyAsync(CurrencyCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrencyAsync(CurrencyUpdateDTO dto);
    Task<Currencies> GetCurrencyByIdAsync(string id);
}
    
