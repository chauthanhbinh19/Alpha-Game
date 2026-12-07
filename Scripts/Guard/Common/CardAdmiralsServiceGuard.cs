using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardAdmiralsServiceGuard : ICardAdmiralsService
{
    private readonly CardAdmiralsService _inner;
    private readonly ServiceGuard _guard;

    public CardAdmiralsServiceGuard(CardAdmiralsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCardAdmiralsTypesAsync()
    {
        return _guard.RunAsync(
            "card_admirals.view.getUniqueCardAdmiralsTypesAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUniqueCardAdmiralsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueCardAdmiralsIdAsync()
    {
        return _guard.RunAsync(
            "card_admirals.view.getUniqueCardAdmiralsIdAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUniqueCardAdmiralsIdAsync(),
            null);
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsSimpleAsync()
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsSimpleAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsSimpleAsync(),
            null);
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsWithoutLimitAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCardAdmiralsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsCountAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardAdmiralAsync(CardAdmiralCreateDTO dto)
    {
        return _guard.RunAsync(
            "card_admirals.create.insertCardAdmiralAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.CREATE),
            () => _inner.InsertCardAdmiralAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardAdmiralAsync(CardAdmiralUpdateDTO dto)
    {
        return _guard.RunAsync(
            "card_admirals.update.updateCardAdmiralAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateCardAdmiralAsync(dto),
            dto);
    }

    public Task<bool> IsCardAdmiralDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "card_admirals.view.isCardAdmiralDeletedOrInactiveAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.IsCardAdmiralDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsRandomAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsRandomAsync(type, pageSize),
            null);
    }

    public Task<List<CardAdmirals>> GetAllCardAdmiralsAsync(string type)
    {
        return _guard.RunAsync(
            "card_admirals.view.getAllCardAdmiralsAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetAllCardAdmiralsAsync(type),
            null);
    }

    public Task<CardAdmirals> GetCardAdmiralByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralByIdAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralByIdAsync(Id),
            null);
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsWithPriceAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetCardAdmiralsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "card_admirals.view.getCardAdmiralsWithPriceCountAsync",
            Perm.Of(Module.CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetCardAdmiralsWithPriceCountAsync(type),
            null);
    }

}
