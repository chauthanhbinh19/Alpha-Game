using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RelicsServiceGuard : IRelicsService
{
    private readonly RelicsService _inner;
    private readonly ServiceGuard _guard;

    public RelicsServiceGuard(RelicsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueRelicsTypesAsync()
    {
        return _guard.RunAsync(
            "relics.view.getUniqueRelicsTypesAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetUniqueRelicsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueRelicsIdAsync()
    {
        return _guard.RunAsync(
            "relics.view.getUniqueRelicsIdAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetUniqueRelicsIdAsync(),
            null);
    }

    public Task<List<Relics>> GetRelicsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "relics.view.getRelicsAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Relics>> GetRelicsSimpleAsync()
    {
        return _guard.RunAsync(
            "relics.view.getRelicsSimpleAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsSimpleAsync(),
            null);
    }

    public Task<List<Relics>> GetRelicsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "relics.view.getRelicsWithoutLimitAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetRelicsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "relics.view.getRelicsCountAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRelicAsync(RelicCreateDTO dto)
    {
        return _guard.RunAsync(
            "relics.create.insertRelicAsync",
            Perm.Of(Module.RELICS, Action.CREATE),
            () => _inner.InsertRelicAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRelicAsync(RelicUpdateDTO dto)
    {
        return _guard.RunAsync(
            "relics.update.updateRelicAsync",
            Perm.Of(Module.RELICS, Action.UPDATE),
            () => _inner.UpdateRelicAsync(dto),
            dto);
    }

    public Task<bool> IsRelicDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "relics.view.isRelicDeletedOrInactiveAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.IsRelicDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Relics>> GetRelicsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "relics.view.getRelicsWithPriceAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetRelicsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "relics.view.getRelicsWithPriceCountAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicsWithPriceCountAsync(type),
            null);
    }

    public Task<Relics> GetRelicByIdAsync(string id)
    {
        return _guard.RunAsync(
            "relics.view.getRelicByIdAsync",
            Perm.Of(Module.RELICS, Action.VIEW),
            () => _inner.GetRelicByIdAsync(id),
            null);
    }

    public Task<Relics> SumPowerRelicsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "relics.view.sumPowerRelicsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerRelicsPercentAsync(userId),
            null);
    }

}
