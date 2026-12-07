using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRelicsGalleryService
{
    Task<List<Relics>> GetRelicsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetRelicsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertRelicGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRelicGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRelicsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRelicGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRelicGalleryAsync(string userId, string relicId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRelicsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchRelicsGalleryAsync(string userId, List<Relics> relics);
    Task<Relics> GetRelicCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRelicGalleryPowerAsync(string userId, string Id);
    Task<Relics> SumPowerRelicsGalleryAsync(string userId);
}