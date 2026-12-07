using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITechnologiesGalleryService
{
    Task<List<Technologies>> GetTechnologiesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetTechnologiesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertTechnologyGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTechnologyGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTechnologiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTechnologyGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTechnologyGalleryAsync(string userId, string technologyId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTechnologiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchTechnologiesGalleryAsync(string userId, List<Technologies> technologies);
    Task<Technologies> GetTechnologyCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTechnologyGalleryPowerAsync(string userId, string id);
    Task<Technologies> SumPowerTechnologiesGalleryAsync(string userId);
}