using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBordersRepository
{
    Task<List<string>> GetUniqueBordersIdAsync();
    Task<List<Borders>> GetBordersAsync(string search, string rare, int pageSize, int offset);
    Task<List<Borders>> GetBordersSimpleAsync();
    Task<List<Borders>> GetBordersWithoutLimitAsync();
    Task<int> GetBordersCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Borders>> InsertBorderAsync(Borders entity);
    Task<DatabaseResponseResultDTO<Borders>> UpdateBorderAsync(Borders entity);
    Task<bool> IsBorderDeletedOrInactiveAsync(string id);
    Task<List<Borders>> GetBordersWithPriceAsync(int pageSize, int offset);
    Task<int> GetBordersWithPriceCountAsync();
    Task<Borders> GetBorderByIdAsync(string id);
    Task<Borders> SumPowerBordersPercentAsync(string userId);
}