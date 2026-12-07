using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class EmojisGalleryServiceGuard : IEmojisGalleryService
{
    private readonly EmojisGalleryService _inner;
    private readonly ServiceGuard _guard;

    public EmojisGalleryServiceGuard(EmojisGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Emojis>> GetEmojisCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.view.getEmojisCollectionAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.VIEW),
            () => _inner.GetEmojisCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetEmojisCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "emojis_gallery.view.getEmojisCountAsync",
            Perm.Of(Module.EMOJIS_GALLERY, Action.VIEW),
            () => _inner.GetEmojisCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertEmojiGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.create.insertEmojiGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.CREATE),
            () => _inner.InsertEmojiGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusEmojiGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateStatusEmojiGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusEmojiGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEmojisGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateBatchStatusEmojisGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusEmojisGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarEmojiGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateTempStarEmojiGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarEmojiGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarEmojiGalleryAsync(string userId, string emojiId)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateCurrentStarEmojiGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarEmojiGalleryAsync(userId, emojiId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarEmojisGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateBatchCurrentStarEmojisGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarEmojisGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchEmojisGalleryAsync(string userId, List<Emojis> emojis)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.create.insertBatchEmojisGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchEmojisGalleryAsync(userId, emojis),
            null);
    }

    public Task<Emojis> GetEmojiCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.view.getEmojiCollectionByIdAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.VIEW),
            () => _inner.GetEmojiCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateEmojiGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.update.updateEmojiGalleryPowerAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.UPDATE),
            () => _inner.UpdateEmojiGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Emojis> SumPowerEmojisGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "emojis_gallery.view.sumPowerEmojisGalleryAsync",
            userId,
            Perm.Of(Module.EMOJIS_GALLERY, Action.VIEW),
            () => _inner.SumPowerEmojisGalleryAsync(userId),
            null);
    }

}
