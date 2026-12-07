using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardSpellsServiceGuard : ICardSpellsService
{
    private readonly CardSpellsService _inner;
    private readonly ServiceGuard _guard;

    public CardSpellsServiceGuard(CardSpellsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardSpellsTypesAsync()
    {
        return _guard.RunAsync(
            "card_spells.view.getUniqueCardSpellsTypesAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetUniqueCardSpellsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardSpellsIdAsync()
    {
        return _guard.RunAsync(
            "card_spells.view.getUniqueCardSpellsIdAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetUniqueCardSpellsIdAsync(),
            null);
    }

    public Task<List<CardSpells>> GetCardSpellsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardSpells>> GetCardSpellsSimpleAsync()
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsSimpleAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsSimpleAsync(),
            null);
    }

    public Task<List<CardSpells>> GetCardSpellsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsWithoutLimitAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardSpellsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsCountAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardSpellAsync(CardSpellCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_spells.create.insertCardSpellAsync",
            Perm.Of(Module.CARD_SPELLS, Action.CREATE),
            () => _inner.InsertCardSpellAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardSpellAsync(CardSpellUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_spells.update.updateCardSpellAsync",
            Perm.Of(Module.CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateCardSpellAsync(dto),
            dto);
    }

    public Task<bool> IsCardSpellDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_spells.view.isCardSpellDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.IsCardSpellDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardSpells>> GetCardSpellsRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsRandomAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardSpells>> GetAllCardSpellsAsync(string type)
    {
        return _guard.RunAsync(
            "card_spells.view.getAllCardSpellsAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetAllCardSpellsAsync(type),
            null);
    }

    public Task<CardSpells> GetCardSpellByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellByIdAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellByIdAsync(Id),
            null);
    }

    public Task<List<CardSpells>> GetCardSpellsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsWithPriceAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardSpellsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_spells.view.getCardSpellsWithPriceCountAsync",
            Perm.Of(Module.CARD_SPELLS, Action.VIEW),
            () => _inner.GetCardSpellsWithPriceCountAsync(type),
            null);
    }

}
