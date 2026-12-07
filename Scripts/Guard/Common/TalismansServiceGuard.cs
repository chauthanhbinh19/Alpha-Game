using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TalismansServiceGuard : ITalismansService
{
    private readonly TalismansService _inner;
    private readonly ServiceGuard _guard;

    public TalismansServiceGuard(TalismansService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueTalismansTypesAsync()
    {
        return _guard.RunAsync(
            "talismans.view.getUniqueTalismansTypesAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetUniqueTalismansTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueTalismansIdAsync()
    {
        return _guard.RunAsync(
            "talismans.view.getUniqueTalismansIdAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetUniqueTalismansIdAsync(),
            null);
    }

    public Task<List<Talismans>> GetTalismansAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Talismans>> GetTalismansSimpleAsync()
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansSimpleAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansSimpleAsync(),
            null);
    }

    public Task<List<Talismans>> GetTalismansWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansWithoutLimitAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansWithoutLimitAsync(),
            null);
    }

    public Task<int> GetTalismansCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansCountAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTalismanAsync(TalismanCreateDTO dto)
    {
        return _guard.RunAsync(
            "talismans.create.insertTalismanAsync",
            Perm.Of(Module.TALISMANS, Action.CREATE),
            () => _inner.InsertTalismanAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTalismanAsync(TalismanUpdateDTO dto)
    {
        return _guard.RunAsync(
            "talismans.update.updateTalismanAsync",
            Perm.Of(Module.TALISMANS, Action.UPDATE),
            () => _inner.UpdateTalismanAsync(dto),
            dto);
    }

    public Task<bool> IsTalismanDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "talismans.view.isTalismanDeletedOrInactiveAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.IsTalismanDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Talismans>> GetTalismansWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansWithPriceAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetTalismansWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "talismans.view.getTalismansWithPriceCountAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismansWithPriceCountAsync(type),
            null);
    }

    public Task<Talismans> GetTalismanByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "talismans.view.getTalismanByIdAsync",
            Perm.Of(Module.TALISMANS, Action.VIEW),
            () => _inner.GetTalismanByIdAsync(Id),
            null);
    }

    public Task<Talismans> SumPowerTalismansPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "talismans.view.sumPowerTalismansPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerTalismansPercentAsync(userId),
            null);
    }

}
