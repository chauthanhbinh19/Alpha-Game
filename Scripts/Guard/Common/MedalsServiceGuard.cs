using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MedalsServiceGuard : IMedalsService
{
    private readonly MedalsService _inner;
    private readonly ServiceGuard _guard;

    public MedalsServiceGuard(MedalsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueMedalsIdAsync()
    {
        return _guard.RunAsync(
            "medals.view.getUniqueMedalsIdAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetUniqueMedalsIdAsync(),
            null);
    }

    public Task<List<Medals>> GetMedalsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "medals.view.getMedalsAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Medals>> GetMedalsSimpleAsync()
    {
        return _guard.RunAsync(
            "medals.view.getMedalsSimpleAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsSimpleAsync(),
            null);
    }

    public Task<List<Medals>> GetMedalsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "medals.view.getMedalsWithoutLimitAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetMedalsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "medals.view.getMedalsCountAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMedalAsync(MedalCreateDTO dto)
    {
        return _guard.RunAsync(
            "medals.create.insertMedalAsync",
            Perm.Of(Module.MEDALS, Action.CREATE),
            () => _inner.InsertMedalAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMedalAsync(MedalUpdateDTO dto)
    {
        return _guard.RunAsync(
            "medals.update.updateMedalAsync",
            Perm.Of(Module.MEDALS, Action.UPDATE),
            () => _inner.UpdateMedalAsync(dto),
            dto);
    }

    public Task<bool> IsMedalDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "medals.view.isMedalDeletedOrInactiveAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.IsMedalDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Medals>> GetMedalsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "medals.view.getMedalsWithPriceAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetMedalsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "medals.view.getMedalsWithPriceCountAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalsWithPriceCountAsync(),
            null);
    }

    public Task<Medals> GetMedalByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "medals.view.getMedalByIdAsync",
            Perm.Of(Module.MEDALS, Action.VIEW),
            () => _inner.GetMedalByIdAsync(Id),
            null);
    }

    public Task<Medals> SumPowerMedalsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "medals.view.sumPowerMedalsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerMedalsPercentAsync(userId),
            null);
    }

}
