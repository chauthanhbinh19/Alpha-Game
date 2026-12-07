using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardSoldiersGalleryRepository
{
    Task<List<CardSoldiers>> GetCardSoldiersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardSoldiersCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardSoldiers>> InsertCardSoldierGalleryAsync(string userId, string Id, CardSoldiers CardSoldierFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSoldierGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSoldiersGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardSoldierGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardSoldierGalleryAsync(string userId, string cardSoldierId);
    Task<DatabaseResponseResultDTO<List<(string CardSoldierId, double CurrentStar)>>> UpdateBatchCurrentStarCardSoldiersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardSoldiers>>> InsertBatchCardSoldiersGalleryAsync(string userId, List<CardSoldiers> cardSoldiers);
    Task<CardSoldiers> GetCardSoldierCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardSoldierGalleryPowerAsync(string userId, string Id, CardSoldiers CardSoldierFromDB);
    Task<CardSoldiers> SumPowerCardSoldiersGalleryAsync(string userId);
}