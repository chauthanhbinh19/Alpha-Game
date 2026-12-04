using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserItemsServiceGuard : IUserItemsService
{
    private readonly UserItemsService _inner;
    private readonly ServiceGuard _guard;

    public UserItemsServiceGuard(UserItemsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Items>> GetUserItemsAsync(string userId, string search, string type, int pageSize, int offset)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getUserItemsAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetUserItemsAsync(userId, search, type, pageSize, offset),
            null);
    }

    public Task<int> GetUserItemsCountAsync(string userId, string search, string type)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getUserItemsCountAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetUserItemsCountAsync(userId, search, type),
            null);
    }

    public Task<Items> GetUserItemByNameAsync(string userId, string itemName)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getUserItemByNameAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetUserItemByNameAsync(userId, itemName),
            null);
    }

    public Task<Items> GetUserItemByCodeNameAsync(string userId, string codeName)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getUserItemByCodeNameAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetUserItemByCodeNameAsync(userId, codeName),
            null);
    }

    public Task<ItemExperienceDTO> GetUserItemExperienceByCodeNameAsync(string userId, string codeName)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getUserItemExperienceByCodeNameAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetUserItemExperienceByCodeNameAsync(userId, codeName),
            null);
    }

    public Task<bool> InsertUserItemAsync(string userId, Items item, double quantity)
    {
        return _guard.RunForUserAsync(
            "user_items.create.insertUserItemAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.CREATE),
            () => _inner.InsertUserItemAsync(userId, item, quantity),
            null);
    }

    public Task<Items> UpdateUserItemQuantityAsync(string userId, Items item)
    {
        return _guard.RunForUserAsync(
            "user_items.update.updateUserItemQuantityAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.UPDATE),
            () => _inner.UpdateUserItemQuantityAsync(userId, item),
            null);
    }

    public Task<Items> UpdateUserItemQuantityAsync(string userId, Items item, double quantity)
    {
        return _guard.RunForUserAsync(
            "user_items.update.updateUserItemQuantityAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.UPDATE),
            () => _inner.UpdateUserItemQuantityAsync(userId, item, quantity),
            null);
    }

    public Task<bool> InsertOrUpdateUserItemAsync(string userId, Items item, double quantity)
    {
        return _guard.RunForUserAsync(
            "user_items.create.insertOrUpdateUserItemAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.CREATE),
            () => _inner.InsertOrUpdateUserItemAsync(userId, item, quantity),
            null);
    }

    public Task<bool> InsertOrUpdateUserItemsBatchAsync(string userId, List<(Items item, double quantity)> items)
    {
        return _guard.RunForUserAsync(
            "user_items.create.insertOrUpdateUserItemsBatchAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.CREATE),
            () => _inner.InsertOrUpdateUserItemsBatchAsync(userId, items),
            null);
    }

    public List<Items> GetItemForLevelAsync(string userId, string type)
    {
        return _guard.RunForUserSync(
            "user_items.view.getItemForLevelAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetItemForLevelAsync(userId, type),
            null);
    }

    public Task<List<Items>> GetItemForBreakthourghAsync(string userId, string type)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getItemForBreakthourghAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetItemForBreakthourghAsync(userId, type),
            null);
    }

    public Task<List<Items>> GetItemForRankAsync(string userId, string type)
    {
        return _guard.RunForUserAsync(
            "user_items.view.getItemForRankAsync",
            userId,
            Perm.Of(Module.USER_ITEMS, Action.VIEW),
            () => _inner.GetItemForRankAsync(userId, type),
            null);
    }

}
