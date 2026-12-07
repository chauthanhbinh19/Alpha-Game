using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardHeroesGalleryService
{
    Task<List<CardHeroes>> GetCardHeroesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardHeroesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardHeroGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardHeroGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardHeroesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardHeroGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardHeroGalleryAsync(string userId, string cardHeroId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardHeroesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardHeroesGalleryAsync(string userId, List<CardHeroes> cardHeroes);
    Task<CardHeroes> GetCardHeroCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardHeroGalleryPowerAsync(string userId, string Id);
    Task<CardHeroes> SumPowerCardHeroesGalleryAsync(string userId);
}