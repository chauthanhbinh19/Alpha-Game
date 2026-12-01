using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAlchemiesService
{
    Task<List<string>> GetUniqueAlchemiesTypesAsync();
    Task<List<string>> GetUniqueAlchemiesIdAsync();
    Task<List<Alchemies>> GetAlchemiesAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Alchemies>> GetAlchemiesSimpleAsync();
    Task<List<Alchemies>> GetAlchemiesWithoutLimitAsync();
    Task<int> GetAlchemiesCountAsync(string search, string type, string rare);
    Task<InsertOrUpdateResult<bool>> InsertAlchemyAsync(AlchemyCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateAlchemyAsync(AlchemyUpdateDTO dto);
    Task<bool> IsAlchemyDeletedOrInactiveAsync(string id);
    Task<List<Alchemies>> GetAlchemiesWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetAlchemiesWithPriceCountAsync(string type);
    Task<Alchemies> GetAlchemyByIdAsync(string id);
    Task<Alchemies> SumPowerAlchemiesPercentAsync(string userId);
}