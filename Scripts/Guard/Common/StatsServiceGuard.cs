using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class StatsServiceGuard : IStatsService
{
    private readonly StatsService _inner;
    private readonly ServiceGuard _guard;

    public StatsServiceGuard(StatsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Stats> GetStatsByCodeNameAsync(string codeName)
    {
        return _guard.RunAsync(
            "stats.view.getStatsByCodeNameAsync",
            Perm.Of(Module.STATS, Action.VIEW),
            () => _inner.GetStatsByCodeNameAsync(codeName),
            null);
    }

    public Task<Stats> GetStatByIdAsync(string id)
    {
        return _guard.RunAsync(
            "stats.view.getStatByIdAsync",
            Perm.Of(Module.STATS, Action.VIEW),
            () => _inner.GetStatByIdAsync(id),
            null);
    }

    public Task<List<Stats>> GetAllStatsAsync()
    {
        return _guard.RunAsync(
            "stats.view.getStatByIdAsync",
            Perm.Of(Module.STATS, Action.VIEW),
            () => _inner.GetAllStatsAsync(),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertStatsAsync(StatsCreateDTO dto)
    {
        return _guard.RunAsync(
            "stats.create.insertStatAsync",
            Perm.Of(Module.STATS, Action.CREATE),
            () => _inner.InsertStatsAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatsAsync(StatsUpdateDTO dto)
    {
        return _guard.RunAsync(
            "stats.update.updateStatAsync",
            Perm.Of(Module.STATS, Action.UPDATE),
            () => _inner.UpdateStatsAsync(dto),
            dto);
    }
    
    public Task<DatabaseResponseResultDTO<bool>> DeleteStatsAsync(string id)
    {
        return _guard.RunAsync(
            "stats.delete.deleteStatAsync",
            Perm.Of(Module.STATS, Action.DELETE),
            () => _inner.DeleteStatsAsync(id),
            null);
    }
}
