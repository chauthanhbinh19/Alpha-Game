using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFoodsGalleryRepository
{
    Task<List<Foods>> GetFoodsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetFoodsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Foods>> InsertFoodGalleryAsync(string userId, string Id, Foods FoodFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFoodGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFoodsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarFoodGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarFoodGalleryAsync(string userId, string foodId);
    Task<DatabaseResponseResultDTO<List<(string FoodId, double CurrentStar)>>> UpdateBatchCurrentStarFoodsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Foods>>> InsertBatchFoodsGalleryAsync(string userId, List<Foods> foods);
    Task<Foods> GetFoodCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFoodGalleryPowerAsync(string userId, string id, Foods FoodFromDB);
    Task<Foods> SumPowerFoodsGalleryAsync(string userId);
}