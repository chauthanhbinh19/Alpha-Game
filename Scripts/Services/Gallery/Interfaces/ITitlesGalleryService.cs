using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITitlesGalleryService
{
    Task<List<Titles>> GetTitlesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetTitlesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertTitleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTitleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTitlesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarTitleGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarTitleGalleryAsync(string userId, string titleId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarTitlesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchTitlesGalleryAsync(string userId, List<Titles> titles);
    Task<Titles> GetTitleCollectionByIdAsync(string userId, string titleId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTitleGalleryPowerAsync(string userId, string id);
    Task<Titles> SumPowerTitlesGalleryAsync(string userId);
}