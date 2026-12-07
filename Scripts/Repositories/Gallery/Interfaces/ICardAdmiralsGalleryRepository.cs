using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardAdmiralsGalleryRepository
{
    Task<List<CardAdmirals>> GetCardAdmiralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardAdmiralsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardAdmirals>> InsertCardAdmiralGalleryAsync(string userId, string Id, CardAdmirals CardAdmiralFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardAdmiralGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardAdmiralsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardAdmiralGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardAdmiralGalleryAsync(string userId, string cardAdmiralId);
    Task<DatabaseResponseResultDTO<List<(string CardAdmiralId, double CurrentStar)>>> UpdateBatchCurrentStarCardAdmiralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardAdmirals>>> InsertBatchCardAdmiralsGalleryAsync(string userId, List<CardAdmirals> cardAdmirals);
    Task<CardAdmirals> GetCardAdmiralCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardAdmiralGalleryPowerAsync(string userId, string Id, CardAdmirals CardAdmiralFromDB);
    Task<CardAdmirals> SumPowerCardAdmiralsGalleryAsync(string userId);
}