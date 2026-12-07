using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBordersGalleryRepository
{
    Task<List<Borders>> GetBordersCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetBordersCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Borders>> InsertBorderGalleryAsync(string userId, string Id, Borders BorderFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBorderGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBordersGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarBorderGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarBorderGalleryAsync(string userId, string borderId);
    Task<DatabaseResponseResultDTO<List<(string BorderId, double CurrentStar)>>> UpdateBatchCurrentStarBordersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Borders>>> InsertBatchBordersGalleryAsync(string userId, List<Borders> borders);
    Task<Borders> GetBorderCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBorderGalleryPowerAsync(string userId, string id, Borders BorderFromDB);
    Task<Borders> SumPowerBordersGalleryAsync(string userId);
}