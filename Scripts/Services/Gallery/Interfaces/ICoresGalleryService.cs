using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICoresGalleryService
{
    Task<List<Cores>> GetCoresCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetCoresCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCoreGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCoreGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCoresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCoreGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCoreGalleryAsync(string userId, string coreId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCoresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCoresGalleryAsync(string userId, List<Cores> cores);
    Task<Cores> GetCoreCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCoreGalleryPowerAsync(string userId, string id);
    Task<Cores> SumPowerCoresGalleryAsync(string userId);
}