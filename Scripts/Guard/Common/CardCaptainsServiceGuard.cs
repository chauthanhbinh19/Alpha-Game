using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardCaptainsServiceGuard : ICardCaptainsService
{
    private readonly CardCaptainsService _inner;
    private readonly ServiceGuard _guard;

    public CardCaptainsServiceGuard(CardCaptainsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardCaptainsTypesAsync()
    {
        return _guard.RunAsync(
            "card_captains.view.getUniqueCardCaptainsTypesAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUniqueCardCaptainsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardCaptainsIdAsync()
    {
        return _guard.RunAsync(
            "card_captains.view.getUniqueCardCaptainsIdAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUniqueCardCaptainsIdAsync(),
            null);
    }

    public Task<List<CardCaptains>> GetCardCaptainsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardCaptains>> GetCardCaptainsSimpleAsync()
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsSimpleAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsSimpleAsync(),
            null);
    }

    public Task<List<CardCaptains>> GetCardCaptainsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsWithoutLimitAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardCaptainsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsCountAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardCaptainAsync(CardCaptainCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_captains.create.insertCardCaptainAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.CREATE),
            () => _inner.InsertCardCaptainAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardCaptainAsync(CardCaptainUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_captains.update.updateCardCaptainAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateCardCaptainAsync(dto),
            dto);
    }

    public Task<bool> IsCardCaptainDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_captains.view.isCardCaptainDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.IsCardCaptainDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardCaptains>> GetCardCaptainsRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsRandomAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardCaptains>> GetAllCardCaptainsAsync(string type)
    {
        return _guard.RunAsync(
            "card_captains.view.getAllCardCaptainsAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetAllCardCaptainsAsync(type),
            null);
    }

    public Task<CardCaptains> GetCardCaptainByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainByIdAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainByIdAsync(Id),
            null);
    }

    public Task<List<CardCaptains>> GetCardCaptainsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsWithPriceAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardCaptainsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_captains.view.getCardCaptainsWithPriceCountAsync",
            Perm.Of(Module.CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetCardCaptainsWithPriceCountAsync(type),
            null);
    }

}
