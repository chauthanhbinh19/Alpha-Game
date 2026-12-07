using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserFurnituresServiceGuard : IUserFurnituresService
{
    private readonly UserFurnituresService _inner;
    private readonly ServiceGuard _guard;

    public UserFurnituresServiceGuard(UserFurnituresService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Furnitures>> GetUserFurnituresAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.view.getUserFurnituresAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.VIEW),
            () => _inner.GetUserFurnituresAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserFurnituresCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.view.getUserFurnituresCountAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.VIEW),
            () => _inner.GetUserFurnituresCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFurnitureAsync(string userId, Furnitures furniture)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.create.insertOrUpdateUserFurnitureAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.CREATE),
            () => _inner.InsertOrUpdateUserFurnitureAsync(userId, furniture),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFurnituresBatchAsync(string userId, List<Furnitures> furnitures)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.create.insertOrUpdateUserFurnituresBatchAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.CREATE),
            () => _inner.InsertOrUpdateUserFurnituresBatchAsync(userId, furnitures),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureLevelAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.update.updateUserFurnitureLevelAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.UPDATE),
            () => _inner.UpdateUserFurnitureLevelAsync(userId, furniture, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureStarAsync(string userId, Furnitures furniture)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.update.updateUserFurnitureStarAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.UPDATE),
            () => _inner.UpdateUserFurnitureStarAsync(userId, furniture),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureQuantityAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.update.updateUserFurnitureQuantityAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.UPDATE),
            () => _inner.UpdateUserFurnitureQuantityAsync(userId, furniture, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureAffinityAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.update.updateUserFurnitureAffinityAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.UPDATE),
            () => _inner.UpdateUserFurnitureAffinityAsync(userId, furniture, totalDeductions),
            null);
    }

    public Task<Furnitures> GetUserFurnitureByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.view.getUserFurnitureByIdAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.VIEW),
            () => _inner.GetUserFurnitureByIdAsync(userId, Id),
            null);
    }

    public Task<Furnitures> SumPowerUserFurnituresAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_furnitures.view.sumPowerUserFurnituresAsync",
            userId,
            Perm.Of(Module.USER_FURNITURES, Action.VIEW),
            () => _inner.SumPowerUserFurnituresAsync(userId),
            null);
    }

}
