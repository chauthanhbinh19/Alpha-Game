using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserArchitecturesServiceGuard : IUserArchitecturesService
{
    private readonly UserArchitecturesService _inner;
    private readonly ServiceGuard _guard;

    public UserArchitecturesServiceGuard(UserArchitecturesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Architectures>> GetUserArchitecturesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_architectures.view.getUserArchitecturesAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.VIEW),
            () => _inner.GetUserArchitecturesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserArchitecturesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_architectures.view.getUserArchitecturesCountAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.VIEW),
            () => _inner.GetUserArchitecturesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArchitectureAsync(string userId, Architectures architecture)
    {
        return _guard.RunForUserAsync(
            "user_architectures.create.insertOrUpdateUserArchitectureAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.CREATE),
            () => _inner.InsertOrUpdateUserArchitectureAsync(userId, architecture),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArchitecturesBatchAsync(string userId, List<Architectures> architectures)
    {
        return _guard.RunForUserAsync(
            "user_architectures.create.insertOrUpdateUserArchitecturesBatchAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.CREATE),
            () => _inner.InsertOrUpdateUserArchitecturesBatchAsync(userId, architectures),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureLevelAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_architectures.update.updateUserArchitectureLevelAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.UPDATE),
            () => _inner.UpdateUserArchitectureLevelAsync(userId, architecture, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureStarAsync(string userId, Architectures architecture)
    {
        return _guard.RunForUserAsync(
            "user_architectures.update.updateUserArchitectureStarAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.UPDATE),
            () => _inner.UpdateUserArchitectureStarAsync(userId, architecture),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureQuantityAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_architectures.update.updateUserArchitectureQuantityAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.UPDATE),
            () => _inner.UpdateUserArchitectureQuantityAsync(userId, architecture, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureAffinityAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_architectures.update.updateUserArchitectureAffinityAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.UPDATE),
            () => _inner.UpdateUserArchitectureAffinityAsync(userId, architecture, totalDeductions),
            null);
    }

    public Task<Architectures> GetUserArchitectureByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_architectures.view.getUserArchitectureByIdAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.VIEW),
            () => _inner.GetUserArchitectureByIdAsync(userId, Id),
            null);
    }

    public Task<Architectures> SumPowerUserArchitecturesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_architectures.view.sumPowerUserArchitecturesAsync",
            userId,
            Perm.Of(Module.USER_ARCHITECTURES, Action.VIEW),
            () => _inner.SumPowerUserArchitecturesAsync(userId),
            null);
    }

}
