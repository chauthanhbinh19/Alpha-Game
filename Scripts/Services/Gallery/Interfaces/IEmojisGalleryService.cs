using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmojisGalleryService
{
    Task<List<Emojis>> GetEmojisCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetEmojisCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertEmojiGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusEmojiGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEmojisGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarEmojiGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarEmojiGalleryAsync(string userId, string emojiId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarEmojisGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchEmojisGalleryAsync(string userId, List<Emojis> emojis);
    Task<Emojis> GetEmojiCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateEmojiGalleryPowerAsync(string userId, string id);
    Task<Emojis> SumPowerEmojisGalleryAsync(string userId);
}