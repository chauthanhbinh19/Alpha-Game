using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardHeroesServiceGuard : ICardHeroesService
{
    private readonly CardHeroesService _inner;
    private readonly ServiceGuard _guard;

    public CardHeroesServiceGuard(CardHeroesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardHeroesTypesAsync()
    {
        return _guard.RunAsync(
            "card_heroes.view.getUniqueCardHeroesTypesAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetUniqueCardHeroesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardHeroesIdAsync()
    {
        return _guard.RunAsync(
            "card_heroes.view.getUniqueCardHeroesIdAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetUniqueCardHeroesIdAsync(),
            null);
    }

    public Task<List<CardHeroes>> GetCardHeroesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardHeroes>> GetCardHeroesSimpleAsync()
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesSimpleAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesSimpleAsync(),
            null);
    }

    public Task<List<CardHeroes>> GetCardHeroesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesWithoutLimitAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardHeroesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesCountAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardHeroAsync(CardHeroCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_heroes.create.insertCardHeroAsync",
            Perm.Of(Module.CARD_HEROES, Action.CREATE),
            () => _inner.InsertCardHeroAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardHeroAsync(CardHeroUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_heroes.update.updateCardHeroAsync",
            Perm.Of(Module.CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateCardHeroAsync(dto),
            dto);
    }

    public Task<bool> IsCardHeroDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_heroes.view.isCardHeroDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.IsCardHeroDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardHeroes>> GetCardHeroesRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesRandomAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardHeroes>> GetAllCardHeroesAsync(string type)
    {
        return _guard.RunAsync(
            "card_heroes.view.getAllCardHeroesAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetAllCardHeroesAsync(type),
            null);
    }

    public Task<int> GetMaxQuantityAsync(string Id)
    {
        return _guard.RunAsync(
            "card_heroes.view.getMaxQuantityAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetMaxQuantityAsync(Id),
            null);
    }

    public Task<CardHeroes> GetCardHeroByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroByIdAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroByIdAsync(Id),
            null);
    }

    public Task<List<CardHeroes>> GetCardHeroesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesWithPriceAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardHeroesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_heroes.view.getCardHeroesWithPriceCountAsync",
            Perm.Of(Module.CARD_HEROES, Action.VIEW),
            () => _inner.GetCardHeroesWithPriceCountAsync(type),
            null);
    }

}
