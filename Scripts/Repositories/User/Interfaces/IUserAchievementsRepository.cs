using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserAchievementsRepository
{
    Task<List<Achievements>> GetUserAchievementsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserArchievementsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Achievements>> InsertOrUpdateUserAchievementAsync(string userId, Achievements achievement);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Achievements>>> InsertOrUpdateUserAchievementsBatchAsync(string userId, List<Achievements> achievements);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementLevelAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementStarAsync(string userId, Achievements achievement);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementQuantityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAchievementAffinityAsync(string userId, Achievements achievement, List<RecipeItemDetailDTO> totalDeductions);
    Task<Achievements> GetUserAchievementByIdAsync(string userId, string id);
    Task<Achievements> SumPowerUserAchievementsAsync(string userId);
}
