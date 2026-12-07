using System.Collections.Generic;
using System.Threading.Tasks;

public interface IForgesService
{
    Task<List<string>> GetUniqueForgesTypesAsync();
    Task<List<string>> GetUniqueForgesIdAsync();
    Task<List<Forges>> GetForgesAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Forges>> GetForgesSimpleAsync();
    Task<List<Forges>> GetForgesWithoutLimitAsync();
    Task<int> GetForgesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertForgeAsync(ForgeCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateForgeAsync(ForgeUpdateDTO dto);
    Task<bool> IsForgeDeletedOrInactiveAsync(string id);
    Task<List<Forges>> GetForgesWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetForgesWithPriceCountAsync(string type);
    Task<Forges> GetForgeByIdAsync(string Id);
    Task<Forges> SumPowerForgesPercentAsync(string userId);
}
