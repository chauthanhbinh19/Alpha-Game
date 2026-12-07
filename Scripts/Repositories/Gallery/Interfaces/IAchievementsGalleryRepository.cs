using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAchievementsGalleryRepository
{
    Task<List<Achievements>> GetAchievementsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetAchievementsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Achievements>> InsertAchievementGalleryAsync(string userId, string Id, Achievements AchievementFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAchievementGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAchievementsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarAchievementGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarAchievementGalleryAsync(string userId, string achievementId);
    Task<DatabaseResponseResultDTO<List<(string AchievementId, double CurrentStar)>>> UpdateBatchCurrentStarAchievementsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Achievements>>> InsertBatchAchievementsGalleryAsync(string userId, List<Achievements> achievements);
    Task<Achievements> GetAchievementCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAchievementGalleryPowerAsync(string userId, string id, Achievements AchievementFromDB);
    Task<Achievements> SumPowerAchievementsGalleryAsync(string userId);
}