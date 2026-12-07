using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICollaborationsGalleryRepository
{
    Task<List<Collaborations>> GetCollaborationsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetCollaborationsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Collaborations>> InsertCollaborationGalleryAsync(string userId, string Id, Collaborations CollaborationFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCollaborationGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCollaborationsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCollaborationGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCollaborationGalleryAsync(string userId, string collaborationId);
    Task<DatabaseResponseResultDTO<List<(string CollaborationId, double CurrentStar)>>> UpdateBatchCurrentStarCollaborationsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Collaborations>>> InsertBatchCollaborationsGalleryAsync(string userId, List<Collaborations> collaborations);
    Task<Collaborations> GetCollaborationCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationGalleryPowerAsync(string userId, string id, Collaborations CollaborationFromDB);
    Task<Collaborations> SumPowerCollaborationsGalleryAsync(string userId);
}