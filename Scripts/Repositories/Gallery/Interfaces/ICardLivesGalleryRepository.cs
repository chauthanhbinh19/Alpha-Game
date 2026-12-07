using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardLivesGalleryRepository
{
    Task<List<CardLives>> GetCardLivesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardLivesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardLives>> InsertCardLifeGalleryAsync(string userId, string Id, CardLives CardLifeFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardLifeGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardLivesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardLifeGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardLifeGalleryAsync(string userId, string cardLiveId);
    Task<DatabaseResponseResultDTO<List<(string CardLifeId, double CurrentStar)>>> UpdateBatchCurrentStarCardLivesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardLives>>> InsertBatchCardLivesGalleryAsync(string userId, List<CardLives> cardLives);
    Task<CardLives> GetCardLifeCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardLifeGalleryPowerAsync(string userId, string Id, CardLives CardLifeFromDB);
    Task<CardLives> SumPowerCardLivesGalleryAsync(string userId);
}