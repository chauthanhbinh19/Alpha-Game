using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EquipmentTypeServiceGuard : IEquipmentTypeService
{
    private readonly EquipmentTypeService _inner;
    private readonly ServiceGuard _guard;

    public EquipmentTypeServiceGuard(EquipmentTypeService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<EquipmentType> GetEquipmentTypeByNameAsync(string type)
    {
        return _guard.RunAsync(
            "equipment_type.view.getEquipmentTypeByNameAsync",
            Perm.Of(Module.EQUIPMENT_TYPE, Action.VIEW),
            () => _inner.GetEquipmentTypeByNameAsync(type),
            null);
    }

}
