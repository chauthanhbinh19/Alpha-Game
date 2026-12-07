using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRunesGalleryService
{
    Task<List<Runes>> GetRunesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetRunesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertRuneGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRuneGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRunesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRuneGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRuneGalleryAsync(string userId, string runeId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRunesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchRunesGalleryAsync(string userId, List<Runes> runes);
    Task<Runes> GetRuneCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRuneGalleryPowerAsync(string userId, string id);
    Task<Runes> SumPowerRunesGalleryAsync(string userId);
}