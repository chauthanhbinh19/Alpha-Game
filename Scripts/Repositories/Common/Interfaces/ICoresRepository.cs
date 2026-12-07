using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICoresRepository
{
    Task<List<string>> GetUniqueCoresIdAsync();
    Task<List<Cores>> GetCoresAsync(string search, string rare, int pageSize, int offset);
    Task<List<Cores>> GetCoresSimpleAsync();
    Task<List<Cores>> GetCoresWithoutLimitAsync();
    Task<int> GetCoresCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Cores>> InsertCoreAsync(Cores entity);
    Task<DatabaseResponseResultDTO<Cores>> UpdateCoreAsync(Cores entity);
    Task<bool> IsCoreDeletedOrInactiveAsync(string id);
    Task<List<Cores>> GetCoresWithPriceAsync(int pageSize, int offset);
    Task<int> GetCoresWithPriceCountAsync();
    Task<Cores> GetCoreByIdAsync(string Id);
    Task<Cores> SumPowerCoresPercentAsync(string userId);
}
