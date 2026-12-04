using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class GameConfigServiceGuard : IGameConfigService
{
    private readonly GameConfigService _inner;
    private readonly ServiceGuard _guard;

    public GameConfigServiceGuard(GameConfigService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<GameConfig> GetGameConfigAsync(string objectType, string objectColumn)
    {
        return _guard.RunAsync(
            "game_config.view.getGameConfigAsync",
            Perm.Of(Module.GAME_CONFIG, Action.VIEW),
            () => _inner.GetGameConfigAsync(objectType, objectColumn),
            null);
    }

    public Task<List<GameConfig>> GetAllGameConfigsAsync()
    {
        return _guard.RunAsync(
            "game_config.view.getAllGameConfigsAsync",
            Perm.Of(Module.GAME_CONFIG, Action.VIEW),
            () => _inner.GetAllGameConfigsAsync(),
            null);
    }

}
