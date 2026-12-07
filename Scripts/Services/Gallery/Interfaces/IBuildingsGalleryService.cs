using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBuildingsGalleryService
{
    Task<List<Buildings>> GetBuildingsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetBuildingsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBuildingGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBuildingGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBuildingsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBuildingGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBuildingGalleryAsync(string userId, string buildingId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBuildingsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchBuildingsGalleryAsync(string userId, List<Buildings> buildings);
    Task<Buildings> GetBuildingCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBuildingGalleryPowerAsync(string userId, string Id);
    Task<Buildings> SumPowerBuildingsGalleryAsync(string userId);
}