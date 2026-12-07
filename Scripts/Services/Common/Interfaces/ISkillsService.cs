using System.Collections.Generic;
using System.Threading.Tasks;
public interface ISkillsService
{
    Task<List<string>> GetUniqueSkillsTypesAsync();
    Task<List<string>> GetUniqueSkillsIdAsync();
    Task<List<Skills>> GetSkillsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Skills>> GetSkillsSimpleAsync();
    Task<List<Skills>> GetSkillsWithoutLimitAsync();
    Task<int> GetSkillsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSkillAsync(SkillCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateSkillAsync(SkillUpdateDTO dto);
    Task<bool> IsSkillDeletedOrInactiveAsync(string id);
    Task<List<Skills>> GetSkillsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetSkillsWithPriceCountAsync(string type);
    Task<Skills> GetSkillByIdAsync(string Id);
    Task<Skills> SumPowerSkillsPercentAsync(string userId);
}
