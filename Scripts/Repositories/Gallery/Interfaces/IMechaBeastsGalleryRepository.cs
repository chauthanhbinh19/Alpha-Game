using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMechaBeastsGalleryRepository
{
    Task<List<MechaBeasts>> GetMechaBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetMechaBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<MechaBeasts>> InsertMechaBeastGalleryAsync(string userId, string Id, MechaBeasts MechaBeastFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusMechaBeastGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMechaBeastsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarMechaBeastGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarMechaBeastGalleryAsync(string userId, string mechaBeastId);
    Task<DatabaseResponseResultDTO<List<(string MechaBeastId, double CurrentStar)>>> UpdateBatchCurrentStarMechaBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<MechaBeasts>>> InsertBatchMechaBeastsGalleryAsync(string userId, List<MechaBeasts> mechaBeasts);
    Task<MechaBeasts> GetMechaBeastCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateMechaBeastGalleryPowerAsync(string userId, string id, MechaBeasts MechaBeastFromDB);
    Task<MechaBeasts> SumPowerMechaBeastsGalleryAsync(string userId);
}