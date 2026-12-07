using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBadgesService
{
    Task<List<Badges>> GetUserBadgesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserBadgesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBadgeAsync(string userId, Badges badge);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBadgesBatchAsync(string userId, List<Badges> badges);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeLevelAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeStarAsync(string userId, Badges badge);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeQuantityAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBadgeAffinityAsync(string userId, Badges badge, List<RecipeItemDetailDTO> totalDeductions);
    Task<Badges> GetUserBadgeByIdAsync(string userId, string Id);
    Task<Badges> SumPowerUserBadgesAsync(string userId);
}