using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardColonelsGalleryService
{
    Task<List<CardColonels>> GetCardColonelsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardColonelsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardColonelGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardColonelGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardColonelsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardColonelGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardColonelGalleryAsync(string userId, string cardColonelId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardColonelsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardColonelsGalleryAsync(string userId, List<CardColonels> cardColonels);
    Task<CardColonels> GetCardColonelCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardColonelGalleryPowerAsync(string userId, string Id);
    Task<CardColonels> SumPowerCardColonelsGalleryAsync(string userId);
}