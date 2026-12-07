using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardSpellsGalleryRepository
{
    Task<List<CardSpells>> GetCardSpellsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardSpellsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardSpells>> InsertCardSpellGalleryAsync(string userId, string Id, CardSpells CardSpellFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSpellGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSpellsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardSpellGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardSpellGalleryAsync(string userId, string cardSpellId);
    Task<DatabaseResponseResultDTO<List<(string CardSpellId, double CurrentStar)>>> UpdateBatchCurrentStarCardSpellsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardSpells>>> InsertBatchCardSpellsGalleryAsync(string userId, List<CardSpells> cardSpells);
    Task<CardSpells> GetCardSpellCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardSpellGalleryPowerAsync(string userId, string Id, CardSpells CardSpellFromDB);
    Task<CardSpells> SumPowerCardSpellsGalleryAsync(string userId);
}