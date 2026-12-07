using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CollaborationEquipmentsServiceGuard : ICollaborationEquipmentsService
{
    private readonly CollaborationEquipmentsService _inner;
    private readonly ServiceGuard _guard;

    public CollaborationEquipmentsServiceGuard(CollaborationEquipmentsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCollaborationEquipmentsTypesAsync()
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getUniqueCollaborationEquipmentsTypesAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUniqueCollaborationEquipmentsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCollaborationEquipmentsIdAsync()
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getUniqueCollaborationEquipmentsIdAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUniqueCollaborationEquipmentsIdAsync(),
            null);
    }

    public Task<List<CollaborationEquipments>> GetCollaborationEquipmentsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CollaborationEquipments>> GetCollaborationEquipmentsSimpleAsync()
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsSimpleAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsSimpleAsync(),
            null);
    }

    public Task<List<CollaborationEquipments>> GetCollaborationEquipmentsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsWithoutLimitAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCollaborationEquipmentsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsCountAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCollaborationEquipmentAsync(CollaborationEquipmentCreateDTO dto)
    {
        return _guard.RunAsync(
            "collaboration_equipments.create.insertCollaborationEquipmentAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.CREATE),
            () => _inner.InsertCollaborationEquipmentAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationEquipmentAsync(CollaborationEquipmentUpdateDTO dto)
    {
        return _guard.RunAsync(
            "collaboration_equipments.update.updateCollaborationEquipmentAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateCollaborationEquipmentAsync(dto),
            dto);
    }

    public Task<bool> IsCollaborationEquipmentDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.isCollaborationEquipmentDeletedOrInactiveAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.IsCollaborationEquipmentDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CollaborationEquipments>> GetCollaborationEquipmentsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsWithPriceAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCollaborationEquipmentsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentsWithPriceCountAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsWithPriceCountAsync(type),
            null);
    }

    public Task<CollaborationEquipments> GetCollaborationEquipmentByIdAsync(string id)
    {
        return _guard.RunAsync(
            "collaboration_equipments.view.getCollaborationEquipmentByIdAsync",
            Perm.Of(Module.COLLABORATION_EQUIPMENTS, Action.VIEW),
            () => _inner.GetCollaborationEquipmentByIdAsync(id),
            null);
    }

    public Task<CollaborationEquipments> SumPowerCollaborationEquipmentsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaboration_equipments.view.sumPowerCollaborationEquipmentsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerCollaborationEquipmentsPercentAsync(userId),
            null);
    }

}
