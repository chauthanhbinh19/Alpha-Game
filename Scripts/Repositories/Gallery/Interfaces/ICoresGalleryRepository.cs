using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICoresGalleryRepository
{
    Task<List<Cores>> GetCoresCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetCoresCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Cores>> InsertCoreGalleryAsync(string userId, string Id, Cores CoreFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCoreGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCoresGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCoreGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCoreGalleryAsync(string userId, string coreId);
    Task<DatabaseResponseResultDTO<List<(string CoreId, double CurrentStar)>>> UpdateBatchCurrentStarCoresGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Cores>>> InsertBatchCoresGalleryAsync(string userId, List<Cores> cores);
    Task<Cores> GetCoreCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCoreGalleryPowerAsync(string userId, string id, Cores CoreFromDB);
    Task<Cores> SumPowerCoresGalleryAsync(string userId);
}