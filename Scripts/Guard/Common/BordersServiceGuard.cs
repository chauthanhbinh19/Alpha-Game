using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BordersServiceGuard : IBordersService
{
    private readonly BordersService _inner;
    private readonly ServiceGuard _guard;

    public BordersServiceGuard(BordersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBordersIdAsync()
    {
        return _guard.RunAsync(
            "borders.view.getUniqueBordersIdAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetUniqueBordersIdAsync(),
            null);
    }

    public Task<List<Borders>> GetBordersAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "borders.view.getBordersAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Borders>> GetBordersSimpleAsync()
    {
        return _guard.RunAsync(
            "borders.view.getBordersSimpleAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersSimpleAsync(),
            null);
    }

    public Task<List<Borders>> GetBordersWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "borders.view.getBordersWithoutLimitAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersWithoutLimitAsync(),
            null);
    }

    public Task<int> GetBordersCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "borders.view.getBordersCountAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBorderAsync(BorderCreateDTO dto)
    {
        return _guard.RunAsync(
            "borders.create.insertBorderAsync",
            Perm.Of(Module.BORDERS, Action.CREATE),
            () => _inner.InsertBorderAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBorderAsync(BorderUpdateDTO dto)
    {
        return _guard.RunAsync(
            "borders.update.updateBorderAsync",
            Perm.Of(Module.BORDERS, Action.UPDATE),
            () => _inner.UpdateBorderAsync(dto),
            dto);
    }

    public Task<bool> IsBorderDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "borders.view.isBorderDeletedOrInactiveAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.IsBorderDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Borders>> GetBordersWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "borders.view.getBordersWithPriceAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetBordersWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "borders.view.getBordersWithPriceCountAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBordersWithPriceCountAsync(),
            null);
    }

    public Task<Borders> GetBorderByIdAsync(string id)
    {
        return _guard.RunAsync(
            "borders.view.getBorderByIdAsync",
            Perm.Of(Module.BORDERS, Action.VIEW),
            () => _inner.GetBorderByIdAsync(id),
            null);
    }

    public Task<Borders> SumPowerBordersPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "borders.view.sumPowerBordersPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBordersPercentAsync(userId),
            null);
    }

}
