using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArenaServiceGuard : IArenaService
{
    private readonly ArenaService _inner;
    private readonly ServiceGuard _guard;

    public ArenaServiceGuard(ArenaService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueTypesAsync()
    {
        return _guard.RunAsync(
            "arena.view.getUniqueTypesAsync",
            Perm.Of(Module.ARENA, Action.VIEW),
            () => _inner.GetUniqueTypesAsync(),
            null);
    }

    public Task<string> GetArenaModeIdAsync(string type)
    {
        return _guard.RunAsync(
            "arena.view.getArenaModeIdAsync",
            Perm.Of(Module.ARENA, Action.VIEW),
            () => _inner.GetArenaModeIdAsync(type),
            null);
    }

    public Task<Dictionary<string, int>> GetArenaParticipantByRankingAsync(string arena_id)
    {
        return _guard.RunAsync(
            "arena.view.getArenaParticipantByRankingAsync",
            Perm.Of(Module.ARENA, Action.VIEW),
            () => _inner.GetArenaParticipantByRankingAsync(arena_id),
            null);
    }

    public Task<int> GetArenaParticipantPointAsync(string user_id, string arena_id)
    {
        return _guard.RunForUserAsync(
            "arena.view.getArenaParticipantPointAsync",
            user_id,
            Perm.Of(Module.ARENA, Action.VIEW),
            () => _inner.GetArenaParticipantPointAsync(user_id, arena_id),
            null);
    }

    public async Task InsertArenaParticipantAsync(string user_id, string arena_id)
    {
        await _guard.RunForUserAsync<bool>(
            "arena.create.insertArenaParticipantAsync",
            user_id,
            Perm.Of(Module.ARENA, Action.CREATE),
            async () => { await _inner.InsertArenaParticipantAsync(user_id, arena_id); return true; },
            null);
    }

}
