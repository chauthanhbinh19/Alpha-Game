using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardHeroesGalleryRepository
{
    Task<List<CardHeroes>> GetCardHeroesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardHeroesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardHeroes>> InsertCardHeroGalleryAsync(string userId, string Id, CardHeroes CardHeroFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardHeroGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardHeroesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCardHeroGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCardHeroGalleryAsync(string userId, string cardHeroId);
    Task<DatabaseResponseResultDTO<List<(string CardHeroId, double CurrentStar)>>> UpdateBatchCurrentStarCardHeroesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CardHeroes>>> InsertBatchCardHeroesGalleryAsync(string userId, List<CardHeroes> cardHeroes);
    Task<CardHeroes> GetCardHeroCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardHeroGalleryPowerAsync(string userId, string Id, CardHeroes CardHeroFromDB);
    Task<CardHeroes> SumPowerCardHeroesGalleryAsync(string userId);
}