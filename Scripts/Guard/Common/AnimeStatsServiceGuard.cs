using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AnimeStatsServiceGuard : IAnimeStatsService
{
    private readonly AnimeStatsService _inner;
    private readonly ServiceGuard _guard;

    public AnimeStatsServiceGuard(AnimeStatsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<AnimeStats> GetAnimeStatsAsync(string id, string user_id)
    {
        return _guard.RunForUserAsync(
            "anime_stats.view.getAnimeStatsAsync",
            user_id,
            Perm.Of(Module.ANIME_STATS, Action.VIEW),
            () => _inner.GetAnimeStatsAsync(id, user_id),
            null);
    }

    public async Task InsertOrUpdateAnimeStatsAsync(AnimeStats animeStats, string user_id)
    {
        await _guard.RunForUserAsync<bool>(
            "anime_stats.create.insertOrUpdateAnimeStatsAsync",
            user_id,
            Perm.Of(Module.ANIME_STATS, Action.CREATE),
            async () => { await _inner.InsertOrUpdateAnimeStatsAsync(animeStats, user_id); return true; },
            null);
    }

    public Task<AnimeStats> GetSumAnimeStatsAsync(string user_id)
    {
        return _guard.RunForUserAsync(
            "anime_stats.view.getSumAnimeStatsAsync",
            user_id,
            Perm.Of(Module.ANIME_STATS, Action.VIEW),
            () => _inner.GetSumAnimeStatsAsync(user_id),
            null);
    }

}
