using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EquipmentsServiceGuard : IEquipmentsService
{
    private readonly EquipmentsService _inner;
    private readonly ServiceGuard _guard;

    public EquipmentsServiceGuard(EquipmentsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueEquipmentsTypesAsync()
    {
        return _guard.RunAsync(
            "equipments.view.getUniqueEquipmentsTypesAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetUniqueEquipmentsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueEquipmentsIdAsync()
    {
        return _guard.RunAsync(
            "equipments.view.getUniqueEquipmentsIdAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetUniqueEquipmentsIdAsync(),
            null);
    }

    public Task<List<Equipments>> GetEquipmentsAsync(string search, string rare, string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsAsync(search, rare, type, pageSize, offset),
            null);
    }

    public Task<List<Equipments>> GetEquipmentsSimpleAsync()
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsSimpleAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsSimpleAsync(),
            null);
    }

    public Task<List<Equipments>> GetEquipmentsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsWithoutLimitAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetEquipmentsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsCountAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertEquipmentAsync(EquipmentCreateDTO dto)
    {
        return _guard.RunAsync(
            "equipments.create.insertEquipmentAsync",
            Perm.Of(Module.EQUIPMENTS, Action.CREATE),
            () => _inner.InsertEquipmentAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentAsync(EquipmentUpdateDTO dto)
    {
        return _guard.RunAsync(
            "equipments.update.updateEquipmentAsync",
            Perm.Of(Module.EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateEquipmentAsync(dto),
            dto);
    }

    public Task<bool> IsEquipmentDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "equipments.view.isEquipmentDeletedOrInactiveAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.IsEquipmentDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Equipments>> GetEquipmentsWithCurrencyAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsWithCurrencyAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsWithCurrencyAsync(type, pageSize, offset),
            null);
    }

    public Task<List<string>> GetEquipmentsSetAsync(string type)
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentsSetAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentsSetAsync(type),
            null);
    }

    public Task<Equipments> GetEquipmentByIdAsync(string id)
    {
        return _guard.RunAsync(
            "equipments.view.getEquipmentByIdAsync",
            Perm.Of(Module.EQUIPMENTS, Action.VIEW),
            () => _inner.GetEquipmentByIdAsync(id),
            null);
    }

}
