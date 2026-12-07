using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBuildingsServiceGuard : IUserBuildingsService
{
    private readonly UserBuildingsService _inner;
    private readonly ServiceGuard _guard;

    public UserBuildingsServiceGuard(UserBuildingsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Buildings>> GetUserBuildingsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_buildings.view.getUserBuildingsAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.VIEW),
            () => _inner.GetUserBuildingsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserBuildingsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_buildings.view.getUserBuildingsCountAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.VIEW),
            () => _inner.GetUserBuildingsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBuildingAsync(string userId, Buildings building)
    {
        return _guard.RunForUserAsync(
            "user_buildings.create.insertOrUpdateUserBuildingAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBuildingAsync(userId, building),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBuildingsBatchAsync(string userId, List<Buildings> buildings)
    {
        return _guard.RunForUserAsync(
            "user_buildings.create.insertOrUpdateUserBuildingsBatchAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBuildingsBatchAsync(userId, buildings),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingLevelAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_buildings.update.updateUserBuildingLevelAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.UPDATE),
            () => _inner.UpdateUserBuildingLevelAsync(userId, building, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingStarAsync(string userId, Buildings building)
    {
        return _guard.RunForUserAsync(
            "user_buildings.update.updateUserBuildingStarAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.UPDATE),
            () => _inner.UpdateUserBuildingStarAsync(userId, building),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingQuantityAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_buildings.update.updateUserBuildingQuantityAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.UPDATE),
            () => _inner.UpdateUserBuildingQuantityAsync(userId, building, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingAffinityAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_buildings.update.updateUserBuildingAffinityAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.UPDATE),
            () => _inner.UpdateUserBuildingAffinityAsync(userId, building, totalDeductions),
            null);
    }

    public Task<Buildings> GetUserBuildingByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_buildings.view.getUserBuildingByIdAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.VIEW),
            () => _inner.GetUserBuildingByIdAsync(userId, Id),
            null);
    }

    public Task<Buildings> SumPowerUserBuildingsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_buildings.view.sumPowerUserBuildingsAsync",
            userId,
            Perm.Of(Module.USER_BUILDINGS, Action.VIEW),
            () => _inner.SumPowerUserBuildingsAsync(userId),
            null);
    }

}
