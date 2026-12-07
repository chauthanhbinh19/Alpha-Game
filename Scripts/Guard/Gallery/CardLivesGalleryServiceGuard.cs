using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardLivesGalleryServiceGuard : ICardLivesGalleryService
{
    private readonly CardLivesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardLivesGalleryServiceGuard(CardLivesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardLives>> GetCardLivesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.view.getCardLivesCollectionAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.VIEW),
            () => _inner.GetCardLivesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardLivesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_lives_gallery.view.getCardLivesCountAsync",
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.VIEW),
            () => _inner.GetCardLivesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardLifeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.create.insertCardLifeGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.CREATE),
            () => _inner.InsertCardLifeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardLifeGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateStatusCardLifeGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardLifeGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardLivesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateBatchStatusCardLivesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardLivesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardLifeGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateTempStarCardLifeGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardLifeGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardLifeGalleryAsync(string userId, string cardLiveId)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateCurrentStarCardLifeGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardLifeGalleryAsync(userId, cardLiveId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardLivesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateBatchCurrentStarCardLivesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardLivesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardLivesGalleryAsync(string userId, List<CardLives> cardLives)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.create.insertBatchCardLivesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardLivesGalleryAsync(userId, cardLives),
            null);
    }

    public Task<CardLives> GetCardLifeCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.view.getCardLifeCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.VIEW),
            () => _inner.GetCardLifeCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardLifeGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.update.updateCardLifeGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardLifeGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardLives> SumPowerCardLivesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_lives_gallery.view.sumPowerCardLivesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_LIVES_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardLivesGalleryAsync(userId),
            null);
    }

}
