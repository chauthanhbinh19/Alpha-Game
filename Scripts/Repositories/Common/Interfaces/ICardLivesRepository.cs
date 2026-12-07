using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardLivesRepository
{
    Task<List<string>> GetUniqueCardLivesTypesAsync();
    Task<List<string>> GetUniqueCardLivesIdAsync();
    Task<List<CardLives>> GetCardLivesAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<CardLives>> GetCardLivesSimpleAsync();
    Task<List<CardLives>> GetCardLivesWithoutLimitAsync();
    Task<int> GetCardLivesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardLives>> InsertCardLifeAsync(CardLives entity);
    Task<DatabaseResponseResultDTO<CardLives>> UpdateCardLifeAsync(CardLives entity);
    Task<bool> IsCardLifeDeletedOrInactiveAsync(string id);
    Task<List<CardLives>> GetCardLivesWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetCardLivesWithPriceCountAsync(string type);
    Task<CardLives> GetCardLifeByIdAsync(string Id);
    Task<CardLives> SumPowerCardLivesPercentAsync(string userId);
}