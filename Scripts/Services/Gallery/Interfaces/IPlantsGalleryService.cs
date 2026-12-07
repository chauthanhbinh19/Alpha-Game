using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPlantsGalleryService
{
    Task<List<Plants>> GetPlantsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetPlantsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertPlantGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPlantGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPlantsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPlantGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPlantGalleryAsync(string userId, string plantId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPlantsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchPlantsGalleryAsync(string userId, List<Plants> plants);
    Task<Plants> GetPlantCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePlantGalleryPowerAsync(string userId, string id);
    Task<Plants> SumPowerPlantsGalleryAsync(string userId);
}