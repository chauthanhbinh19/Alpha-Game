using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AlchemiesGalleryServiceGuard : IAlchemiesGalleryService
{
    private readonly AlchemiesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public AlchemiesGalleryServiceGuard(AlchemiesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Alchemies>> GetAlchemiesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.view.getAlchemiesCollectionAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.VIEW),
            () => _inner.GetAlchemiesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetAlchemyCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "alchemies_gallery.view.getAlchemyCountAsync",
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.VIEW),
            () => _inner.GetAlchemyCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAlchemyGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.create.insertAlchemyGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.CREATE),
            () => _inner.InsertAlchemyGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusAlchemyGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateStatusAlchemyGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusAlchemyGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAlchemiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateBatchStatusAlchemiesGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusAlchemiesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAlchemyGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateTempStarAlchemyGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarAlchemyGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAlchemyGalleryAsync(string userId, string alchemyId)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateCurrentStarAlchemyGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarAlchemyGalleryAsync(userId, alchemyId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAlchemiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateBatchCurrentStarAlchemiesGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarAlchemiesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchAlchemiesGalleryAsync(string userId, List<Alchemies> alchemies)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.create.insertBatchAlchemiesGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchAlchemiesGalleryAsync(userId, alchemies),
            null);
    }

    public Task<Alchemies> GetAlchemyCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.view.getAlchemyCollectionByIdAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.VIEW),
            () => _inner.GetAlchemyCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAlchemyGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.update.updateAlchemyGalleryPowerAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.UPDATE),
            () => _inner.UpdateAlchemyGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Alchemies> SumPowerAlchemiesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "alchemies_gallery.view.sumPowerAlchemiesGalleryAsync",
            userId,
            Perm.Of(Module.ALCHEMIES_GALLERY, Action.VIEW),
            () => _inner.SumPowerAlchemiesGalleryAsync(userId),
            null);
    }

}
