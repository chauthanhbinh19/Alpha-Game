using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardLivesServiceGuard : ICardLivesService
{
    private readonly CardLivesService _inner;
    private readonly ServiceGuard _guard;

    public CardLivesServiceGuard(CardLivesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardLivesTypesAsync()
    {
        return _guard.RunAsync(
            "card_lives.view.getUniqueCardLivesTypesAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetUniqueCardLivesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardLivesIdAsync()
    {
        return _guard.RunAsync(
            "card_lives.view.getUniqueCardLivesIdAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetUniqueCardLivesIdAsync(),
            null);
    }

    public Task<List<CardLives>> GetCardLivesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardLives>> GetCardLivesSimpleAsync()
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesSimpleAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesSimpleAsync(),
            null);
    }

    public Task<List<CardLives>> GetCardLivesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesWithoutLimitAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardLivesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesCountAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardLifeAsync(CardLifeCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_lives.create.insertCardLifeAsync",
            Perm.Of(Module.CARD_LIVES, Action.CREATE),
            () => _inner.InsertCardLifeAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardLifeAsync(CardLifeUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_lives.update.updateCardLifeAsync",
            Perm.Of(Module.CARD_LIVES, Action.UPDATE),
            () => _inner.UpdateCardLifeAsync(dto),
            dto);
    }

    public Task<bool> IsCardLifeDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_lives.view.isCardLifeDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.IsCardLifeDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardLives>> GetCardLivesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesWithPriceAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardLivesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLivesWithPriceCountAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLivesWithPriceCountAsync(type),
            null);
    }

    public Task<CardLives> GetCardLifeByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_lives.view.getCardLifeByIdAsync",
            Perm.Of(Module.CARD_LIVES, Action.VIEW),
            () => _inner.GetCardLifeByIdAsync(Id),
            null);
    }

    public Task<CardLives> SumPowerCardLivesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_lives.view.sumPowerCardLivesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerCardLivesPercentAsync(userId),
            null);
    }

}
