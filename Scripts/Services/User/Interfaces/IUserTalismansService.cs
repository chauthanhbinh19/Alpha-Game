using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserTalismansService
{
    Task<List<Talismans>> GetUserTalismansAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserTalismansCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTalismanAsync(string userId, Talismans talisman);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTalismansBatchAsync(string userId, List<Talismans> talismans);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanLevelAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanStarAsync(string userId, Talismans talisman);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanQuantityAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTalismanAffinityAsync(string userId, Talismans talisman, List<RecipeItemDetailDTO> totalDeductions);
    Task<Talismans> GetUserTalismanByIdAsync(string userId, string Id);
    Task<Talismans> SumPowerUserTalismansAsync(string userId);

}