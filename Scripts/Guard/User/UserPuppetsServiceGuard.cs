using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPuppetsServiceGuard : IUserPuppetsService
{
    private readonly UserPuppetsService _inner;
    private readonly ServiceGuard _guard;

    public UserPuppetsServiceGuard(UserPuppetsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Puppets>> GetUserPuppetsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_puppets.view.getUserPuppetsAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.VIEW),
            () => _inner.GetUserPuppetsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserPuppetsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_puppets.view.getUserPuppetsCountAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.VIEW),
            () => _inner.GetUserPuppetsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPuppetAsync(string userId, Puppets puppet)
    {
        return _guard.RunForUserAsync(
            "user_puppets.create.insertOrUpdateUserPuppetAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPuppetAsync(userId, puppet),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPuppetsBatchAsync(string userId, List<Puppets> puppets)
    {
        return _guard.RunForUserAsync(
            "user_puppets.create.insertOrUpdateUserPuppetsBatchAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPuppetsBatchAsync(userId, puppets),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetLevelAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_puppets.update.updateUserPuppetLevelAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.UPDATE),
            () => _inner.UpdateUserPuppetLevelAsync(userId, puppet, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetStarAsync(string userId, Puppets puppet)
    {
        return _guard.RunForUserAsync(
            "user_puppets.update.updateUserPuppetStarAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.UPDATE),
            () => _inner.UpdateUserPuppetStarAsync(userId, puppet),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetQuantityAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_puppets.update.updateUserPuppetQuantityAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.UPDATE),
            () => _inner.UpdateUserPuppetQuantityAsync(userId, puppet, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetAffinityAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_puppets.update.updateUserPuppetAffinityAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.UPDATE),
            () => _inner.UpdateUserPuppetAffinityAsync(userId, puppet, totalDeductions),
            null);
    }

    public Task<Puppets> GetUserPuppetByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_puppets.view.getUserPuppetByIdAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.VIEW),
            () => _inner.GetUserPuppetByIdAsync(userId, Id),
            null);
    }

    public Task<Puppets> SumPowerUserPuppetsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_puppets.view.sumPowerUserPuppetsAsync",
            userId,
            Perm.Of(Module.USER_PUPPETS, Action.VIEW),
            () => _inner.SumPowerUserPuppetsAsync(userId),
            null);
    }

}
