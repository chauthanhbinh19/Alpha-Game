using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardMonstersGalleryServiceGuard : ICardMonstersGalleryService
{
    private readonly CardMonstersGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardMonstersGalleryServiceGuard(CardMonstersGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardMonsters>> GetCardMonstersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.view.getCardMonstersCollectionAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.VIEW),
            () => _inner.GetCardMonstersCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardMonstersCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_monsters_gallery.view.getCardMonstersCountAsync",
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.VIEW),
            () => _inner.GetCardMonstersCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardMonsterGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.create.insertCardMonsterGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.CREATE),
            () => _inner.InsertCardMonsterGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardMonsterGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateStatusCardMonsterGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardMonsterGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardMonstersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateBatchStatusCardMonstersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardMonstersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardMonsterGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateTempStarCardMonsterGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardMonsterGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardMonsterGalleryAsync(string userId, string cardMonsterId)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateCurrentStarCardMonsterGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardMonsterGalleryAsync(userId, cardMonsterId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardMonstersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateBatchCurrentStarCardMonstersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardMonstersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardMonstersGalleryAsync(string userId, List<CardMonsters> cardMonsters)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.create.insertBatchCardMonstersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardMonstersGalleryAsync(userId, cardMonsters),
            null);
    }

    public Task<CardMonsters> GetCardMonsterCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.view.getCardMonsterCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.VIEW),
            () => _inner.GetCardMonsterCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardMonsterGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.update.updateCardMonsterGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardMonsterGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardMonsters> SumPowerCardMonstersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_monsters_gallery.view.sumPowerCardMonstersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_MONSTERS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardMonstersGalleryAsync(userId),
            null);
    }

}
