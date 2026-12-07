using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SpiritBeastsServiceGuard : ISpiritBeastsService
{
    private readonly SpiritBeastsService _inner;
    private readonly ServiceGuard _guard;

    public SpiritBeastsServiceGuard(SpiritBeastsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueSpiritBeastsIdAsync()
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getUniqueSpiritBeastsIdAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetUniqueSpiritBeastsIdAsync(),
            null);
    }

    public Task<List<SpiritBeasts>> GetSpiritBeastsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<SpiritBeasts>> GetSpiritBeastsSimpleAsync()
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsSimpleAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsSimpleAsync(),
            null);
    }

    public Task<List<SpiritBeasts>> GetSpiritBeastsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsWithoutLimitAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetSpiritBeastsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsCountAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastAsync(SpiritBeastCreateDTO dto)
    {
        return _guard.RunAsync(
            "spirit_beasts.create.insertSpiritBeastAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.CREATE),
            () => _inner.InsertSpiritBeastAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastAsync(SpiritBeastUpdateDTO dto)
    {
        return _guard.RunAsync(
            "spirit_beasts.update.updateSpiritBeastAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.UPDATE),
            () => _inner.UpdateSpiritBeastAsync(dto),
            dto);
    }

    public Task<bool> IsSpiritBeastDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "spirit_beasts.view.isSpiritBeastDeletedOrInactiveAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.IsSpiritBeastDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<SpiritBeasts>> GetSpiritBeastsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsWithPriceAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetSpiritBeastsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastsWithPriceCountAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastsWithPriceCountAsync(),
            null);
    }

    public Task<SpiritBeasts> GetSpiritBeastByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "spirit_beasts.view.getSpiritBeastByIdAsync",
            Perm.Of(Module.SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetSpiritBeastByIdAsync(Id),
            null);
    }

    public Task<SpiritBeasts> SumPowerSpiritBeastsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_beasts.view.sumPowerSpiritBeastsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerSpiritBeastsPercentAsync(userId),
            null);
    }

}
