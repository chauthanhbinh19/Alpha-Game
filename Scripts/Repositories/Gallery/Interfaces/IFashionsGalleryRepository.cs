using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFashionsGalleryRepository
{
    Task<List<Fashions>> GetFashionsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetFashionsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Fashions>> InsertFashionGalleryAsync(string userId, string Id, Fashions FashionFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusFashionGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFashionsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarFashionGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarFashionGalleryAsync(string userId, string fashionId);
    Task<DatabaseResponseResultDTO<List<(string FashionId, double CurrentStar)>>> UpdateBatchCurrentStarFashionsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Fashions>>> InsertBatchFashionsGalleryAsync(string userId, List<Fashions> fashions);
    Task<Fashions> GetFashionCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateFashionGalleryPowerAsync(string userId, string Id, Fashions FashionFromDB);
    Task<Fashions> SumPowerFashionsGalleryAsync(string userId);
}