using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICollaborationEquipmentsGalleryRepository
{
    Task<List<CollaborationEquipments>> GetCollaborationEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCollaborationEquipmentsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CollaborationEquipments>> InsertCollaborationEquipmentGalleryAsync(string userId, string Id, CollaborationEquipments CollaborationEquipmentFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCollaborationEquipmentGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCollaborationEquipmentsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarCollaborationEquipmentGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarCollaborationEquipmentGalleryAsync(string userId, string collaborationEquipmentId);
    Task<DatabaseResponseResultDTO<List<(string CollaborationEquipmentId, double CurrentStar)>>> UpdateBatchCurrentStarCollaborationEquipmentsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<CollaborationEquipments>>> InsertBatchCollaborationEquipmentsGalleryAsync(string userId, List<CollaborationEquipments> collaborationEquipments);
    Task<CollaborationEquipments> GetCollaborationEquipmentCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationEquipmentGalleryPowerAsync(string userId, string Id, CollaborationEquipments CollaborationEquipmentFromDB);
    Task<CollaborationEquipments> SumPowerCollaborationEquipmentsGalleryAsync(string userId);
}