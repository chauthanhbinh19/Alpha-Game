using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RobotsGalleryServiceGuard : IRobotsGalleryService
{
    private readonly RobotsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public RobotsGalleryServiceGuard(RobotsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Robots>> GetRobotsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.view.getRobotsCollectionAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.VIEW),
            () => _inner.GetRobotsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetRobotsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "robots_gallery.view.getRobotsCountAsync",
            Perm.Of(Module.ROBOTS_GALLERY, Action.VIEW),
            () => _inner.GetRobotsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRobotGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.create.insertRobotGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.CREATE),
            () => _inner.InsertRobotGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusRobotGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateStatusRobotGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusRobotGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRobotsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateBatchStatusRobotsGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusRobotsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRobotGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateTempStarRobotGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarRobotGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRobotGalleryAsync(string userId, string robotId)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateCurrentStarRobotGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarRobotGalleryAsync(userId, robotId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRobotsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateBatchCurrentStarRobotsGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarRobotsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchRobotsGalleryAsync(string userId, List<Robots> robots)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.create.insertBatchRobotsGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchRobotsGalleryAsync(userId, robots),
            null);
    }

    public Task<Robots> GetRobotCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.view.getRobotCollectionByIdAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.VIEW),
            () => _inner.GetRobotCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRobotGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.update.updateRobotGalleryPowerAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateRobotGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Robots> SumPowerRobotsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "robots_gallery.view.sumPowerRobotsGalleryAsync",
            userId,
            Perm.Of(Module.ROBOTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerRobotsGalleryAsync(userId),
            null);
    }

}
