using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAchievementsService
{
    Task<List<Achievements>> GetAchievementsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Achievements>> GetAchievementsSimpleAsync();
    Task<List<Achievements>> GetAchievementsWithoutLimitAsync();
    Task<int> GetAchievementsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertAchievementAsync(AchievementCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateAchievementAsync(AchievementUpdateDTO dto);
    Task<bool> IsAchievementDeletedOrInactiveAsync(string id);
    Task<Achievements> GetAchievementByIdAsync(string id);
    Task<List<Achievements>> GetAchievementsWithPriceAsync(int pageSize, int offset);
    Task<int> GetAchievementsWithPriceCountAsync();
    Task<Achievements> SumPowerAchievementsPercentAsync(string userId);
}