using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardHeroesGalleryServiceGuard : ICardHeroesGalleryService
{
    private readonly CardHeroesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardHeroesGalleryServiceGuard(CardHeroesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardHeroes>> GetCardHeroesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.view.getCardHeroesCollectionAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.VIEW),
            () => _inner.GetCardHeroesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardHeroesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_heroes_gallery.view.getCardHeroesCountAsync",
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.VIEW),
            () => _inner.GetCardHeroesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardHeroGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.create.insertCardHeroGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.CREATE),
            () => _inner.InsertCardHeroGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardHeroGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateStatusCardHeroGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardHeroGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardHeroesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateBatchStatusCardHeroesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardHeroesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardHeroGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateTempStarCardHeroGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardHeroGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardHeroGalleryAsync(string userId, string cardHeroId)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateCurrentStarCardHeroGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardHeroGalleryAsync(userId, cardHeroId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardHeroesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateBatchCurrentStarCardHeroesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardHeroesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardHeroesGalleryAsync(string userId, List<CardHeroes> cardHeroes)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.create.insertBatchCardHeroesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardHeroesGalleryAsync(userId, cardHeroes),
            null);
    }

    public Task<CardHeroes> GetCardHeroCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.view.getCardHeroCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.VIEW),
            () => _inner.GetCardHeroCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardHeroGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.update.updateCardHeroGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardHeroGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardHeroes> SumPowerCardHeroesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_heroes_gallery.view.sumPowerCardHeroesGalleryAsync",
            userId,
            Perm.Of(Module.CARD_HEROES_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardHeroesGalleryAsync(userId),
            null);
    }

}
