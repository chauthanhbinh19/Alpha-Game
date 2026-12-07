using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardCaptainsGalleryRepository
{
    Task<List<CardCaptains>> GetCardCaptainsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardCaptainsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardCaptains>> InsertCardCaptainGalleryAsync(string userId, string Id, CardCaptains CardCaptainFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardCaptainGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardCaptainsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardCaptainGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardCaptainGalleryAsync(string userId, string cardCaptainId);
    Task<DatabaseResponseResultDTO<List<(string CardCaptainId, double CurrentStar)>>> UpdateBatchCurrentStarCardCaptainsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardCaptains>>> InsertBatchCardCaptainsGalleryAsync(string userId, List<CardCaptains> cardCaptains);
    Task<CardCaptains> GetCardCaptainCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardCaptainGalleryPowerAsync(string userId, string Id, CardCaptains CardCaptainFromDB);
    Task<CardCaptains> SumPowerCardCaptainsGalleryAsync(string userId);
}