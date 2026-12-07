using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArchitecturesGalleryServiceGuard : IArchitecturesGalleryService
{
    private readonly ArchitecturesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public ArchitecturesGalleryServiceGuard(ArchitecturesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Architectures>> GetArchitecturesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.view.getArchitecturesCollectionAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.VIEW),
            () => _inner.GetArchitecturesCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetArchitecturesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "architectures_gallery.view.getArchitecturesCountAsync",
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.VIEW),
            () => _inner.GetArchitecturesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArchitectureGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.create.insertArchitectureGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.CREATE),
            () => _inner.InsertArchitectureGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusArchitectureGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateStatusArchitectureGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusArchitectureGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArchitecturesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateBatchStatusArchitecturesGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusArchitecturesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArchitectureGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateTempStarArchitectureGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarArchitectureGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArchitectureGalleryAsync(string userId, string architectureId)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateCurrentStarArchitectureGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarArchitectureGalleryAsync(userId, architectureId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArchitecturesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateBatchCurrentStarArchitecturesGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarArchitecturesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchArchitecturesGalleryAsync(string userId, List<Architectures> architectures)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.create.insertBatchArchitecturesGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchArchitecturesGalleryAsync(userId, architectures),
            null);
    }

    public Task<Architectures> GetArchitectureCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.view.getArchitectureCollectionByIdAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.VIEW),
            () => _inner.GetArchitectureCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArchitectureGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.update.updateArchitectureGalleryPowerAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.UPDATE),
            () => _inner.UpdateArchitectureGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Architectures> SumPowerArchitecturesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "architectures_gallery.view.sumPowerArchitecturesGalleryAsync",
            userId,
            Perm.Of(Module.ARCHITECTURES_GALLERY, Action.VIEW),
            () => _inner.SumPowerArchitecturesGalleryAsync(userId),
            null);
    }

}
