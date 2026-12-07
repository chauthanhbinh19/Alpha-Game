using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCollaborationEquipmentsRepository
{
    Task<List<CollaborationEquipments>> GetUserCollaborationEquipmentsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserCollaborationEquipmentsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CollaborationEquipments>> InsertOrUpdateUserCollaborationEquipmentAsync(string userId, CollaborationEquipments collaborationEquipment);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CollaborationEquipments>>> InsertOrUpdateUserCollaborationEquipmentsBatchAsync(string userId, List<CollaborationEquipments> collaborationEquipments);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentLevelAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentStarAsync(string userId, CollaborationEquipments collaborationEquipment);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentQuantityAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentAffinityAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions);
    Task<CollaborationEquipments> GetUserCollaborationEquipmentByIdAsync(string userId, string Id);
    Task<CollaborationEquipments> SumPowerUserCollaborationEquipmentsAsync(string userId);
}