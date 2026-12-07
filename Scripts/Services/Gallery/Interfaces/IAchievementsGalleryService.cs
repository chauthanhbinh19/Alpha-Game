using System.Collections.Generic;
using System.Threading.Tasks;
public interface IAchievementsGalleryService
{
    Task<List<Achievements>> GetAchievementsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetAchievementsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertAchievementGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAchievementGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAchievementsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAchievementGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAchievementGalleryAsync(string userId, string achievementId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAchievementsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchAchievementsGalleryAsync(string userId, List<Achievements> achievements);
    Task<Achievements> GetAchievementCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAchievementGalleryPowerAsync(string userId, string id, Achievements AchievementFromDB);
    Task<Achievements> SumPowerAchievementsGalleryAsync(string userId);
}