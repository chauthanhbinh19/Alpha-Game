using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICollaborationsGalleryService
{
    Task<List<Collaborations>> GetCollaborationsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetCollaborationsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCollaborationGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCollaborationGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCollaborationsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCollaborationGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCollaborationGalleryAsync(string userId, string collaborationId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCollaborationsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCollaborationsGalleryAsync(string userId, List<Collaborations> collaborations);
    Task<Collaborations> GetCollaborationCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationGalleryPowerAsync(string userId, string id);
    Task<Collaborations> SumPowerCollaborationsGalleryAsync(string userId);
}