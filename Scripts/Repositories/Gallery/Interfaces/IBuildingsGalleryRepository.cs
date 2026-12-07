using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBuildingsGalleryRepository
{
    Task<List<Buildings>> GetBuildingsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetBuildingsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Buildings>> InsertBuildingGalleryAsync(string userId, string Id, Buildings BuildingFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBuildingGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBuildingsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarBuildingGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarBuildingGalleryAsync(string userId, string buildingId);
    Task<DatabaseResponseResultDTO<List<(string BuildingId, double CurrentStar)>>> UpdateBatchCurrentStarBuildingsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Buildings>>> InsertBatchBuildingsGalleryAsync(string userId, List<Buildings> buildings);
    Task<Buildings> GetBuildingCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBuildingGalleryPowerAsync(string userId, string Id, Buildings BuildingFromDB);
    Task<Buildings> SumPowerBuildingsGalleryAsync(string userId);
}