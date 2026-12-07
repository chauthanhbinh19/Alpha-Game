using System.Collections.Generic;
using System.Threading.Tasks;

public interface ITitlesGalleryRepository
{
    Task<List<Titles>> GetTitlesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetTitlesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Titles>> InsertTitleGalleryAsync(string userId, string Id, Titles TitleFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusTitleGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusTitlesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarTitleGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarTitleGalleryAsync(string userId, string titleId);
    Task<DatabaseResponseResultDTO<List<(string TitleId, double CurrentStar)>>> UpdateBatchCurrentStarTitlesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Titles>>> InsertBatchTitlesGalleryAsync(string userId, List<Titles> titles);
    Task<Titles> GetTitleCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTitleGalleryPowerAsync(string userId, string id, Titles TitleFromDB);
    Task<Titles> SumPowerTitlesGalleryAsync(string userId);
}