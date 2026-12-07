using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardMonstersGalleryService
{
    Task<List<CardMonsters>> GetCardMonstersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardMonstersCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardMonsterGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMonsterGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMonstersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardMonsterGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardMonsterGalleryAsync(string userId, string cardMonsterId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardMonstersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardMonstersGalleryAsync(string userId, List<CardMonsters> cardMonsters);
    Task<CardMonsters> GetCardMonsterCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardMonsterGalleryPowerAsync(string userId, string Id);
    Task<CardMonsters> SumPowerCardMonstersGalleryAsync(string userId);
}