using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardSpellsGalleryServiceGuard : ICardSpellsGalleryService
{
    private readonly CardSpellsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardSpellsGalleryServiceGuard(CardSpellsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardSpells>> GetCardSpellsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.view.getCardSpellsCollectionAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.VIEW),
            () => _inner.GetCardSpellsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardSpellsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_spells_gallery.view.getCardSpellsCountAsync",
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.VIEW),
            () => _inner.GetCardSpellsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardSpellGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.create.insertCardSpellGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.CREATE),
            () => _inner.InsertCardSpellGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSpellGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateStatusCardSpellGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardSpellGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSpellsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateBatchStatusCardSpellsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardSpellsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardSpellGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateTempStarCardSpellGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardSpellGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardSpellGalleryAsync(string userId, string cardSpellId)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateCurrentStarCardSpellGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardSpellGalleryAsync(userId, cardSpellId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardSpellsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateBatchCurrentStarCardSpellsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardSpellsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardSpellsGalleryAsync(string userId, List<CardSpells> cardSpells)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.create.insertBatchCardSpellsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardSpellsGalleryAsync(userId, cardSpells),
            null);
    }

    public Task<CardSpells> GetCardSpellCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.view.getCardSpellCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.VIEW),
            () => _inner.GetCardSpellCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardSpellGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.update.updateCardSpellGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardSpellGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardSpells> SumPowerCardSpellsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_spells_gallery.view.sumPowerCardSpellsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SPELLS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardSpellsGalleryAsync(userId),
            null);
    }

}
