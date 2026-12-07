using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class VehiclesServiceGuard : IVehiclesService
{
    private readonly VehiclesService _inner;
    private readonly ServiceGuard _guard;

    public VehiclesServiceGuard(VehiclesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueVehiclesTypesAsync()
    {
        return _guard.RunAsync(
            "vehicles.view.getUniqueVehiclesTypesAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetUniqueVehiclesTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueVehiclesIdAsync()
    {
        return _guard.RunAsync(
            "vehicles.view.getUniqueVehiclesIdAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetUniqueVehiclesIdAsync(),
            null);
    }

    public Task<List<Vehicles>> GetVehiclesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Vehicles>> GetVehiclesSimpleAsync()
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesSimpleAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesSimpleAsync(),
            null);
    }

    public Task<List<Vehicles>> GetVehiclesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesWithoutLimitAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetVehiclesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesCountAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertVehicleAsync(VehicleCreateDTO dto)
    {
        return _guard.RunAsync(
            "vehicles.create.insertVehicleAsync",
            Perm.Of(Module.VEHICLES, Action.CREATE),
            () => _inner.InsertVehicleAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateVehicleAsync(VehicleUpdateDTO dto)
    {
        return _guard.RunAsync(
            "vehicles.update.updateVehicleAsync",
            Perm.Of(Module.VEHICLES, Action.UPDATE),
            () => _inner.UpdateVehicleAsync(dto),
            dto);
    }

    public Task<bool> IsVehicleDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "vehicles.view.isVehicleDeletedOrInactiveAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.IsVehicleDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Vehicles>> GetVehiclesWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesWithPriceAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetVehiclesWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "vehicles.view.getVehiclesWithPriceCountAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehiclesWithPriceCountAsync(type),
            null);
    }

    public Task<Vehicles> GetVehicleByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "vehicles.view.getVehicleByIdAsync",
            Perm.Of(Module.VEHICLES, Action.VIEW),
            () => _inner.GetVehicleByIdAsync(Id),
            null);
    }

    public Task<Vehicles> SumPowerVehiclesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "vehicles.view.sumPowerVehiclesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerVehiclesPercentAsync(userId),
            null);
    }

}
