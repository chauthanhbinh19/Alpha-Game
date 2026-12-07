using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RobotsServiceGuard : IRobotsService
{
    private readonly RobotsService _inner;
    private readonly ServiceGuard _guard;

    public RobotsServiceGuard(RobotsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueRobotsIdAsync()
    {
        return _guard.RunAsync(
            "robots.view.getUniqueRobotsIdAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetUniqueRobotsIdAsync(),
            null);
    }

    public Task<List<Robots>> GetRobotsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "robots.view.getRobotsAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Robots>> GetRobotsSimpleAsync()
    {
        return _guard.RunAsync(
            "robots.view.getRobotsSimpleAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsSimpleAsync(),
            null);
    }

    public Task<List<Robots>> GetRobotsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "robots.view.getRobotsWithoutLimitAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetRobotsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "robots.view.getRobotsCountAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertRobotAsync(RobotCreateDTO dto)
    {
        return _guard.RunAsync(
            "robots.create.insertRobotAsync",
            Perm.Of(Module.ROBOTS, Action.CREATE),
            () => _inner.InsertRobotAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateRobotAsync(RobotUpdateDTO dto)
    {
        return _guard.RunAsync(
            "robots.update.updateRobotAsync",
            Perm.Of(Module.ROBOTS, Action.UPDATE),
            () => _inner.UpdateRobotAsync(dto),
            dto);
    }

    public Task<bool> IsRobotDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "robots.view.isRobotDeletedOrInactiveAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.IsRobotDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Robots>> GetRobotsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "robots.view.getRobotsWithPriceAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetRobotsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "robots.view.getRobotsWithPriceCountAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotsWithPriceCountAsync(),
            null);
    }

    public Task<Robots> GetRobotByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "robots.view.getRobotByIdAsync",
            Perm.Of(Module.ROBOTS, Action.VIEW),
            () => _inner.GetRobotByIdAsync(Id),
            null);
    }

    public Task<Robots> SumPowerRobotsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "robots.view.sumPowerRobotsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerRobotsPercentAsync(userId),
            null);
    }

}
