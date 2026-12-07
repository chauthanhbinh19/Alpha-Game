using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAvatarsGalleryService
{
    Task<List<Avatars>> GetAvatarsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetAvatarsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertAvatarGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAvatarGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAvatarsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAvatarGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAvatarGalleryAsync(string userId, string avatarId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAvatarsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchAvatarsGalleryAsync(string userId, List<Avatars> avatars);
    Task<Avatars> GetAvatarCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAvatarGalleryPowerAsync(string userId, string id);
    Task<Avatars> SumPowerAvatarsGalleryAsync(string userId);
}