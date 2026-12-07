using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBeveragesGalleryService
{
    Task<List<Beverages>> GetBeveragesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetBeveragesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBeverageGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBeverageGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBeveragesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBeverageGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBeverageGalleryAsync(string userId, string beverageId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBeveragesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchBeveragesGalleryAsync(string userId, List<Beverages> beverages);
    Task<Beverages> GetBeverageCollectionByIdAsync(string userId, string beverageId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBeverageGalleryPowerAsync(string userId, string id);
    Task<Beverages> SumPowerBeveragesGalleryAsync(string userId);
}