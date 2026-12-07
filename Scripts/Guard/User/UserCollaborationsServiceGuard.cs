using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCollaborationsServiceGuard : IUserCollaborationsService
{
    private readonly UserCollaborationsService _inner;
    private readonly ServiceGuard _guard;

    public UserCollaborationsServiceGuard(UserCollaborationsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Collaborations>> GetUserCollaborationsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.view.getUserCollaborationsAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.VIEW),
            () => _inner.GetUserCollaborationsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserCollaborationsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.view.getUserCollaborationsCountAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.VIEW),
            () => _inner.GetUserCollaborationsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationAsync(string userId, Collaborations collaboration)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.create.insertOrUpdateUserCollaborationAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationAsync(userId, collaboration),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationsBatchAsync(string userId, List<Collaborations> collaborations)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.create.insertOrUpdateUserCollaborationsBatchAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationsBatchAsync(userId, collaborations),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationLevelAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.update.updateUserCollaborationLevelAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationLevelAsync(userId, collaboration, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationStarAsync(string userId, Collaborations collaboration)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.update.updateUserCollaborationStarAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationStarAsync(userId, collaboration),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationQuantityAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.update.updateUserCollaborationQuantityAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationQuantityAsync(userId, collaboration, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationAffinityAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.update.updateUserCollaborationAffinityAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.UPDATE),
            () => _inner.UpdateUserCollaborationAffinityAsync(userId, collaboration, totalDeductions),
            null);
    }

    public Task<Collaborations> GetUserCollaborationByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.view.getUserCollaborationByIdAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.VIEW),
            () => _inner.GetUserCollaborationByIdAsync(userId, Id),
            null);
    }

    public Task<Collaborations> SumPowerUserCollaborationsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_collaborations.view.sumPowerUserCollaborationsAsync",
            userId,
            Perm.Of(Module.USER_COLLABORATIONS, Action.VIEW),
            () => _inner.SumPowerUserCollaborationsAsync(userId),
            null);
    }

}
