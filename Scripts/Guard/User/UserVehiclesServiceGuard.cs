using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserVehiclesServiceGuard : IUserVehiclesService
{
    private readonly UserVehiclesService _inner;
    private readonly ServiceGuard _guard;

    public UserVehiclesServiceGuard(UserVehiclesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Vehicles>> GetUserVehiclesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.view.getUserVehiclesAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.VIEW),
            () => _inner.GetUserVehiclesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserVehiclesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.view.getUserVehiclesCountAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.VIEW),
            () => _inner.GetUserVehiclesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserVehicleAsync(string userId, Vehicles vehicle)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.create.insertOrUpdateUserVehicleAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserVehicleAsync(userId, vehicle),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserVehiclesBatchAsync(string userId, List<Vehicles> vehicles)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.create.insertOrUpdateUserVehiclesBatchAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserVehiclesBatchAsync(userId, vehicles),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleLevelAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.update.updateUserVehicleLevelAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.UPDATE),
            () => _inner.UpdateUserVehicleLevelAsync(userId, vehicle, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleStarAsync(string userId, Vehicles vehicle)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.update.updateUserVehicleStarAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.UPDATE),
            () => _inner.UpdateUserVehicleStarAsync(userId, vehicle),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleQuantityAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.update.updateUserVehicleQuantityAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.UPDATE),
            () => _inner.UpdateUserVehicleQuantityAsync(userId, vehicle, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleAffinityAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.update.updateUserVehicleAffinityAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.UPDATE),
            () => _inner.UpdateUserVehicleAffinityAsync(userId, vehicle, totalDeductions),
            null);
    }

    public Task<Vehicles> GetUserVehicleByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.view.getUserVehicleByIdAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.VIEW),
            () => _inner.GetUserVehicleByIdAsync(userId, Id),
            null);
    }

    public Task<Vehicles> SumPowerUserVehiclesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_vehicles.view.sumPowerUserVehiclesAsync",
            userId,
            Perm.Of(Module.USER_VEHICLES, Action.VIEW),
            () => _inner.SumPowerUserVehiclesAsync(userId),
            null);
    }

}
