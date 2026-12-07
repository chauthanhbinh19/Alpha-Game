using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardCaptainsRepository
{
    Task<List<string>> GetUniqueCardCaptainsTypesAsync();
    Task<List<string>> GetUniqueCardCaptainsIdAsync();
    Task<List<CardCaptains>> GetCardCaptainsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<CardCaptains>> GetCardCaptainsSimpleAsync();
    Task<List<CardCaptains>> GetCardCaptainsWithoutLimitAsync();
    Task<int> GetCardCaptainsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardCaptains>> InsertCardCaptainAsync(CardCaptains entity);
    Task<DatabaseResponseResultDTO<CardCaptains>> UpdateCardCaptainAsync(CardCaptains entity);
    Task<bool> IsCardCaptainDeletedOrInactiveAsync(string id);
    Task<List<CardCaptains>> GetCardCaptainsRandomAsync(string type, int pageSize);
    Task<List<CardCaptains>> GetAllCardCaptainsAsync(string type);
    Task<CardCaptains> GetCardCaptainByIdAsync(string Id);
    Task<List<CardCaptains>> GetCardCaptainsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetCardCaptainsWithPriceCountAsync(string type);
}