using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MagicFormationCirclesServiceGuard : IMagicFormationCirclesService
{
    private readonly MagicFormationCirclesService _inner;
    private readonly ServiceGuard _guard;

    public MagicFormationCirclesServiceGuard(MagicFormationCirclesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueMagicFormationCirclesTypesAsync()
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getUniqueMagicFormationCirclesTypesAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetUniqueMagicFormationCirclesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueMagicFormationCirclesIdAsync()
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getUniqueMagicFormationCirclesIdAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetUniqueMagicFormationCirclesIdAsync(),
            null);
    }

    public Task<List<MagicFormationCircles>> GetMagicFormationCirclesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<MagicFormationCircles>> GetMagicFormationCirclesSimpleAsync()
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesSimpleAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesSimpleAsync(),
            null);
    }

    public Task<List<MagicFormationCircles>> GetMagicFormationCirclesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesWithoutLimitAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetMagicFormationCirclesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesCountAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMagicFormationCircleAsync(MagicFormationCircleCreateDTO dto)
    {
        return _guard.RunAsync(
            "magic_formation_circles.create.insertMagicFormationCircleAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.CREATE),
            () => _inner.InsertMagicFormationCircleAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMagicFormationCircleAsync(MagicFormationCircleUpdateDTO dto)
    {
        return _guard.RunAsync(
            "magic_formation_circles.update.updateMagicFormationCircleAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.UPDATE),
            () => _inner.UpdateMagicFormationCircleAsync(dto),
            dto);
    }

    public Task<bool> IsMagicFormationCircleDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.isMagicFormationCircleDeletedOrInactiveAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.IsMagicFormationCircleDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<MagicFormationCircles>> GetMagicFormationCirclesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesWithPriceAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetMagicFormationCirclesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCirclesWithPriceCountAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesWithPriceCountAsync(type),
            null);
    }

    public Task<MagicFormationCircles> GetMagicFormationCircleByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "magic_formation_circles.view.getMagicFormationCircleByIdAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetMagicFormationCircleByIdAsync(Id),
            null);
    }

    public Task<MagicFormationCircles> SumPowerMagicFormationCirclesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles.view.sumPowerMagicFormationCirclesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerMagicFormationCirclesPercentAsync(userId),
            null);
    }

}
