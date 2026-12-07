using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardMilitariesGalleryService
{
    Task<List<CardMilitaries>> GetCardMilitariesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardMilitariesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardMilitaryGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMilitaryGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMilitariesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardMilitaryGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardMilitaryGalleryAsync(string userId, string cardMilitaryId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardMilitariesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardMilitariesGalleryAsync(string userId, List<CardMilitaries> cardMilitaries);
    Task<CardMilitaries> GetCardMilitaryCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardMilitaryGalleryPowerAsync(string userId, string Id);
    Task<CardMilitaries> SumPowerCardMilitariesGalleryAsync(string userId);
}