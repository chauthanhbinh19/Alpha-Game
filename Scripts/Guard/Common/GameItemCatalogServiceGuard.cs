using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class GameItemCatalogServiceGuard : IGameItemCatalogService
{
    private readonly IGameItemCatalogService _inner;
    private readonly ServiceGuard _guard;

    public GameItemCatalogServiceGuard(GameItemCatalogService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<GameItemCatalog>> GetGameItemCatalogAsync(string search, string objectType, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "game_item_catalog.view.getGameItemCatalogAsync",
            Perm.Of(Module.GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetGameItemCatalogAsync(search, objectType, rare, pageSize, offset),
            null);
    }

    public Task<List<GameItemCatalog>> GetGameItemCatalogSimpleAsync()
    {
        return _guard.RunAsync(
            "game_item_catalog.view.getGameItemCatalogSimpleAsync",
            Perm.Of(Module.GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetGameItemCatalogSimpleAsync(),
            null);
    }

    public Task<List<GameItemCatalog>> GetGameItemCatalogWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "game_item_catalog.view.getGameItemCatalogWithoutLimitAsync",
            Perm.Of(Module.GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetGameItemCatalogWithoutLimitAsync(),
            null);
    }

    public Task<GameItemCatalog> GetGameItemCatalogByIdAsync(string objectId)
    {
        return _guard.RunAsync(
            "game_item_catalog.view.getGameItemCatalogByIdAsync",
            Perm.Of(Module.GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetGameItemCatalogByIdAsync(objectId),
            null);
    }

}
