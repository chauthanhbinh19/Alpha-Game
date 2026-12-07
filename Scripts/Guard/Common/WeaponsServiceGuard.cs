using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class WeaponsServiceGuard : IWeaponsService
{
    private readonly WeaponsService _inner;
    private readonly ServiceGuard _guard;

    public WeaponsServiceGuard(WeaponsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueWeaponsTypesAsync()
    {
        return _guard.RunAsync(
            "weapons.view.getUniqueWeaponsTypesAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetUniqueWeaponsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueWeaponsIdAsync()
    {
        return _guard.RunAsync(
            "weapons.view.getUniqueWeaponsIdAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetUniqueWeaponsIdAsync(),
            null);
    }

    public Task<List<Weapons>> GetWeaponsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Weapons>> GetWeaponsSimpleAsync()
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsSimpleAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsSimpleAsync(),
            null);
    }

    public Task<List<Weapons>> GetWeaponsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsWithoutLimitAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetWeaponsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsCountAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertWeaponAsync(WeaponCreateDTO dto)
    {
        return _guard.RunAsync(
            "weapons.create.insertWeaponAsync",
            Perm.Of(Module.WEAPONS, Action.CREATE),
            () => _inner.InsertWeaponAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateWeaponAsync(WeaponUpdateDTO dto)
    {
        return _guard.RunAsync(
            "weapons.update.updateWeaponAsync",
            Perm.Of(Module.WEAPONS, Action.UPDATE),
            () => _inner.UpdateWeaponAsync(dto),
            dto);
    }

    public Task<bool> IsWeaponDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "weapons.view.isWeaponDeletedOrInactiveAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.IsWeaponDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Weapons>> GetWeaponsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsWithPriceAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetWeaponsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponsWithPriceCountAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponsWithPriceCountAsync(type),
            null);
    }

    public Task<Weapons> GetWeaponByIdAsync(string id)
    {
        return _guard.RunAsync(
            "weapons.view.getWeaponByIdAsync",
            Perm.Of(Module.WEAPONS, Action.VIEW),
            () => _inner.GetWeaponByIdAsync(id),
            null);
    }

    public Task<Weapons> SumPowerWeaponsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "weapons.view.sumPowerWeaponsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerWeaponsPercentAsync(userId),
            null);
    }

}
