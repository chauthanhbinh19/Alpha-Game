using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MechaBeastsServiceGuard : IMechaBeastsService
{
    private readonly MechaBeastsService _inner;
    private readonly ServiceGuard _guard;

    public MechaBeastsServiceGuard(MechaBeastsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueMechaBeastsIdAsync()
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getUniqueMechaBeastsIdAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetUniqueMechaBeastsIdAsync(),
            null);
    }

    public Task<List<MechaBeasts>> GetMechaBeastsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<MechaBeasts>> GetMechaBeastsSimpleAsync()
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsSimpleAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsSimpleAsync(),
            null);
    }

    public Task<List<MechaBeasts>> GetMechaBeastsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsWithoutLimitAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetMechaBeastsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsCountAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMechaBeastAsync(MechaBeastCreateDTO dto)
    {
        return _guard.RunAsync(
            "mecha_beasts.create.insertMechaBeastAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.CREATE),
            () => _inner.InsertMechaBeastAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMechaBeastAsync(MechaBeastUpdateDTO dto)
    {
        return _guard.RunAsync(
            "mecha_beasts.update.updateMechaBeastAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.UPDATE),
            () => _inner.UpdateMechaBeastAsync(dto),
            dto);
    }

    public Task<bool> IsMechaBeastDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "mecha_beasts.view.isMechaBeastDeletedOrInactiveAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.IsMechaBeastDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<MechaBeasts>> GetMechaBeastsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsWithPriceAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetMechaBeastsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastsWithPriceCountAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastsWithPriceCountAsync(),
            null);
    }

    public Task<MechaBeasts> GetMechaBeastByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "mecha_beasts.view.getMechaBeastByIdAsync",
            Perm.Of(Module.MECHA_BEASTS, Action.VIEW),
            () => _inner.GetMechaBeastByIdAsync(Id),
            null);
    }

    public Task<MechaBeasts> SumPowerMechaBeastsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "mecha_beasts.view.sumPowerMechaBeastsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerMechaBeastsPercentAsync(userId),
            null);
    }

}
