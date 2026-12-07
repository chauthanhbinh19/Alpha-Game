using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPlantsServiceGuard : IUserPlantsService
{
    private readonly UserPlantsService _inner;
    private readonly ServiceGuard _guard;

    public UserPlantsServiceGuard(UserPlantsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Plants>> GetUserPlantsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_plants.view.getUserPlantsAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.VIEW),
            () => _inner.GetUserPlantsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserPlantsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_plants.view.getUserPlantsCountAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.VIEW),
            () => _inner.GetUserPlantsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPlantAsync(string userId, Plants plant)
    {
        return _guard.RunForUserAsync(
            "user_plants.create.insertOrUpdateUserPlantAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPlantAsync(userId, plant),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPlantsBatchAsync(string userId, List<Plants> plants)
    {
        return _guard.RunForUserAsync(
            "user_plants.create.insertOrUpdateUserPlantsBatchAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPlantsBatchAsync(userId, plants),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantLevelAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_plants.update.updateUserPlantLevelAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.UPDATE),
            () => _inner.UpdateUserPlantLevelAsync(userId, plant, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantStarAsync(string userId, Plants plant)
    {
        return _guard.RunForUserAsync(
            "user_plants.update.updateUserPlantStarAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.UPDATE),
            () => _inner.UpdateUserPlantStarAsync(userId, plant),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantQuantityAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_plants.update.updateUserPlantQuantityAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.UPDATE),
            () => _inner.UpdateUserPlantQuantityAsync(userId, plant, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantAffinityAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_plants.update.updateUserPlantAffinityAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.UPDATE),
            () => _inner.UpdateUserPlantAffinityAsync(userId, plant, totalDeductions),
            null);
    }

    public Task<Plants> GetUserPlantByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_plants.view.getUserPlantByIdAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.VIEW),
            () => _inner.GetUserPlantByIdAsync(userId, Id),
            null);
    }

    public Task<Plants> SumPowerUserPlantsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_plants.view.sumPowerUserPlantsAsync",
            userId,
            Perm.Of(Module.USER_PLANTS, Action.VIEW),
            () => _inner.SumPowerUserPlantsAsync(userId),
            null);
    }

}
