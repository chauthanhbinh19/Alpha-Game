using System.Collections.Generic;
using System.Threading.Tasks;

public interface IFashionsRepository
{
    Task<List<string>> GetUniqueFashionsTypesAsync();
    Task<List<string>> GetUniqueFashionsIdAsync();
    Task<List<Fashions>> GetFashionsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Fashions>> GetFashionsSimpleAsync();
    Task<List<Fashions>> GetFashionsWithoutLimitAsync();
    Task<int> GetFashionsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Fashions>> InsertFashionAsync(Fashions entity);
    Task<DatabaseResponseResultDTO<Fashions>> UpdateFashionAsync(Fashions entity);
    Task<bool> IsFashionDeletedOrInactiveAsync(string id);
    Task<List<Fashions>> GetFashionsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetFashionsWithPriceCountAsync(string type);
    Task<Fashions> GetFashionByIdAsync(string Id);
    Task<Fashions> SumPowerFashionsPercentAsync(string userId);
}
