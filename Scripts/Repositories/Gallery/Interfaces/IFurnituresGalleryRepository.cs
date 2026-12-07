using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFurnituresGalleryRepository
{
    Task<List<Furnitures>> GetFurnituresCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetFurnituresCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Furnitures>> InsertFurnitureGalleryAsync(string userId, string Id, Furnitures FurnitureFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFurnitureGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFurnituresGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarFurnitureGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarFurnitureGalleryAsync(string userId, string furnitureId);
    Task<DatabaseResponseResultDTO<List<(string FurnitureId, double CurrentStar)>>> UpdateBatchCurrentStarFurnituresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Furnitures>>> InsertBatchFurnituresGalleryAsync(string userId, List<Furnitures> furnitures);
    Task<Furnitures> GetFurnitureCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureGalleryPowerAsync(string userId, string Id, Furnitures FurnitureFromDB);
    Task<Furnitures> SumPowerFurnituresGalleryAsync(string userId);
}