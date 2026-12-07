using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardSoldiersServiceGuard : ICardSoldiersService
{
    private readonly CardSoldiersService _inner;
    private readonly ServiceGuard _guard;

    public CardSoldiersServiceGuard(CardSoldiersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardSoldiersTypesAsync()
    {
        return _guard.RunAsync(
            "card_soldiers.view.getUniqueCardSoldiersTypesAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUniqueCardSoldiersTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardSoldiersIdAsync()
    {
        return _guard.RunAsync(
            "card_soldiers.view.getUniqueCardSoldiersIdAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUniqueCardSoldiersIdAsync(),
            null);
    }

    public Task<List<CardSoldiers>> GetCardSoldiersAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardSoldiers>> GetCardSoldiersSimpleAsync()
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersSimpleAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersSimpleAsync(),
            null);
    }

    public Task<List<CardSoldiers>> GetCardSoldiersWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersWithoutLimitAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardSoldiersCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersCountAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardSoldierAsync(CardSoldierCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_soldiers.create.insertCardSoldierAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.CREATE),
            () => _inner.InsertCardSoldierAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardSoldierAsync(CardSoldierUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_soldiers.update.updateCardSoldierAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateCardSoldierAsync(dto),
            dto);
    }

    public Task<bool> IsCardSoldierDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_soldiers.view.isCardSoldierDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.IsCardSoldierDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardSoldiers>> GetCardSoldiersRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersRandomAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardSoldiers>> GetAllCardSoldiersAsync(string type)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getAllCardSoldiersAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetAllCardSoldiersAsync(type),
            null);
    }

    public Task<CardSoldiers> GetCardSoldierByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldierByIdAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldierByIdAsync(Id),
            null);
    }

    public Task<List<CardSoldiers>> GetCardSoldiersWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersWithPriceAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardSoldiersWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_soldiers.view.getCardSoldiersWithPriceCountAsync",
            Perm.Of(Module.CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetCardSoldiersWithPriceCountAsync(type),
            null);
    }

}
