using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardSoldiersGalleryService
{
    Task<List<CardSoldiers>> GetCardSoldiersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardSoldiersCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardSoldierGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSoldierGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSoldiersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardSoldierGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardSoldierGalleryAsync(string userId, string cardSoldierId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardSoldiersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardSoldiersGalleryAsync(string userId, List<CardSoldiers> cardSoldiers);
    Task<CardSoldiers> GetCardSoldierCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardSoldierGalleryPowerAsync(string userId, string Id);
    Task<CardSoldiers> SumPowerCardSoldiersGalleryAsync(string userId);
}