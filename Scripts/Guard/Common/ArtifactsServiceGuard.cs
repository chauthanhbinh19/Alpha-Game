using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArtifactsServiceGuard : IArtifactsService
{
    private readonly ArtifactsService _inner;
    private readonly ServiceGuard _guard;

    public ArtifactsServiceGuard(ArtifactsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueArtifactsIdAsync()
    {
        return _guard.RunAsync(
            "artifacts.view.getUniqueArtifactsIdAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetUniqueArtifactsIdAsync(),
            null);
    }

    public Task<List<Artifacts>> GetArtifactsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Artifacts>> GetArtifactsSimpleAsync()
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsSimpleAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsSimpleAsync(),
            null);
    }

    public Task<List<Artifacts>> GetArtifactsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsWithoutLimitAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetArtifactsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsCountAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArtifactAsync(ArtifactCreateDTO dto)
    {
        return _guard.RunAsync(
            "artifacts.create.insertArtifactAsync",
            Perm.Of(Module.ARTIFACTS, Action.CREATE),
            () => _inner.InsertArtifactAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArtifactAsync(ArtifactUpdateDTO dto)
    {
        return _guard.RunAsync(
            "artifacts.update.updateArtifactAsync",
            Perm.Of(Module.ARTIFACTS, Action.UPDATE),
            () => _inner.UpdateArtifactAsync(dto),
            dto);
    }

    public Task<bool> IsArtifactDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "artifacts.view.isArtifactDeletedOrInactiveAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.IsArtifactDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Artifacts>> GetArtifactsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsWithPriceAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetArtifactsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactsWithPriceCountAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactsWithPriceCountAsync(),
            null);
    }

    public Task<Artifacts> GetArtifactByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "artifacts.view.getArtifactByIdAsync",
            Perm.Of(Module.ARTIFACTS, Action.VIEW),
            () => _inner.GetArtifactByIdAsync(Id),
            null);
    }

    public Task<Artifacts> SumPowerArtifactsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "artifacts.view.sumPowerArtifactsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerArtifactsPercentAsync(userId),
            null);
    }

}
