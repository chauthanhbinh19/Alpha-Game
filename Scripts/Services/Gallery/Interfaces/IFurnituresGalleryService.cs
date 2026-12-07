using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFurnituresGalleryService
{
    Task<List<Furnitures>> GetFurnituresCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetFurnituresCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertFurnitureGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFurnitureGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFurnituresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFurnitureGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFurnitureGalleryAsync(string userId, string furnitureId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFurnituresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchFurnituresGalleryAsync(string userId, List<Furnitures> furnitures);
    Task<Furnitures> GetFurnitureCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureGalleryPowerAsync(string userId, string Id);
    Task<Furnitures> SumPowerFurnituresGalleryAsync(string userId);
}