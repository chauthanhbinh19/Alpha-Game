using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TitlesServiceGuard : ITitlesService
{
    private readonly TitlesService _inner;
    private readonly ServiceGuard _guard;

    public TitlesServiceGuard(TitlesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueTitlesIdAsync()
    {
        return _guard.RunAsync(
            "titles.view.getUniqueTitlesIdAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetUniqueTitlesIdAsync(),
            null);
    }

    public Task<List<Titles>> GetTitlesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "titles.view.getTitlesAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Titles>> GetTitlesSimpleAsync()
    {
        return _guard.RunAsync(
            "titles.view.getTitlesSimpleAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesSimpleAsync(),
            null);
    }

    public Task<List<Titles>> GetTitlesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "titles.view.getTitlesWithoutLimitAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetTitlesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "titles.view.getTitlesCountAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTitleAsync(TitleCreateDTO dto)
    {
        return _guard.RunAsync(
            "titles.create.insertTitleAsync",
            Perm.Of(Module.TITLES, Action.CREATE),
            () => _inner.InsertTitleAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTitleAsync(TitleUpdateDTO dto)
    {
        return _guard.RunAsync(
            "titles.update.updateTitleAsync",
            Perm.Of(Module.TITLES, Action.UPDATE),
            () => _inner.UpdateTitleAsync(dto),
            dto);
    }

    public Task<bool> IsTitleDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "titles.view.isTitleDeletedOrInactiveAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.IsTitleDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Titles>> GetTitlesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "titles.view.getTitlesWithPriceAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetTitlesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "titles.view.getTitlesWithPriceCountAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitlesWithPriceCountAsync(),
            null);
    }

    public Task<Titles> GetTitleByIdAsync(string id)
    {
        return _guard.RunAsync(
            "titles.view.getTitleByIdAsync",
            Perm.Of(Module.TITLES, Action.VIEW),
            () => _inner.GetTitleByIdAsync(id),
            null);
    }

    public Task<Titles> SumPowerTitlesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "titles.view.sumPowerTitlesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerTitlesPercentAsync(userId),
            null);
    }

}
