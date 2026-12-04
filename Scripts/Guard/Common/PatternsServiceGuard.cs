using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PatternsServiceGuard : IPatternsService
{
    private readonly PatternsService _inner;
    private readonly ServiceGuard _guard;

    public PatternsServiceGuard(PatternsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Patterns>> GetAllPatternsAsync()
    {
        return _guard.RunAsync(
            "patterns.view.getAllPatternsAsync",
            Perm.Of(Module.PATTERNS, Action.VIEW),
            () => _inner.GetAllPatternsAsync(),
            null);
    }

    public Task<Patterns> GetPatternByIdAsync(string patternId)
    {
        return _guard.RunAsync(
            "patterns.view.getPatternByIdAsync",
            Perm.Of(Module.PATTERNS, Action.VIEW),
            () => _inner.GetPatternByIdAsync(patternId),
            null);
    }

    public Patterns GetPatternFromCache(string patternId)
    {
        return _guard.RunSync(
            "patterns.view.getPatternFromCache",
            Perm.Of(Module.PATTERNS, Action.VIEW),
            () => _inner.GetPatternFromCache(patternId),
            null);
    }

    public async Task InitializeMasterDataAsync()
    {
        await _guard.RunAsync<bool>(
            "patterns.update.initializeMasterDataAsync",
            null,
            async () => { await _inner.InitializeMasterDataAsync(); return true; },
            null, true);
    }

}
