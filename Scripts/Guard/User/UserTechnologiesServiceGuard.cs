using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserTechnologiesServiceGuard : IUserTechnologiesService
{
    private readonly UserTechnologiesService _inner;
    private readonly ServiceGuard _guard;

    public UserTechnologiesServiceGuard(UserTechnologiesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Technologies>> GetUserTechnologiesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_technologies.view.getUserTechnologiesAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.VIEW),
            () => _inner.GetUserTechnologiesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserTechnologiesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_technologies.view.getUserTechnologiesCountAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.VIEW),
            () => _inner.GetUserTechnologiesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTechnologyAsync(string userId, Technologies technology)
    {
        return _guard.RunForUserAsync(
            "user_technologies.create.insertOrUpdateUserTechnologyAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserTechnologyAsync(userId, technology),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTechnologiesBatchAsync(string userId, List<Technologies> technologies)
    {
        return _guard.RunForUserAsync(
            "user_technologies.create.insertOrUpdateUserTechnologiesBatchAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserTechnologiesBatchAsync(userId, technologies),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyLevelAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_technologies.update.updateUserTechnologyLevelAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.UPDATE),
            () => _inner.UpdateUserTechnologyLevelAsync(userId, technology, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyStarAsync(string userId, Technologies technology)
    {
        return _guard.RunForUserAsync(
            "user_technologies.update.updateUserTechnologyStarAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.UPDATE),
            () => _inner.UpdateUserTechnologyStarAsync(userId, technology),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyQuantityAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_technologies.update.updateUserTechnologyQuantityAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.UPDATE),
            () => _inner.UpdateUserTechnologyQuantityAsync(userId, technology, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyAffinityAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_technologies.update.updateUserTechnologyAffinityAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.UPDATE),
            () => _inner.UpdateUserTechnologyAffinityAsync(userId, technology, totalDeductions),
            null);
    }

    public Task<Technologies> GetUserTechnologyByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_technologies.view.getUserTechnologyByIdAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.VIEW),
            () => _inner.GetUserTechnologyByIdAsync(userId, Id),
            null);
    }

    public Task<Technologies> SumPowerUserTechnologiesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_technologies.view.sumPowerUserTechnologiesAsync",
            userId,
            Perm.Of(Module.USER_TECHNOLOGIES, Action.VIEW),
            () => _inner.SumPowerUserTechnologiesAsync(userId),
            null);
    }

}
