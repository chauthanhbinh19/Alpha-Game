using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITalismansGalleryRepository
{
    Task<List<Talismans>> GetTalismansCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetTalismansCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Talismans>> InsertTalismanGalleryAsync(string userId, string Id, Talismans TalismanFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTalismanGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTalismansGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarTalismanGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarTalismanGalleryAsync(string userId, string talismanId);
    Task<DatabaseResponseResultDTO<List<(string TalismanId, double CurrentStar)>>> UpdateBatchCurrentStarTalismansGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Talismans>>> InsertBatchTalismansGalleryAsync(string userId, List<Talismans> talismans);
    Task<Talismans> GetTalismanCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTalismanGalleryPowerAsync(string userId, string Id, Talismans TalismanFromDB);
    Task<Talismans> SumPowerTalismansGalleryAsync(string userId);
}