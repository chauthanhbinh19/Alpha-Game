using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardGeneralsGalleryRepository
{
    Task<List<CardGenerals>> GetCardGeneralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardGeneralsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardGenerals>> InsertCardGeneralGalleryAsync(string userId, string Id, CardGenerals CardGeneralFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardGeneralGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardGeneralsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardGeneralGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardGeneralGalleryAsync(string userId, string cardGeneralId);
    Task<DatabaseResponseResultDTO<List<(string CardGeneralId, double CurrentStar)>>> UpdateBatchCurrentStarCardGeneralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardGenerals>>> InsertBatchCardGeneralsGalleryAsync(string userId, List<CardGenerals> cardGenerals);
    Task<CardGenerals> GetCardGeneralCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardGeneralGalleryPowerAsync(string userId, string Id, CardGenerals CardGeneralFromDB);
    Task<CardGenerals> SumPowerCardGeneralsGalleryAsync(string userId);
}