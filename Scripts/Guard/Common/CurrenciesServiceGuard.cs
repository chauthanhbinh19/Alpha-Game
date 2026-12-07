using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CurrenciesServiceGuard : ICurrenciesService
{
    private readonly CurrenciesService _inner;
    private readonly ServiceGuard _guard;

    public CurrenciesServiceGuard(CurrenciesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Currencies>> GetCurrencyListAsync()
    {
        return _guard.RunAsync(
            "currencies.view.getCurrencyListAsync",
            Perm.Of(Module.CURRENCIES, Action.VIEW),
            () => _inner.GetCurrencyListAsync(),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCurrencyAsync(CurrencyCreateDTO dto)
    {
        return _guard.RunAsync(
            "currencies.create.insertCurrencyAsync",
            Perm.Of(Module.CURRENCIES, Action.CREATE),
            () => _inner.InsertCurrencyAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrencyAsync(CurrencyUpdateDTO dto)
    {
        return _guard.RunAsync(
            "currencies.update.updateCurrencyAsync",
            Perm.Of(Module.CURRENCIES, Action.UPDATE),
            () => _inner.UpdateCurrencyAsync(dto),
            dto);
    }

    public Task<Currencies> GetCurrencyByIdAsync(string id)
    {
        return _guard.RunAsync(
            "currencies.view.getCurrencyByIdAsync",
            Perm.Of(Module.CURRENCIES, Action.VIEW),
            () => _inner.GetCurrencyByIdAsync(id),
            null);
    }

}
