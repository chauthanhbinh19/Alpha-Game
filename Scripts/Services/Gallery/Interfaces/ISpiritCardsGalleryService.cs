using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISpiritCardsGalleryService
{
    Task<List<SpiritCards>> GetSpiritCardsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSpiritCardsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSpiritCardGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritCardGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritCardsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSpiritCardGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSpiritCardGalleryAsync(string userId, string spiritCardId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSpiritCardsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchSpiritCardsGalleryAsync(string userId, List<SpiritCards> spiritCards);
    Task<SpiritCards> GetSpiritCardCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSpiritCardGalleryPowerAsync(string userId, string Id);
    Task<SpiritCards> SumPowerSpiritCardsGalleryAsync(string userId);
}