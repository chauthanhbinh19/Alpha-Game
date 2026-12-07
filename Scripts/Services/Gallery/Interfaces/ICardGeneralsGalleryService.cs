using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardGeneralsGalleryService
{
    Task<List<CardGenerals>> GetCardGeneralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardGeneralsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardGeneralGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardGeneralGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardGeneralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardGeneralGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardGeneralGalleryAsync(string userId, string cardGeneralId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardGeneralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardGeneralsGalleryAsync(string userId, List<CardGenerals> cardGenerals);
    Task<CardGenerals> GetCardGeneralCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardGeneralGalleryPowerAsync(string userId, string Id);
    Task<CardGenerals> SumPowerCardGeneralsGalleryAsync(string userId);
}