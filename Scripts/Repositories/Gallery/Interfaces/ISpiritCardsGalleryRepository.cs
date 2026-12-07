using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISpiritCardsGalleryRepository
{
    Task<List<SpiritCards>> GetSpiritCardsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSpiritCardsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<SpiritCards>> InsertSpiritCardGalleryAsync(string userId, string Id, SpiritCards SpiritCardFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritCardGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritCardsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarSpiritCardGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarSpiritCardGalleryAsync(string userId, string spiritCardId);
    Task<DatabaseResponseResultDTO<List<(string SpiritCardId, double CurrentStar)>>> UpdateBatchCurrentStarSpiritCardsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<SpiritCards>>> InsertBatchSpiritCardsGalleryAsync(string userId, List<SpiritCards> spiritCards);
    Task<SpiritCards> GetSpiritCardCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSpiritCardGalleryPowerAsync(string userId, string Id, SpiritCards SpiritCardFromDB);
    Task<SpiritCards> SumPowerSpiritCardsGalleryAsync(string userId);
}