using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardMilitariesServiceGuard : ICardMilitariesService
{
    private readonly CardMilitariesService _inner;
    private readonly ServiceGuard _guard;

    public CardMilitariesServiceGuard(CardMilitariesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardMilitariesTypesAsync()
    {
        return _guard.RunAsync(
            "card_militaries.view.getUniqueCardMilitariesTypesAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUniqueCardMilitariesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardMilitariesIdAsync()
    {
        return _guard.RunAsync(
            "card_militaries.view.getUniqueCardMilitariesIdAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUniqueCardMilitariesIdAsync(),
            null);
    }

    public Task<List<CardMilitaries>> GetCardMilitariesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardMilitaries>> GetCardMilitariesSimpleAsync()
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesSimpleAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesSimpleAsync(),
            null);
    }

    public Task<List<CardMilitaries>> GetCardMilitariesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesWithoutLimitAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardMilitariesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesCountAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardMilitaryAsync(CardMilitaryCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_militaries.create.insertCardMilitaryAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.CREATE),
            () => _inner.InsertCardMilitaryAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardMilitaryAsync(CardMilitaryUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_militaries.update.updateCardMilitaryAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateCardMilitaryAsync(dto),
            dto);
    }

    public Task<bool> IsCardMilitaryDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_militaries.view.isCardMilitaryDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.IsCardMilitaryDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardMilitaries>> GetCardMilitariesRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesRandomAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardMilitaries>> GetAllCardMilitariesAsync(string type)
    {
        return _guard.RunAsync(
            "card_militaries.view.getAllCardMilitariesAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetAllCardMilitariesAsync(type),
            null);
    }

    public Task<CardMilitaries> GetCardMilitaryByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitaryByIdAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitaryByIdAsync(Id),
            null);
    }

    public Task<List<CardMilitaries>> GetCardMilitariesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesWithPriceAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardMilitariesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_militaries.view.getCardMilitariesWithPriceCountAsync",
            Perm.Of(Module.CARD_MILITARIES, Action.VIEW),
            () => _inner.GetCardMilitariesWithPriceCountAsync(type),
            null);
    }

}
