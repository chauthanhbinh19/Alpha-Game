using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMechaBeastsGalleryService
{
    Task<List<MechaBeasts>> GetMechaBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetMechaBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertMechaBeastGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusMechaBeastGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMechaBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMechaBeastGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMechaBeastGalleryAsync(string userId, string mechaBeastId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMechaBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchMechaBeastsGalleryAsync(string userId, List<MechaBeasts> mechaBeasts);
    Task<MechaBeasts> GetMechaBeastCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateMechaBeastGalleryPowerAsync(string userId, string id);
    Task<MechaBeasts> SumPowerMechaBeastsGalleryAsync(string userId);
}