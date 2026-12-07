using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBooksRepository
{
    Task<List<string>> GetUniqueBooksTypesAsync();
    Task<List<string>> GetUniqueBooksIdAsync();
    Task<List<Books>> GetBooksAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Books>> GetBooksSimpleAsync();
    Task<List<Books>> GetBooksWithoutLimitAsync();
    Task<int> GetBooksCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Books>> InsertBookAsync(Books entity);
    Task<DatabaseResponseResultDTO<Books>> UpdateBookAsync(Books entity);
    Task<bool> IsBookDeletedOrInactiveAsync(string id);
    Task<List<Books>> GetBooksRandomAsync(string type, int pageSize);
    Task<List<Books>> GetAllBooksAsync(string type);
    Task<Books> GetBookByIdAsync(string Id);
    Task<List<Books>> GetBooksWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetBooksWithPriceCountAsync(string type);
    Task<Books> SumPowerBooksPercentAsync(string userId);
}