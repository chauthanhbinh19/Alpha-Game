using System.Collections.Generic;
using System.Threading.Tasks;

public interface IForgesGalleryService
{
    Task<List<Forges>> GetForgesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetForgesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertForgeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusForgeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusForgesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarForgeGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarForgeGalleryAsync(string userId, string forgeId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarForgesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchForgesGalleryAsync(string userId, List<Forges> forges);
    Task<Forges> GetForgeCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateForgeGalleryPowerAsync(string userId, string Id);
    Task<Forges> SumPowerForgesGalleryAsync(string userId);
}