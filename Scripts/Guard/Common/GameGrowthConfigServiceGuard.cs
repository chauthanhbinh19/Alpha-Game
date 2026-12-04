using System.Threading.Tasks;
using System.Collections.Generic;
using Game.Core;
using Game.Core.Permissions;

public sealed class GameGrowthConfigServiceGuard : IGameGrowthConfigService
{
    private readonly GameGrowthConfigService _inner;
    private readonly ServiceGuard _guard;

    public GameGrowthConfigServiceGuard(GameGrowthConfigService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<GameGrowthConfig>> GetConfigAsync(string objectType, string growthType, int currentLevel)
    {
        return _guard.RunAsync(
            "game_growth_config.view.getConfigAsync",
            Perm.Of(Module.GAME_GROWTH_CONFIG, Action.VIEW),
            () => _inner.GetConfigAsync(objectType, growthType, currentLevel),
            null);
    }

    public Task<List<GameGrowthConfig>> GetConfigsByObjectTypeAsync(string objectType)
    {
        return _guard.RunAsync(
            "game_growth_config.view.getConfigsByObjectTypeAsync",
            Perm.Of(Module.GAME_GROWTH_CONFIG, Action.VIEW),
            () => _inner.GetConfigsByObjectTypeAsync(objectType),
            null);
    }

    public async Task ClearCacheAsync()
    {
        await _guard.RunAsync<bool>(
            "game_growth_config.update.clearCacheAsync",
            Perm.Of(Module.GAME_GROWTH_CONFIG, Action.UPDATE),
            async () => { await _inner.ClearCacheAsync(); return true; },
            null);
    }

}
