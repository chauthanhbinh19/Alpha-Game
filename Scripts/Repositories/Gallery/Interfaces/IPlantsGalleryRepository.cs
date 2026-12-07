using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPlantsGalleryRepository
{
    Task<List<Plants>> GetPlantsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetPlantsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Plants>> InsertPlantGalleryAsync(string userId, string Id, Plants PlantFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPlantGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPlantsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarPlantGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarPlantGalleryAsync(string userId, string plantId);
    Task<DatabaseResponseResultDTO<List<(string PlantId, double CurrentStar)>>> UpdateBatchCurrentStarPlantsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Plants>>> InsertBatchPlantsGalleryAsync(string userId, List<Plants> plants);
    Task<Plants> GetPlantCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePlantGalleryPowerAsync(string userId, string id, Plants PlantFromDB);
    Task<Plants> SumPowerPlantsGalleryAsync(string userId);
}