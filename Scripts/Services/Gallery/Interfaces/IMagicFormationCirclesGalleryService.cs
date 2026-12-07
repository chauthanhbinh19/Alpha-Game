using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMagicFormationCirclesGalleryService
{
    Task<List<MagicFormationCircles>> GetMagicFormationCirclesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetMagicFormationCirclesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertMagicFormationCircleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusMagicFormationCircleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMagicFormationCirclesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMagicFormationCircleGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMagicFormationCircleGalleryAsync(string userId, string magicFormationCircleId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMagicFormationCirclesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchMagicFormationCirclesGalleryAsync(string userId, List<MagicFormationCircles> magicFormationCircles);
    Task<MagicFormationCircles> GetMagicFormationCircleCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateMagicFormationCircleGalleryPowerAsync(string userId, string Id);
    Task<MagicFormationCircles> SumPowerMagicFormationCirclesGalleryAsync(string userId);
}