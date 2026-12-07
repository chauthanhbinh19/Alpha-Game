using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RanksServiceGuard : IRanksService
{
    private readonly RanksService _inner;
    private readonly ServiceGuard _guard;

    public RanksServiceGuard(RanksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Ranks> GetRankByIdAsync(string id)
    {
        return _guard.RunAsync(
            "ranks.view.getRankByIdAsync",
            Perm.Of(Module.RANKS, Action.VIEW),
            () => _inner.GetRankByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRankAsync(RankCreateDTO dto)
    {
        return _guard.RunAsync(
            "ranks.create.insertRankAsync",
            Perm.Of(Module.RANKS, Action.CREATE),
            () => _inner.InsertRankAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRankAsync(RankUpdateDTO dto)
    {
        return _guard.RunAsync(
            "ranks.update.updateRankAsync",
            Perm.Of(Module.RANKS, Action.UPDATE),
            () => _inner.UpdateRankAsync(dto),
            dto);
    }

}
