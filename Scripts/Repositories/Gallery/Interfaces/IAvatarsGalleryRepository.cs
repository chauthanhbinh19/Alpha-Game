using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAvatarsGalleryRepository
{
    Task<List<Avatars>> GetAvatarsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetAvatarsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Avatars>> InsertAvatarGalleryAsync(string userId, string Id, Avatars AvatarFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAvatarGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAvatarsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarAvatarGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarAvatarGalleryAsync(string userId, string avatarId);
    Task<DatabaseResponseResultDTO<List<(string AvatarId, double CurrentStar)>>> UpdateBatchCurrentStarAvatarsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Avatars>>> InsertBatchAvatarsGalleryAsync(string userId, List<Avatars> avatars);
    Task<Avatars> GetAvatarCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAvatarGalleryPowerAsync(string userId, string id, Avatars AvatarFromDB);
    Task<Avatars> SumPowerAvatarsGalleryAsync(string userId);
}