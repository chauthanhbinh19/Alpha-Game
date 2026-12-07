using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardMilitariesGalleryRepository
{
    Task<List<CardMilitaries>> GetCardMilitariesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardMilitariesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardMilitaries>> InsertCardMilitaryGalleryAsync(string userId, string Id, CardMilitaries CardMilitaryFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMilitaryGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMilitariesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardMilitaryGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardMilitaryGalleryAsync(string userId, string cardMilitaryId);
    Task<DatabaseResponseResultDTO<List<(string CardMilitaryId, double CurrentStar)>>> UpdateBatchCurrentStarCardMilitariesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardMilitaries>>> InsertBatchCardMilitariesGalleryAsync(string userId, List<CardMilitaries> cardMilitaries);
    Task<CardMilitaries> GetCardMilitaryCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardMilitaryGalleryPowerAsync(string userId, string Id, CardMilitaries CardMilitaryFromDB);
    Task<CardMilitaries> SumPowerCardMilitariesGalleryAsync(string userId);
}