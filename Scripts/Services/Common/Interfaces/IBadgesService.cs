using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBadgesService
{
    Task<List<string>> GetUniqueBadgesIdAsync();
    Task<List<Badges>> GetBadgesAsync(string search, string rare, int pageSize, int offset);
    Task<List<Badges>> GetBadgesSimpleAsync();
    Task<List<Badges>> GetBadgesWithoutLimitAsync();
    Task<int> GetBadgesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBadgeAsync(BadgeCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateBadgeAsync(BadgeUpdateDTO dto);
    Task<bool> IsBadgeDeletedOrInactiveAsync(string id);
    Task<List<Badges>> GetBadgesWithPriceAsync(int pageSize, int offset);
    Task<int> GetBadgesWithPriceCountAsync();
    Task<Badges> GetBadgeByIdAsync(string id);
    Task<Badges> SumPowerBadgesPercentAsync(string userId);
}
