using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBadgesGalleryRepository
{
    Task<List<Badges>> GetBadgesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetBadgesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Badges>> InsertBadgeGalleryAsync(string userId, string Id, Badges BadgeFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBadgeGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBadgesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarBadgeGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarBadgeGalleryAsync(string userId, string badgeId);
    Task<DatabaseResponseResultDTO<List<(string BadgeId, double CurrentStar)>>> UpdateBatchCurrentStarBadgesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Badges>>> InsertBatchBadgesGalleryAsync(string userId, List<Badges> badges);
    Task<Badges> GetBadgeCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBadgeGalleryPowerAsync(string userId, string id, Badges BadgeFromDB);
    Task<Badges> SumPowerBadgesGalleryAsync(string userId);
}