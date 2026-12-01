using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmojisService
{
    Task<List<string>> GetUniqueEmojisIdAsync();
    Task<List<Emojis>> GetEmojisAsync(string search, string rare, int pageSize, int offset);
    Task<List<Emojis>> GetEmojisSimpleAsync();
    Task<List<Emojis>> GetEmojisWithoutLimitAsync();
    Task<int> GetEmojisCountAsync(string search, string rare);
    Task<InsertOrUpdateResult<bool>> InsertEmojiAsync(EmojiCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateEmojiAsync(EmojiUpdateDTO dto);
    Task<bool> IsEmojiDeletedOrInactiveAsync(string id);
    Task<List<Emojis>> GetEmojisWithPriceAsync(int pageSize, int offset);
    Task<int> GetEmojisWithPriceCountAsync();
    Task<Emojis> GetEmojiByIdAsync(string Id);
    Task<Emojis> SumPowerEmojisPercentAsync(string userId);
}
