using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISpiritBeastsGalleryRepository
{
    Task<List<SpiritBeasts>> GetSpiritBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetSpiritBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<SpiritBeasts>> InsertSpiritBeastGalleryAsync(string userId, string Id, SpiritBeasts SpiritBeastFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritBeastGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritBeastsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarSpiritBeastGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarSpiritBeastGalleryAsync(string userId, string spiritBeastId);
    Task<DatabaseResponseResultDTO<List<(string SpiritBeastId, double CurrentStar)>>> UpdateBatchCurrentStarSpiritBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<SpiritBeasts>>> InsertBatchSpiritBeastsGalleryAsync(string userId, List<SpiritBeasts> spiritBeasts);
    Task<SpiritBeasts> GetSpiritBeastCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastGalleryPowerAsync(string userId, string id, SpiritBeasts SpiritBeastFromDB);
    Task<SpiritBeasts> SumPowerSpiritBeastsGalleryAsync(string userId);
}