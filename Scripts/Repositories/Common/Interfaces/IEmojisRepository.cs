using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmojisRepository
{
    Task<List<string>> GetUniqueEmojisIdAsync();
    Task<List<Emojis>> GetEmojisAsync(string search, string rare, int pageSize, int offset);
    Task<List<Emojis>> GetEmojisSimpleAsync();
    Task<List<Emojis>> GetEmojisWithoutLimitAsync();
    Task<int> GetEmojisCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Emojis>> InsertEmojiAsync(Emojis entity);
    Task<DatabaseResponseResultDTO<Emojis>> UpdateEmojiAsync(Emojis entity);
    Task<bool> IsEmojiDeletedOrInactiveAsync(string id);
    Task<List<Emojis>> GetEmojisWithPriceAsync(int pageSize, int offset);
    Task<int> GetEmojisWithPriceCountAsync();
    Task<Emojis> GetEmojiByIdAsync(string Id);
    Task<Emojis> SumPowerEmojisPercentAsync(string userId);
}
