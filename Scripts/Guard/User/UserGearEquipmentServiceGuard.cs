using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserGearEquipmentServiceGuard : IUserGearEquipmentService
{
    private readonly UserGearEquipmentService _inner;
    private readonly ServiceGuard _guard;

    public UserGearEquipmentServiceGuard(UserGearEquipmentService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<UserGearEquipment>> GetUserGearEquipmentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_gear_equipment.view.getUserGearEquipmentAsync",
            userId,
            Perm.Of(Module.USER_GEAR_EQUIPMENT, Action.VIEW),
            () => _inner.GetUserGearEquipmentAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<UserGearEquipment>> InsertOrUpdateUserGearEquipmentAsync(string userId, int numberOfGear)
    {
        return _guard.RunForUserAsync(
            "user_gear_equipment.create.insertOrUpdateUserGearEquipmentAsync",
            userId,
            Perm.Of(Module.USER_GEAR_EQUIPMENT, Action.CREATE),
            () => _inner.InsertOrUpdateUserGearEquipmentAsync(userId, numberOfGear),
            null);
    }

    public Task<DatabaseResponseResultDTO<UserGearEquipmentDetail>> InsertOrUpdateUserGearEquipmentDetailAsync(string userId, int numberOfGear, string equipmentId, int position)
    {
        return _guard.RunForUserAsync(
            "user_gear_equipment.create.insertOrUpdateUserGearEquipmentDetailAsync",
            userId,
            Perm.Of(Module.USER_GEAR_EQUIPMENT, Action.CREATE),
            () => _inner.InsertOrUpdateUserGearEquipmentDetailAsync(userId, numberOfGear, equipmentId, position),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateCardGearEquipmentAsync(string cardType, string userId, string cardId, int numberOfGear)
    {
        return _guard.RunForUserAsync(
            "user_gear_equipment.create.insertOrUpdateCardGearEquipmentAsync",
            userId,
            Perm.Of(Module.USER_GEAR_EQUIPMENT, Action.CREATE),
            () => _inner.InsertOrUpdateCardGearEquipmentAsync(cardType, userId, cardId, numberOfGear),
            null);
    }

}
