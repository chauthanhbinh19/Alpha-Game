using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardMonstersServiceGuard : ICardMonstersService
{
    private readonly CardMonstersService _inner;
    private readonly ServiceGuard _guard;

    public CardMonstersServiceGuard(CardMonstersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardMonstersTypesAsync()
    {
        return _guard.RunAsync(
            "card_monsters.view.getUniqueCardMonstersTypesAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUniqueCardMonstersTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardMonstersIdAsync()
    {
        return _guard.RunAsync(
            "card_monsters.view.getUniqueCardMonstersIdAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUniqueCardMonstersIdAsync(),
            null);
    }

    public Task<List<CardMonsters>> GetCardMonstersAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardMonsters>> GetCardMonstersSimpleAsync()
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersSimpleAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersSimpleAsync(),
            null);
    }

    public Task<List<CardMonsters>> GetCardMonstersWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersWithoutLimitAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardMonstersCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersCountAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardMonsterAsync(CardMonsterCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_monsters.create.insertCardMonsterAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.CREATE),
            () => _inner.InsertCardMonsterAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardMonsterAsync(CardMonsterUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_monsters.update.updateCardMonsterAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateCardMonsterAsync(dto),
            dto);
    }

    public Task<bool> IsCardMonsterDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_monsters.view.isCardMonsterDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.IsCardMonsterDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardMonsters>> GetCardMonstersRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersRandomAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardMonsters>> GetAllCardMonstersAsync(string type)
    {
        return _guard.RunAsync(
            "card_monsters.view.getAllCardMonstersAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetAllCardMonstersAsync(type),
            null);
    }

    public Task<CardMonsters> GetCardMonsterByIdAsync(string id)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonsterByIdAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonsterByIdAsync(id),
            null);
    }

    public Task<List<CardMonsters>> GetCardMonstersWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersWithPriceAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardMonstersWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_monsters.view.getCardMonstersWithPriceCountAsync",
            Perm.Of(Module.CARD_MONSTERS, Action.VIEW),
            () => _inner.GetCardMonstersWithPriceCountAsync(type),
            null);
    }

}
