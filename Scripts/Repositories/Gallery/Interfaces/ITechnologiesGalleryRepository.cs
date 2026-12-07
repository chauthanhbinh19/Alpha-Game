using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITechnologiesGalleryRepository
{
    Task<List<Technologies>> GetTechnologiesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetTechnologiesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Technologies>> InsertTechnologyGalleryAsync(string userId, string Id, Technologies TechnologyFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTechnologyGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTechnologiesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarTechnologyGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarTechnologyGalleryAsync(string userId, string technologyId);
    Task<DatabaseResponseResultDTO<List<(string TechnologyId, double CurrentStar)>>> UpdateBatchCurrentStarTechnologiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Technologies>>> InsertBatchTechnologiesGalleryAsync(string userId, List<Technologies> technologies);
    Task<Technologies> GetTechnologyCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTechnologyGalleryPowerAsync(string userId, string id, Technologies TechnologyFromDB);
    Task<Technologies> SumPowerTechnologiesGalleryAsync(string userId);
}