using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRelicsGalleryRepository
{
    Task<List<Relics>> GetRelicsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetRelicsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Relics>> InsertRelicGalleryAsync(string userId, string Id, Relics RelicFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRelicGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRelicsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarRelicGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarRelicGalleryAsync(string userId, string relicId);
    Task<DatabaseResponseResultDTO<List<(string RelicId, double CurrentStar)>>> UpdateBatchCurrentStarRelicsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Relics>>> InsertBatchRelicsGalleryAsync(string userId, List<Relics> relics);
    Task<Relics> GetRelicCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRelicGalleryPowerAsync(string userId, string Id, Relics RelicFromDB);
    Task<Relics> SumPowerRelicsGalleryAsync(string userId);
}