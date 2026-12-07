using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserArtifactsServiceGuard : IUserArtifactsService
{
    private readonly UserArtifactsService _inner;
    private readonly ServiceGuard _guard;

    public UserArtifactsServiceGuard(UserArtifactsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Artifacts>> GetUserArtifactsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.view.getUserArtifactsAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.VIEW),
            () => _inner.GetUserArtifactsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserArtifactsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.view.getUserArtifactsCountAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.VIEW),
            () => _inner.GetUserArtifactsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtifactAsync(string userId, Artifacts artifact)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.create.insertOrUpdateUserArtifactAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtifactAsync(userId, artifact),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtifactsBatchAsync(string userId, List<Artifacts> artifacts)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.create.insertOrUpdateUserArtifactsBatchAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtifactsBatchAsync(userId, artifacts),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactLevelAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.update.updateUserArtifactLevelAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.UPDATE),
            () => _inner.UpdateUserArtifactLevelAsync(userId, artifact, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactStarAsync(string userId, Artifacts artifact)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.update.updateUserArtifactStarAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.UPDATE),
            () => _inner.UpdateUserArtifactStarAsync(userId, artifact),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactQuantityAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.update.updateUserArtifactQuantityAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.UPDATE),
            () => _inner.UpdateUserArtifactQuantityAsync(userId, artifact, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactAffinityAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.update.updateUserArtifactAffinityAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.UPDATE),
            () => _inner.UpdateUserArtifactAffinityAsync(userId, artifact, totalDeductions),
            null);
    }

    public Task<Artifacts> GetUserArtifactByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.view.getUserArtifactByIdAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.VIEW),
            () => _inner.GetUserArtifactByIdAsync(userId, Id),
            null);
    }

    public Task<Artifacts> SumPowerUserArtifactsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_artifacts.view.sumPowerUserArtifactsAsync",
            userId,
            Perm.Of(Module.USER_ARTIFACTS, Action.VIEW),
            () => _inner.SumPowerUserArtifactsAsync(userId),
            null);
    }

}
