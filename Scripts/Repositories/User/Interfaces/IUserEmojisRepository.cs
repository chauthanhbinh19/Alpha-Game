using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserEmojisRepository
{
    Task<List<Emojis>> GetUserEmojisAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserEmojisCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Emojis>> InsertOrUpdateUserEmojiAsync(string userId, Emojis emoji);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Emojis>>> InsertOrUpdateUserEmojisBatchAsync(string userId, List<Emojis> emojis);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiLevelAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiStarAsync(string userId, Emojis emoji);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiQuantityAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiAffinityAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions);
    Task<Emojis> GetUserEmojiByIdAsync(string userId, string Id);
    Task<Emojis> SumPowerUserEmojisAsync(string userId);
}