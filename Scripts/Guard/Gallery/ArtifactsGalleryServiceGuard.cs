using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArtifactsGalleryServiceGuard : IArtifactsGalleryService
{
    private readonly ArtifactsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public ArtifactsGalleryServiceGuard(ArtifactsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Artifacts>> GetArtifactsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.view.getArtifactsCollectionAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.VIEW),
            () => _inner.GetArtifactsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetArtifactsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "artifacts_gallery.view.getArtifactsCountAsync",
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.VIEW),
            () => _inner.GetArtifactsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArtifactGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.create.insertArtifactGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.CREATE),
            () => _inner.InsertArtifactGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtifactGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateStatusArtifactGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusArtifactGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtifactsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateBatchStatusArtifactsGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusArtifactsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArtifactGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateTempStarArtifactGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarArtifactGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArtifactGalleryAsync(string userId, string artifactId)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateCurrentStarArtifactGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarArtifactGalleryAsync(userId, artifactId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArtifactsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateBatchCurrentStarArtifactsGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarArtifactsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchArtifactsGalleryAsync(string userId, List<Artifacts> artifacts)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.create.insertBatchArtifactsGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchArtifactsGalleryAsync(userId, artifacts),
            null);
    }

    public Task<Artifacts> GetArtifactCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.view.getArtifactCollectionByIdAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.VIEW),
            () => _inner.GetArtifactCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArtifactGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.update.updateArtifactGalleryPowerAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateArtifactGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Artifacts> SumPowerArtifactsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artifacts_gallery.view.sumPowerArtifactsGalleryAsync",
            userId,
            Perm.Of(Module.ARTIFACTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerArtifactsGalleryAsync(userId),
            null);
    }

}
