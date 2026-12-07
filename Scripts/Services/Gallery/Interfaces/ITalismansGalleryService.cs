using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITalismansGalleryService
{
    Task<List<Talismans>> GetTalismansCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetTalismansCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertTalismanGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTalismanGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTalismansGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTalismanGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTalismanGalleryAsync(string userId, string talismanId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTalismansGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchTalismansGalleryAsync(string userId, List<Talismans> talismans);
    Task<Talismans> GetTalismanCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTalismanGalleryPowerAsync(string userId, string Id);
    Task<Talismans> SumPowerTalismansGalleryAsync(string userId);
}