using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ItemsServiceGuard : IItemsService
{
    private readonly ItemsService _inner;
    private readonly ServiceGuard _guard;

    public ItemsServiceGuard(ItemsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueItemsIdAsync()
    {
        return _guard.RunAsync(
            "items.view.getUniqueItemsIdAsync",
            Perm.Of(Module.ITEMS, Action.VIEW),
            () => _inner.GetUniqueItemsIdAsync(),
            null);
    }

    public Task<List<string>> GetUniqueItemsTypesAsync()
    {
        return _guard.RunAsync(
            "items.view.getUniqueItemsTypesAsync",
            Perm.Of(Module.ITEMS, Action.VIEW),
            () => _inner.GetUniqueItemsTypesAsync(),
            null);
    }

    public Task<List<Items>> GetItemsAsync()
    {
        return _guard.RunAsync(
            "items.view.getItemsAsync",
            Perm.Of(Module.ITEMS, Action.VIEW),
            () => _inner.GetItemsAsync(),
            null);
    }

    public Task<bool> IsItemDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "items.view.isItemDeletedOrInactiveAsync",
            Perm.Of(Module.ITEMS, Action.VIEW),
            () => _inner.IsItemDeletedOrInactiveAsync(id),
            null);
    }

}
