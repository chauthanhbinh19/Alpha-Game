using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardColonelsGalleryRepository
{
    Task<List<CardColonels>> GetCardColonelsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardColonelsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardColonels>> InsertCardColonelGalleryAsync(string userId, string Id, CardColonels CardColonelFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardColonelGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardColonelsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardColonelGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardColonelGalleryAsync(string userId, string cardColonelId);
    Task<DatabaseResponseResultDTO<List<(string CardColonelId, double CurrentStar)>>> UpdateBatchCurrentStarCardColonelsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardColonels>>> InsertBatchCardColonelsGalleryAsync(string userId, List<CardColonels> cardColonels);
    Task<CardColonels> GetCardColonelCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardColonelGalleryPowerAsync(string userId, string Id, CardColonels CardColonelFromDB);
    Task<CardColonels> SumPowerCardColonelsGalleryAsync(string userId);
}