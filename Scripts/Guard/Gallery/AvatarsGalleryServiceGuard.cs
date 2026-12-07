using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AvatarsGalleryServiceGuard : IAvatarsGalleryService
{
    private readonly AvatarsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public AvatarsGalleryServiceGuard(AvatarsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Avatars>> GetAvatarsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.view.getAvatarsCollectionAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.VIEW),
            () => _inner.GetAvatarsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetAvatarsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "avatars_gallery.view.getAvatarsCountAsync",
            Perm.Of(Module.AVATARS_GALLERY, Action.VIEW),
            () => _inner.GetAvatarsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAvatarGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.create.insertAvatarGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.CREATE),
            () => _inner.InsertAvatarGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusAvatarGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateStatusAvatarGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusAvatarGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAvatarsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateBatchStatusAvatarsGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusAvatarsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAvatarGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateTempStarAvatarGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarAvatarGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAvatarGalleryAsync(string userId, string avatarId)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateCurrentStarAvatarGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarAvatarGalleryAsync(userId, avatarId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAvatarsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateBatchCurrentStarAvatarsGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarAvatarsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchAvatarsGalleryAsync(string userId, List<Avatars> avatars)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.create.insertBatchAvatarsGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchAvatarsGalleryAsync(userId, avatars),
            null);
    }

    public Task<Avatars> GetAvatarCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.view.getAvatarCollectionByIdAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.VIEW),
            () => _inner.GetAvatarCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAvatarGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.update.updateAvatarGalleryPowerAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.UPDATE),
            () => _inner.UpdateAvatarGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Avatars> SumPowerAvatarsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "avatars_gallery.view.sumPowerAvatarsGalleryAsync",
            userId,
            Perm.Of(Module.AVATARS_GALLERY, Action.VIEW),
            () => _inner.SumPowerAvatarsGalleryAsync(userId),
            null);
    }

}
