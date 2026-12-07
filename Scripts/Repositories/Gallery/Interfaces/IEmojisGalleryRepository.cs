using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEmojisGalleryRepository
{
    Task<List<Emojis>> GetEmojisCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetEmojisCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Emojis>> InsertEmojiGalleryAsync(string userId, string Id, Emojis EmojiFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusEmojiGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEmojisGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarEmojiGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarEmojiGalleryAsync(string userId, string emojiId);
    Task<DatabaseResponseResultDTO<List<(string EmojiId, double CurrentStar)>>> UpdateBatchCurrentStarEmojisGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Emojis>>> InsertBatchEmojisGalleryAsync(string userId, List<Emojis> emojis);
    Task<Emojis> GetEmojiCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateEmojiGalleryPowerAsync(string userId, string id, Emojis EmojiFromDB);
    Task<Emojis> SumPowerEmojisGalleryAsync(string userId);
}