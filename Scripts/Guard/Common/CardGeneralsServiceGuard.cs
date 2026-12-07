using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardGeneralsServiceGuard : ICardGeneralsService
{
    private readonly CardGeneralsService _inner;
    private readonly ServiceGuard _guard;

    public CardGeneralsServiceGuard(CardGeneralsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardGeneralsTypesAsync()
    {
        return _guard.RunAsync(
            "card_generals.view.getUniqueCardGeneralsTypesAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetUniqueCardGeneralsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardGeneralsIdAsync()
    {
        return _guard.RunAsync(
            "card_generals.view.getUniqueCardGeneralsIdAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetUniqueCardGeneralsIdAsync(),
            null);
    }

    public Task<List<CardGenerals>> GetCardGeneralsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardGenerals>> GetCardGeneralsSimpleAsync()
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsSimpleAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsSimpleAsync(),
            null);
    }

    public Task<List<CardGenerals>> GetCardGeneralsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsWithoutLimitAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardGeneralsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsCountAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardGeneralAsync(CardGeneralCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_generals.create.insertCardGeneralAsync",
            Perm.Of(Module.CARD_GENERALS, Action.CREATE),
            () => _inner.InsertCardGeneralAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardGeneralAsync(CardGeneralUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_generals.update.updateCardGeneralAsync",
            Perm.Of(Module.CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateCardGeneralAsync(dto),
            dto);
    }

    public Task<bool> IsCardGeneralDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_generals.view.isCardGeneralDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.IsCardGeneralDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardGenerals>> GetCardGeneralsRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsRandomAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardGenerals>> GetAllCardGeneralsAsync(string type)
    {
        return _guard.RunAsync(
            "card_generals.view.getAllCardGeneralsAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetAllCardGeneralsAsync(type),
            null);
    }

    public Task<CardGenerals> GetCardGeneralByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralByIdAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralByIdAsync(Id),
            null);
    }

    public Task<List<CardGenerals>> GetCardGeneralsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsWithPriceAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardGeneralsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_generals.view.getCardGeneralsWithPriceCountAsync",
            Perm.Of(Module.CARD_GENERALS, Action.VIEW),
            () => _inner.GetCardGeneralsWithPriceCountAsync(type),
            null);
    }

}
