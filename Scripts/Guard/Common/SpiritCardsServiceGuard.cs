using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SpiritCardsServiceGuard : ISpiritCardsService
{
    private readonly SpiritCardsService _inner;
    private readonly ServiceGuard _guard;

    public SpiritCardsServiceGuard(SpiritCardsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueSpiritCardsTypesAsync()
    {
        return _guard.RunAsync(
            "spirit_cards.view.getUniqueSpiritCardsTypesAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetUniqueSpiritCardsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueSpiritCardsIdAsync()
    {
        return _guard.RunAsync(
            "spirit_cards.view.getUniqueSpiritCardsIdAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetUniqueSpiritCardsIdAsync(),
            null);
    }

    public Task<List<SpiritCards>> GetSpiritCardsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<SpiritCards>> GetSpiritCardsSimpleAsync()
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsSimpleAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsSimpleAsync(),
            null);
    }

    public Task<List<SpiritCards>> GetSpiritCardsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsWithoutLimitAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetSpiritCardsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsCountAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSpiritCardAsync(SpiritCardCreateDTO dto)
    {
        return _guard.RunAsync(
            "spirit_cards.create.insertSpiritCardAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.CREATE),
            () => _inner.InsertSpiritCardAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSpiritCardAsync(SpiritCardUpdateDTO dto)
    {
        return _guard.RunAsync(
            "spirit_cards.update.updateSpiritCardAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.UPDATE),
            () => _inner.UpdateSpiritCardAsync(dto),
            dto);
    }

    public Task<bool> IsSpiritCardDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "spirit_cards.view.isSpiritCardDeletedOrInactiveAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.IsSpiritCardDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<SpiritCards>> GetSpiritCardsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsWithPriceAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetSpiritCardsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardsWithPriceCountAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardsWithPriceCountAsync(type),
            null);
    }

    public Task<SpiritCards> GetSpiritCardByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "spirit_cards.view.getSpiritCardByIdAsync",
            Perm.Of(Module.SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetSpiritCardByIdAsync(Id),
            null);
    }

    public Task<SpiritCards> SumPowerSpiritCardsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards.view.sumPowerSpiritCardsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerSpiritCardsPercentAsync(userId),
            null);
    }

}
