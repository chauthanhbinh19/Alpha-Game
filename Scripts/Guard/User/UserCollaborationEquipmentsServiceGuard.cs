using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCollaborationEquipmentsServiceGuard : IUserCollaborationEquipmentsService
{
    private readonly UserCollaborationEquipmentsService _inner;
    private readonly ServiceGuard _guard;

    public UserCollaborationEquipmentsServiceGuard(UserCollaborationEquipmentsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CollaborationEquipments>> GetUserCollaborationEquipmentsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.view.getUserCollaborationEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCollaborationEquipmentsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserCollaborationEquipmentsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.view.getUserCollaborationEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCollaborationEquipmentsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationEquipmentAsync(string userId, CollaborationEquipments collaborationEquipment)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.create.insertOrUpdateUserCollaborationEquipmentAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationEquipmentAsync(userId, collaborationEquipment),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationEquipmentsBatchAsync(string userId, List<CollaborationEquipments> collaborationEquipments)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.create.insertOrUpdateUserCollaborationEquipmentsBatchAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationEquipmentsBatchAsync(userId, collaborationEquipments),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentLevelAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.update.updateUserCollaborationEquipmentLevelAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationEquipmentLevelAsync(userId, collaborationEquipment, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentStarAsync(string userId, CollaborationEquipments collaborationEquipment)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.update.updateUserCollaborationEquipmentStarAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationEquipmentStarAsync(userId, collaborationEquipment),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentQuantityAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.update.updateUserCollaborationEquipmentQuantityAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationEquipmentQuantityAsync(userId, collaborationEquipment, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationEquipmentAffinityAsync(string userId, CollaborationEquipments collaborationEquipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.update.updateUserCollaborationEquipmentAffinityAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationEquipmentAffinityAsync(userId, collaborationEquipment, totalDeductions),
            null);
    }

    public Task<CollaborationEquipments> GetUserCollaborationEquipmentByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.view.getUserCollaborationEquipmentByIdAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCollaborationEquipmentByIdAsync(userId, Id),
            null);
    }

    public Task<CollaborationEquipments> SumPowerUserCollaborationEquipmentsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_collaboration_equipments.view.sumPowerUserCollaborationEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.SumPowerUserCollaborationEquipmentsAsync(userId),
            null);
    }

}
