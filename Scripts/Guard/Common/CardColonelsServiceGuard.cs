using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardColonelsServiceGuard : ICardColonelsService
{
    private readonly CardColonelsService _inner;
    private readonly ServiceGuard _guard;

    public CardColonelsServiceGuard(CardColonelsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardColonelsTypesAsync()
    {
        return _guard.RunAsync(
            "card_colonels.view.getUniqueCardColonelsTypesAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetUniqueCardColonelsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardColonelsIdAsync()
    {
        return _guard.RunAsync(
            "card_colonels.view.getUniqueCardColonelsIdAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetUniqueCardColonelsIdAsync(),
            null);
    }

    public Task<List<CardColonels>> GetCardColonelsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardColonels>> GetCardColonelsSimpleAsync()
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsSimpleAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsSimpleAsync(),
            null);
    }

    public Task<List<CardColonels>> GetCardColonelsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsWithoutLimitAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardColonelsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsCountAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardColonelAsync(CardColonelCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_colonels.create.insertCardColonelAsync",
            Perm.Of(Module.CARD_COLONELS, Action.CREATE),
            () => _inner.InsertCardColonelAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardColonelAsync(CardColonelUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_colonels.update.updateCardColonelAsync",
            Perm.Of(Module.CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateCardColonelAsync(dto),
            dto);
    }

    public Task<bool> IsCardColonelDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_colonels.view.isCardColonelDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.IsCardColonelDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardColonels>> GetCardColonelsRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsRandomAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardColonels>> GetAllCardColonelsAsync(string type)
    {
        return _guard.RunAsync(
            "card_colonels.view.getAllCardColonelsAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetAllCardColonelsAsync(type),
            null);
    }

    public Task<CardColonels> GetCardColonelByIdAsync(string id)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelByIdAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelByIdAsync(id),
            null);
    }

    public Task<List<CardColonels>> GetCardColonelsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsWithPriceAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardColonelsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_colonels.view.getCardColonelsWithPriceCountAsync",
            Perm.Of(Module.CARD_COLONELS, Action.VIEW),
            () => _inner.GetCardColonelsWithPriceCountAsync(type),
            null);
    }

}
