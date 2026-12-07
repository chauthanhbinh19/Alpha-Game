using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAvatarsRepository
{
    Task<List<string>> GetUniqueAvatarsIdAsync();
    Task<List<Avatars>> GetAvatarsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Avatars>> GetAvatarsSimpleAsync();
    Task<List<Avatars>> GetAvatarsWithoutLimitAsync();
    Task<int> GetAvatarsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Avatars>> InsertAvatarAsync(Avatars entity);
    Task<DatabaseResponseResultDTO<Avatars>> UpdateAvatarAsync(Avatars entity);
    Task<bool> IsAvatarDeletedOrInactiveAsync(string id);
    Task<List<Avatars>> GetAvatarsWithPriceAsync(int pageSize, int offset);
    Task<int> GetAvatarsWithPriceCountAsync();
    Task<Avatars> GetAvatarByIdAsync(string Id);
    Task<Avatars> SumPowerAvatarsPercentAsync(string userId);
}