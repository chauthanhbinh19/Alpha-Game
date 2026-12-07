using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardMonstersGalleryRepository
{
    Task<List<CardMonsters>> GetCardMonstersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardMonstersCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardMonsters>> InsertCardMonsterGalleryAsync(string userId, string Id, CardMonsters CardMonsterFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMonsterGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMonstersGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardMonsterGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardMonsterGalleryAsync(string userId, string cardMonsterId);
    Task<DatabaseResponseResultDTO<List<(string CardMonsterId, double CurrentStar)>>> UpdateBatchCurrentStarCardMonstersGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardMonsters>>> InsertBatchCardMonstersGalleryAsync(string userId, List<CardMonsters> cardMonsters);
    Task<CardMonsters> GetCardMonsterCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardMonsterGalleryPowerAsync(string userId, string Id, CardMonsters CardMonsterFromDB);
    Task<CardMonsters> SumPowerCardMonstersGalleryAsync(string userId);
}