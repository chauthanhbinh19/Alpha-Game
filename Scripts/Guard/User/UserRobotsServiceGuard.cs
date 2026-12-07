using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserRobotsServiceGuard : IUserRobotsService
{
    private readonly UserRobotsService _inner;
    private readonly ServiceGuard _guard;

    public UserRobotsServiceGuard(UserRobotsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Robots>> GetUserRobotsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_robots.view.getUserRobotsAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.VIEW),
            () => _inner.GetUserRobotsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserRobotsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_robots.view.getUserRobotsCountAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.VIEW),
            () => _inner.GetUserRobotsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRobotAsync(string userId, Robots robot)
    {
        return _guard.RunForUserAsync(
            "user_robots.create.insertOrUpdateUserRobotAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserRobotAsync(userId, robot),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRobotsBatchAsync(string userId, List<Robots> robots)
    {
        return _guard.RunForUserAsync(
            "user_robots.create.insertOrUpdateUserRobotsBatchAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserRobotsBatchAsync(userId, robots),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotLevelAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_robots.update.updateUserRobotLevelAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.UPDATE),
            () => _inner.UpdateUserRobotLevelAsync(userId, robot, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotStarAsync(string userId, Robots robot)
    {
        return _guard.RunForUserAsync(
            "user_robots.update.updateUserRobotStarAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.UPDATE),
            () => _inner.UpdateUserRobotStarAsync(userId, robot),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotQuantityAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_robots.update.updateUserRobotQuantityAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.UPDATE),
            () => _inner.UpdateUserRobotQuantityAsync(userId, robot, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotAffinityAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_robots.update.updateUserRobotAffinityAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.UPDATE),
            () => _inner.UpdateUserRobotAffinityAsync(userId, robot, totalDeductions),
            null);
    }

    public Task<Robots> GetUserRobotByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_robots.view.getUserRobotByIdAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.VIEW),
            () => _inner.GetUserRobotByIdAsync(userId, Id),
            null);
    }

    public Task<Robots> SumPowerUserRobotsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_robots.view.sumPowerUserRobotsAsync",
            userId,
            Perm.Of(Module.USER_ROBOTS, Action.VIEW),
            () => _inner.SumPowerUserRobotsAsync(userId),
            null);
    }

}
