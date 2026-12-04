using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserGameItemCatalogServiceGuard : IUserGameItemCatalogService
{
    private readonly IUserGameItemCatalogService _inner;
    private readonly ServiceGuard _guard;

    public UserGameItemCatalogServiceGuard(UserGameItemCatalogService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogAsync(string userId, string search, string objectType, string rare, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "user_game_item_catalog.view.getUserGameItemCatalogAsync",
            userId,
            Perm.Of(Module.USER_GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetUserGameItemCatalogAsync(userId, search, objectType, rare, pageSize, offset),
            null);
    }

    public Task<int> GetUserGameItemCatalogCountAsync(string userId, string search, string objectType, string rare)
    {
        return _guard.RunForUserAsync(
            "user_game_item_catalog.view.getUserGameItemCatalogCountAsync",
            userId,
            Perm.Of(Module.USER_GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetUserGameItemCatalogCountAsync(userId, search, objectType, rare),
            null);
    }

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogSimpleAsync()
    {
        return _guard.RunAsync(
            "user_game_item_catalog.view.getUserGameItemCatalogSimpleAsync",
            Perm.Of(Module.USER_GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetUserGameItemCatalogSimpleAsync(),
            null);
    }

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "user_game_item_catalog.view.getUserGameItemCatalogWithoutLimitAsync",
            Perm.Of(Module.USER_GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetUserGameItemCatalogWithoutLimitAsync(),
            null);
    }

    public Task<UserGameItemCatalog> GetUserGameItemCatalogByIdAsync(string objectId, string objectType)
    {
        return _guard.RunAsync(
            "user_game_item_catalog.view.getUserGameItemCatalogByIdAsync",
            Perm.Of(Module.USER_GAME_ITEM_CATALOG, Action.VIEW),
            () => _inner.GetUserGameItemCatalogByIdAsync(objectId, objectType),
            null);
    }

}
