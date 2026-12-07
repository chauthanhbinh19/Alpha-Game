using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFoodsGalleryService
{
    Task<List<Foods>> GetFoodsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetFoodsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertFoodGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFoodGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFoodsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFoodGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFoodGalleryAsync(string userId, string foodId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFoodsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchFoodsGalleryAsync(string userId, List<Foods> foods);
    Task<Foods> GetFoodCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFoodGalleryPowerAsync(string userId, string id);
    Task<Foods> SumPowerFoodsGalleryAsync(string userId);
}