using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBordersGalleryService
{
    Task<List<Borders>> GetBordersCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetBordersCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBorderGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBorderGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBordersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBorderGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBorderGalleryAsync(string userId, string borderId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBordersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchBordersGalleryAsync(string userId, List<Borders> borders);
    Task<Borders> GetBorderCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBorderGalleryPowerAsync(string userId, string id);
    Task<Borders> SumPowerBordersGalleryAsync(string userId);
}