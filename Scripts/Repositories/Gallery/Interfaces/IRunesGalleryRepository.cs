using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRunesGalleryRepository
{
    Task<List<Runes>> GetRunesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetRunesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Runes>> InsertRuneGalleryAsync(string userId, string Id, Runes RuneFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRuneGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRunesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarRuneGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarRuneGalleryAsync(string userId, string runeId);
    Task<DatabaseResponseResultDTO<List<(string RuneId, double CurrentStar)>>> UpdateBatchCurrentStarRunesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Runes>>> InsertBatchRunesGalleryAsync(string userId, List<Runes> runes);
    Task<Runes> GetRuneCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRuneGalleryPowerAsync(string userId, string id, Runes RuneFromDB);
    Task<Runes> SumPowerRunesGalleryAsync(string userId);
}