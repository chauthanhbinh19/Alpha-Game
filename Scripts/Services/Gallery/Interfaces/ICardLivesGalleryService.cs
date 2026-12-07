using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardLivesGalleryService
{
    Task<List<CardLives>> GetCardLivesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardLivesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardLifeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardLifeGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardLivesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardLifeGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardLifeGalleryAsync(string userId, string cardLiveId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardLivesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardLivesGalleryAsync(string userId, List<CardLives> cardLives);
    Task<CardLives> GetCardLifeCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardLifeGalleryPowerAsync(string userId, string Id);
    Task<CardLives> SumPowerCardLivesGalleryAsync(string userId);
}