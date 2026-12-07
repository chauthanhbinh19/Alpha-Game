using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAchievementsRepository
{
    Task<List<Achievements>> GetAchievementsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Achievements>> GetAchievementsSimpleAsync();
    Task<List<Achievements>> GetAchievementsWithoutLimitAsync();
    Task<int> GetAchievementsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Achievements>> InsertAchievementAsync(Achievements entity);
    Task<DatabaseResponseResultDTO<Achievements>> UpdateAchievementAsync(Achievements entity);
    Task<bool> IsAchievementDeletedOrInactiveAsync(string id);
    Task<Achievements> GetAchievementByIdAsync(string id);
    Task<List<Achievements>> GetAchievementsWithPriceAsync(int pageSize, int offset);
    Task<int> GetAchievementsWithPriceCountAsync();
    Task<Achievements> SumPowerAchievementsPercentAsync(string userId);
}