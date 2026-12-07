using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMedalsGalleryService
{
    Task<List<Medals>> GetMedalsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetMedalsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertMedalGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusMedalGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMedalsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMedalGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMedalGalleryAsync(string userId, string medalId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMedalsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchMedalsGalleryAsync(string userId, List<Medals> medals);
    Task<Medals> GetMedalCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateMedalGalleryPowerAsync(string userId, string id);
    Task<Medals> SumPowerMedalsGalleryAsync(string userId);
}