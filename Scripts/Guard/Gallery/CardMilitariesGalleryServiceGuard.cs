using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardMilitariesGalleryServiceGuard : ICardMilitariesGalleryService
{
    private readonly CardMilitariesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardMilitariesGalleryServiceGuard(CardMilitariesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardMilitaries>> GetCardMilitariesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.view.getCardMilitariesCollectionAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.VIEW),
            () => _inner.GetCardMilitariesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardMilitariesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_militaries_gallery.view.getCardMilitariesCountAsync",
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.VIEW),
            () => _inner.GetCardMilitariesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardMilitaryGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.create.insertCardMilitaryGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.CREATE),
            () => _inner.InsertCardMilitaryGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMilitaryGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateStatusCardMilitaryGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardMilitaryGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMilitariesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateBatchStatusCardMilitariesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardMilitariesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardMilitaryGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateTempStarCardMilitaryGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardMilitaryGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardMilitaryGalleryAsync(string userId, string cardMilitaryId)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateCurrentStarCardMilitaryGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardMilitaryGalleryAsync(userId, cardMilitaryId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardMilitariesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateBatchCurrentStarCardMilitariesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardMilitariesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardMilitariesGalleryAsync(string userId, List<CardMilitaries> cardMilitaries)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.create.insertBatchCardMilitariesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardMilitariesGalleryAsync(userId, cardMilitaries),
            null);
    }

    public Task<CardMilitaries> GetCardMilitaryCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.view.getCardMilitaryCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.VIEW),
            () => _inner.GetCardMilitaryCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardMilitaryGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.update.updateCardMilitaryGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardMilitaryGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardMilitaries> SumPowerCardMilitariesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_militaries_gallery.view.sumPowerCardMilitariesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MILITARIES_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardMilitariesGalleryAsync(userId),
            null);
    }

}
