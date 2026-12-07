using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBadgesGalleryService
{
    Task<List<Badges>> GetBadgesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetBadgesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBadgeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBadgeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBadgesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBadgeGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBadgeGalleryAsync(string userId, string badgeId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBadgesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchBadgesGalleryAsync(string userId, List<Badges> badges);
    Task<Badges> GetBadgeCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBadgeGalleryPowerAsync(string userId, string id);
    Task<Badges> SumPowerBadgesGalleryAsync(string userId);
}