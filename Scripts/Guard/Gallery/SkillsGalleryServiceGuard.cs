using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SkillsGalleryServiceGuard : ISkillsGalleryService
{
    private readonly SkillsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public SkillsGalleryServiceGuard(SkillsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Skills>> GetSkillsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.view.getSkillsCollectionAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.VIEW),
            () => _inner.GetSkillsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetSkillsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "skills_gallery.view.getSkillsCountAsync",
            Perm.Of(Module.SKILLS_GALLERY, Action.VIEW),
            () => _inner.GetSkillsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSkillGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.create.insertSkillGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.CREATE),
            () => _inner.InsertSkillGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusSkillGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateStatusSkillGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusSkillGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSkillsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateBatchStatusSkillsGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusSkillsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSkillGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateTempStarSkillGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarSkillGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSkillGalleryAsync(string userId, string skillId)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateCurrentStarSkillGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarSkillGalleryAsync(userId, skillId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSkillsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateBatchCurrentStarSkillsGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarSkillsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchSkillsGalleryAsync(string userId, List<Skills> skills)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.create.insertBatchSkillsGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchSkillsGalleryAsync(userId, skills),
            null);
    }

    public Task<Skills> GetSkillCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.view.getSkillCollectionByIdAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.VIEW),
            () => _inner.GetSkillCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSkillGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.update.updateSkillGalleryPowerAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateSkillGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Skills> SumPowerSkillsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "skills_gallery.view.sumPowerSkillsGalleryAsync",
            userId,
            Perm.Of(Module.SKILLS_GALLERY, Action.VIEW),
            () => _inner.SumPowerSkillsGalleryAsync(userId),
            null);
    }

}
