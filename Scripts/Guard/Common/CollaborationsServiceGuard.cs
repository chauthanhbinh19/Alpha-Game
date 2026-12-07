using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CollaborationsServiceGuard : ICollaborationsService
{
    private readonly CollaborationsService _inner;
    private readonly ServiceGuard _guard;

    public CollaborationsServiceGuard(CollaborationsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueCollaborationsIdAsync()
    {
        return _guard.RunAsync(
            "collaborations.view.getUniqueCollaborationsIdAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetUniqueCollaborationsIdAsync(),
            null);
    }

    public Task<List<Collaborations>> GetCollaborationsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Collaborations>> GetCollaborationsSimpleAsync()
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsSimpleAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsSimpleAsync(),
            null);
    }

    public Task<List<Collaborations>> GetCollaborationsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsWithoutLimitAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetCollaborationsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsCountAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCollaborationAsync(CollaborationCreateDTO dto)
    {
        return _guard.RunAsync(
            "collaborations.create.insertCollaborationAsync",
            Perm.Of(Module.COLLABORATIONS, Action.CREATE),
            () => _inner.InsertCollaborationAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationAsync(CollaborationUpdateDTO dto)
    {
        return _guard.RunAsync(
            "collaborations.update.updateCollaborationAsync",
            Perm.Of(Module.COLLABORATIONS, Action.UPDATE),
            () => _inner.UpdateCollaborationAsync(dto),
            dto);
    }

    public Task<bool> IsCollaborationDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "collaborations.view.isCollaborationDeletedOrInactiveAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.IsCollaborationDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Collaborations>> GetCollaborationsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsWithPriceAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetCollaborationsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationsWithPriceCountAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationsWithPriceCountAsync(),
            null);
    }

    public Task<Collaborations> GetCollaborationByIdAsync(string id)
    {
        return _guard.RunAsync(
            "collaborations.view.getCollaborationByIdAsync",
            Perm.Of(Module.COLLABORATIONS, Action.VIEW),
            () => _inner.GetCollaborationByIdAsync(id),
            null);
    }

    public Task<Collaborations> SumPowerCollaborationsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "collaborations.view.sumPowerCollaborationsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerCollaborationsPercentAsync(userId),
            null);
    }

}
