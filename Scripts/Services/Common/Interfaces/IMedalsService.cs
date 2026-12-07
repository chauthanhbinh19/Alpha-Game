using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMedalsService
{
    Task<List<string>> GetUniqueMedalsIdAsync();
    Task<List<Medals>> GetMedalsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Medals>> GetMedalsSimpleAsync();
    Task<List<Medals>> GetMedalsWithoutLimitAsync();
    Task<int> GetMedalsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertMedalAsync(MedalCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateMedalAsync(MedalUpdateDTO dto);
    Task<bool> IsMedalDeletedOrInactiveAsync(string id);
    Task<List<Medals>> GetMedalsWithPriceAsync(int pageSize, int offset);
    Task<int> GetMedalsWithPriceCountAsync();
    Task<Medals> GetMedalByIdAsync(string Id);
    Task<Medals> SumPowerMedalsPercentAsync(string userId);
}
