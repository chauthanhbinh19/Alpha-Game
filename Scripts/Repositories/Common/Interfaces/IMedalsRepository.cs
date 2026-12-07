using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMedalsRepository
{
    Task<List<string>> GetUniqueMedalsIdAsync();
    Task<List<Medals>> GetMedalsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Medals>> GetMedalsSimpleAsync();
    Task<List<Medals>> GetMedalsWithoutLimitAsync();
    Task<int> GetMedalsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Medals>> InsertMedalAsync(Medals entity);
    Task<DatabaseResponseResultDTO<Medals>> UpdateMedalAsync(Medals entity);
    Task<bool> IsMedalDeletedOrInactiveAsync(string id);
    Task<List<Medals>> GetMedalsWithPriceAsync(int pageSize, int offset);
    Task<int> GetMedalsWithPriceCountAsync();
    Task<Medals> GetMedalByIdAsync(string Id);
    Task<Medals> SumPowerMedalsPercentAsync(string userId);
}
