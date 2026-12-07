using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardSpellsGalleryService
{
    Task<List<CardSpells>> GetCardSpellsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardSpellsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardSpellGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSpellGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSpellsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardSpellGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardSpellGalleryAsync(string userId, string cardSpellId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardSpellsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardSpellsGalleryAsync(string userId, List<CardSpells> cardSpells);
    Task<CardSpells> GetCardSpellCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardSpellGalleryPowerAsync(string userId, string Id);
    Task<CardSpells> SumPowerCardSpellsGalleryAsync(string userId);
}