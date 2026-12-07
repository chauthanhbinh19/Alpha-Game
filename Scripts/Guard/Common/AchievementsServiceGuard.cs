using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AchievementsServiceGuard : IAchievementsService
{
    private readonly AchievementsService _inner;
    private readonly ServiceGuard _guard;

    private readonly string _viewPermission = Perm.View(Module.ACHIEVEMENTS);
    private readonly string _createPermission = Perm.Create(Module.ACHIEVEMENTS);
    private readonly string _updatePermission = Perm.Update(Module.ACHIEVEMENTS);
    private readonly string _viewUserPermission = Perm.View(Module.USER);

    public AchievementsServiceGuard(AchievementsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Achievements>> GetAchievementsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "achievements.list",
            _viewPermission,
            () => _inner.GetAchievementsAsync(search, rare, pageSize, offset));
    }

    public Task<List<Achievements>> GetAchievementsSimpleAsync()
    {
        return _guard.RunAsync(
            "achievements.simple",
            _viewPermission,
            () => _inner.GetAchievementsSimpleAsync());
    }

    public Task<List<Achievements>> GetAchievementsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "achievements.all",
            _viewPermission,
            () => _inner.GetAchievementsWithoutLimitAsync());
    }

    public Task<int> GetAchievementsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "achievements.count",
            _viewPermission,
            () => _inner.GetAchievementsCountAsync(search, rare));
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAchievementAsync(AchievementCreateDTO dto)
    {
        return _guard.RunAsync(
            "achievements.create",
            _createPermission,
            () => _inner.InsertAchievementAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAchievementAsync(AchievementUpdateDTO dto)
    {
        return _guard.RunAsync(
            "achievements.update",
            _updatePermission,
            () => _inner.UpdateAchievementAsync(dto),
            dto);
    }

    public Task<bool> IsAchievementDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "achievements.isInactive",
            _viewPermission,
            () => _inner.IsAchievementDeletedOrInactiveAsync(id));
    }

    public Task<Achievements> GetAchievementByIdAsync(string id)
    {
        return _guard.RunAsync(
            "achievements.get",
            _viewPermission,
            () => _inner.GetAchievementByIdAsync(id));
    }

    public Task<List<Achievements>> GetAchievementsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "achievements.withPrice",
            _viewPermission,
            () => _inner.GetAchievementsWithPriceAsync(pageSize, offset));
    }

    public Task<int> GetAchievementsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "achievements.withPriceCount",
            _viewPermission,
            () => _inner.GetAchievementsWithPriceCountAsync());
    }

    // Xem của chính mình: chỉ cần đăng nhập. Xem của người khác: cần user.view.
    public Task<Achievements> SumPowerAchievementsPercentAsync(string userId)
    {
        string currentUserId = _guard.CurrentUserId;
        bool isViewingSelf = !string.IsNullOrWhiteSpace(currentUserId) && userId == currentUserId;
        string requiredPermission = isViewingSelf ? null : _viewUserPermission;

        return _guard.RunForUserAsync(
            "achievements.sumPower",
            userId,
            requiredPermission,
            () => _inner.SumPowerAchievementsPercentAsync(userId));
    }
}