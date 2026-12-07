using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISpiritBeastsGalleryService
{
    Task<List<SpiritBeasts>> GetSpiritBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetSpiritBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritBeastGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSpiritBeastGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSpiritBeastGalleryAsync(string userId, string spiritBeastId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSpiritBeastsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchSpiritBeastsGalleryAsync(string userId, List<SpiritBeasts> spiritBeasts);
    Task<SpiritBeasts> GetSpiritBeastCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastGalleryPowerAsync(string userId, string id);
    Task<SpiritBeasts> SumPowerSpiritBeastsGalleryAsync(string userId);
}