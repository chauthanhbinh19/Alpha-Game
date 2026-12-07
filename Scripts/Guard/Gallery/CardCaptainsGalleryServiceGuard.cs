using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardCaptainsGalleryServiceGuard : ICardCaptainsGalleryService
{
    private readonly CardCaptainsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardCaptainsGalleryServiceGuard(CardCaptainsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardCaptains>> GetCardCaptainsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.view.getCardCaptainsCollectionAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.VIEW),
            () => _inner.GetCardCaptainsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardCaptainsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_captains_gallery.view.getCardCaptainsCountAsync",
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.VIEW),
            () => _inner.GetCardCaptainsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardCaptainGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.create.insertCardCaptainGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.CREATE),
            () => _inner.InsertCardCaptainGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardCaptainGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateStatusCardCaptainGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardCaptainGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardCaptainsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateBatchStatusCardCaptainsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardCaptainsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardCaptainGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateTempStarCardCaptainGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardCaptainGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardCaptainGalleryAsync(string userId, string cardCaptainId)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateCurrentStarCardCaptainGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardCaptainGalleryAsync(userId, cardCaptainId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardCaptainsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateBatchCurrentStarCardCaptainsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardCaptainsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardCaptainsGalleryAsync(string userId, List<CardCaptains> cardCaptains)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.create.insertBatchCardCaptainsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardCaptainsGalleryAsync(userId, cardCaptains),
            null);
    }

    public Task<CardCaptains> GetCardCaptainCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.view.getCardCaptainCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.VIEW),
            () => _inner.GetCardCaptainCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardCaptainGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.update.updateCardCaptainGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardCaptainGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardCaptains> SumPowerCardCaptainsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_captains_gallery.view.sumPowerCardCaptainsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_CAPTAINS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardCaptainsGalleryAsync(userId),
            null);
    }

}
