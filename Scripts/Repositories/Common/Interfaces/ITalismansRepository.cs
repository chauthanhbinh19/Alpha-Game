using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITalismansRepository
{
    Task<List<string>> GetUniqueTalismansTypesAsync();
    Task<List<string>> GetUniqueTalismansIdAsync();
    Task<List<Talismans>> GetTalismansAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Talismans>> GetTalismansSimpleAsync();
    Task<List<Talismans>> GetTalismansWithoutLimitAsync();
    Task<int> GetTalismansCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Talismans>> InsertTalismanAsync(Talismans entity);
    Task<DatabaseResponseResultDTO<Talismans>> UpdateTalismanAsync(Talismans entity);
    Task<bool> IsTalismanDeletedOrInactiveAsync(string id);
    Task<List<Talismans>> GetTalismansWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetTalismansWithPriceCountAsync(string type);
    Task<Talismans> GetTalismanByIdAsync(string Id);
    Task<Talismans> SumPowerTalismansPercentAsync(string userId);
}
