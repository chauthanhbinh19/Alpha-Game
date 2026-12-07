using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCoresServiceGuard : IUserCoresService
{
    private readonly UserCoresService _inner;
    private readonly ServiceGuard _guard;

    public UserCoresServiceGuard(UserCoresService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Cores>> GetUserCoresAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_cores.view.getUserCoresAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.VIEW),
            () => _inner.GetUserCoresAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserCoresCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_cores.view.getUserCoresCountAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.VIEW),
            () => _inner.GetUserCoresCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCoreAsync(string userId, Cores core)
    {
        return _guard.RunForUserAsync(
            "user_cores.create.insertOrUpdateUserCoreAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCoreAsync(userId, core),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCoresBatchAsync(string userId, List<Cores> cores)
    {
        return _guard.RunForUserAsync(
            "user_cores.create.insertOrUpdateUserCoresBatchAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCoresBatchAsync(userId, cores),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreLevelAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_cores.update.updateUserCoreLevelAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.UPDATE),
            () => _inner.UpdateUserCoreLevelAsync(userId, core, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreStarAsync(string userId, Cores core)
    {
        return _guard.RunForUserAsync(
            "user_cores.update.updateUserCoreStarAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.UPDATE),
            () => _inner.UpdateUserCoreStarAsync(userId, core),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreQuantityAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_cores.update.updateUserCoreQuantityAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.UPDATE),
            () => _inner.UpdateUserCoreQuantityAsync(userId, core, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreAffinityAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_cores.update.updateUserCoreAffinityAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.UPDATE),
            () => _inner.UpdateUserCoreAffinityAsync(userId, core, totalDeductions),
            null);
    }

    public Task<Cores> GetUserCoreByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_cores.view.getUserCoreByIdAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.VIEW),
            () => _inner.GetUserCoreByIdAsync(userId, Id),
            null);
    }

    public Task<Cores> SumPowerUserCoresAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_cores.view.sumPowerUserCoresAsync",
            userId,
            Perm.Of(Module.USER_CORES, Action.VIEW),
            () => _inner.SumPowerUserCoresAsync(userId),
            null);
    }

}
