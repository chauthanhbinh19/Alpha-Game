using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserWeaponsServiceGuard : IUserWeaponsService
{
    private readonly UserWeaponsService _inner;
    private readonly ServiceGuard _guard;

    public UserWeaponsServiceGuard(UserWeaponsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Weapons>> GetUserWeaponsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_weapons.view.getUserWeaponsAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.VIEW),
            () => _inner.GetUserWeaponsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserWeaponsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_weapons.view.getUserWeaponsCountAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.VIEW),
            () => _inner.GetUserWeaponsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserWeaponAsync(string userId, Weapons weapon)
    {
        return _guard.RunForUserAsync(
            "user_weapons.create.insertOrUpdateUserWeaponAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserWeaponAsync(userId, weapon),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserWeaponsBatchAsync(string userId, List<Weapons> weapons)
    {
        return _guard.RunForUserAsync(
            "user_weapons.create.insertOrUpdateUserWeaponsBatchAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserWeaponsBatchAsync(userId, weapons),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponLevelAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_weapons.update.updateUserWeaponLevelAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.UPDATE),
            () => _inner.UpdateUserWeaponLevelAsync(userId, weapon, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponStarAsync(string userId, Weapons weapon)
    {
        return _guard.RunForUserAsync(
            "user_weapons.update.updateUserWeaponStarAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.UPDATE),
            () => _inner.UpdateUserWeaponStarAsync(userId, weapon),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponQuantityAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_weapons.update.updateUserWeaponQuantityAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.UPDATE),
            () => _inner.UpdateUserWeaponQuantityAsync(userId, weapon, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponAffinityAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_weapons.update.updateUserWeaponAffinityAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.UPDATE),
            () => _inner.UpdateUserWeaponAffinityAsync(userId, weapon, totalDeductions),
            null);
    }

    public Task<Weapons> GetUserWeaponByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_weapons.view.getUserWeaponByIdAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.VIEW),
            () => _inner.GetUserWeaponByIdAsync(userId, Id),
            null);
    }

    public Task<Weapons> SumPowerUserWeaponsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_weapons.view.sumPowerUserWeaponsAsync",
            userId,
            Perm.Of(Module.USER_WEAPONS, Action.VIEW),
            () => _inner.SumPowerUserWeaponsAsync(userId),
            null);
    }

}
