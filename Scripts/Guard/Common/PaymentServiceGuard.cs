using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PaymentServiceGuard : IPaymentService
{
    private readonly PaymentService _inner;
    private readonly ServiceGuard _guard;

    public PaymentServiceGuard(PaymentService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<TopupResponseDTO> ProcessPackagePaymentAsync(string userId,
        ShopPackageModel package,
        string idempotencyKey = null,
        string actionType = "DIRECT_BUY",
        string providerTxId = null,
        string provider = "GOOGLE_PLAY",
        string currencyCode = "VND",
        decimal exchangeRateUsdToLocal = 25000m)
    {
        return _guard.RunForUserAsync(
            "payment.manage.processPackagePaymentAsync",
            userId,
            Perm.Of(Module.PAYMENT, Action.MANAGE),
            () => _inner.ProcessPackagePaymentAsync(userId, package, idempotencyKey, actionType, providerTxId, provider, currencyCode, exchangeRateUsdToLocal),
            null);
    }

    public Task<List<string>> GetAllCategoriesAsync()
    {
        return _guard.RunAsync(
            "payment.view.getAllCategoriesAsync",
            Perm.Of(Module.PAYMENT, Action.VIEW),
            () => _inner.GetAllCategoriesAsync(),
            null);
    }

    public Task<List<ShopPackageModel>> GetAllActivePackagesAsync(string categoryFilter = null)
    {
        return _guard.RunAsync(
            "payment.view.getAllActivePackagesAsync",
            Perm.Of(Module.PAYMENT, Action.VIEW),
            () => _inner.GetAllActivePackagesAsync(categoryFilter),
            null);
    }

    public Task<ShopPackageModel> GetPackageByIdAsync(string packageId)
    {
        return _guard.RunAsync(
            "payment.view.getPackageByIdAsync",
            Perm.Of(Module.PAYMENT, Action.VIEW),
            () => _inner.GetPackageByIdAsync(packageId),
            null);
    }

}
