using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPuppetsGalleryService
{
    Task<List<Puppets>> GetPuppetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetPuppetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertPuppetGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPuppetGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPuppetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPuppetGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPuppetGalleryAsync(string userId, string puppetId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPuppetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchPuppetsGalleryAsync(string userId, List<Puppets> puppets);
    Task<Puppets> GetPuppetCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePuppetGalleryPowerAsync(string userId, string Id);
    Task<Puppets> SumPowerPuppetsGalleryAsync(string userId);
}