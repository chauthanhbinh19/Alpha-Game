using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFashionsGalleryService
{
    Task<List<Fashions>> GetFashionsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetFashionsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertFashionGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFashionGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFashionsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFashionGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFashionGalleryAsync(string userId, string fashionId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFashionsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchFashionsGalleryAsync(string userId, List<Fashions> fashions);
    Task<Fashions> GetFashionCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFashionGalleryPowerAsync(string userId, string Id);
    Task<Fashions> SumPowerFashionsGalleryAsync(string userId);
}