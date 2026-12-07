using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ShopsServiceGuard : IShopsService
{
    private readonly ShopsService _inner;
    private readonly ServiceGuard _guard;

    public ShopsServiceGuard(ShopsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<string> GetShopIdByCodeNameAsync(string shopCodeName)
    {
        return _guard.RunAsync(
            "shops.view.getShopIdByCodeNameAsync",
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetShopIdByCodeNameAsync(shopCodeName),
            null);
    }

    public Task<List<int>> GetDistinctSequencesAsync(string shopId)
    {
        return _guard.RunAsync(
            "shops.view.getDistinctSequencesAsync",
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetDistinctSequencesAsync(shopId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertShopAsync(Shops shop)
    {
        return _guard.RunAsync(
            "shops.create.insertShopAsync",
            Perm.Of(Module.SHOPS, Action.CREATE),
            () => _inner.InsertShopAsync(shop),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateShopDetailsBatchAsync(Shops shop)
    {
        return _guard.RunAsync(
            "shops.create.insertOrUpdateShopDetailsBatchAsync",
            Perm.Of(Module.SHOPS, Action.CREATE),
            () => _inner.InsertOrUpdateShopDetailsBatchAsync(shop),
            null);
    }

    public Task<List<string>> GetShopCodeNamesAsync(string shopType = null)
    {
        return _guard.RunAsync(
            "shops.view.getShopCodeNamesAsync",
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetShopCodeNamesAsync(shopType),
            null);
    }

    public Task<List<Currencies>> GetCurrenciesByShopAsync(string userId, ShopRequestDTO shopRequestDTO)
    {
        return _guard.RunForUserAsync(
            "shops.view.getCurrenciesByShopAsync",
            userId,
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetCurrenciesByShopAsync(userId, shopRequestDTO),
            shopRequestDTO);
    }

    public Task<ShopDTO> GetShopsAsync(ShopRequestDTO shopRequestDTO)
    {
        return _guard.RunAsync(
            "shops.view.getShopsAsync",
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetShopsAsync(shopRequestDTO),
            shopRequestDTO);
    }

    public Task<ShopDTO> GetUserShopsAsync(string userId, ShopRequestDTO shopRequestDTO)
    {
        return _guard.RunForUserAsync(
            "shops.view.getUserShopsAsync",
            userId,
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetUserShopsAsync(userId, shopRequestDTO),
            shopRequestDTO);
    }

    public Task<int> GetShopItemCountAsync(ShopRequestDTO shopRequestDTO)
    {
        return _guard.RunAsync(
            "shops.view.getShopItemCountAsync",
            Perm.Of(Module.SHOPS, Action.VIEW),
            () => _inner.GetShopItemCountAsync(shopRequestDTO),
            shopRequestDTO);
    }

}
