using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BuildingsServiceGuard : IBuildingsService
{
    private readonly BuildingsService _inner;
    private readonly ServiceGuard _guard;

    public BuildingsServiceGuard(BuildingsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBuildingsTypesAsync()
    {
        return _guard.RunAsync(
            "buildings.view.getUniqueBuildingsTypesAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetUniqueBuildingsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueBuildingsIdAsync()
    {
        return _guard.RunAsync(
            "buildings.view.getUniqueBuildingsIdAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetUniqueBuildingsIdAsync(),
            null);
    }

    public Task<List<Buildings>> GetBuildingsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Buildings>> GetBuildingsSimpleAsync()
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsSimpleAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsSimpleAsync(),
            null);
    }

    public Task<List<Buildings>> GetBuildingsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsWithoutLimitAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetBuildingsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsCountAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBuildingAsync(BuildingCreateDTO dto)
    {
        return _guard.RunAsync(
            "buildings.create.insertBuildingAsync",
            Perm.Of(Module.BUILDINGS, Action.CREATE),
            () => _inner.InsertBuildingAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBuildingAsync(BuildingUpdateDTO dto)
    {
        return _guard.RunAsync(
            "buildings.update.updateBuildingAsync",
            Perm.Of(Module.BUILDINGS, Action.UPDATE),
            () => _inner.UpdateBuildingAsync(dto),
            dto);
    }

    public Task<bool> IsBuildingDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "buildings.view.isBuildingDeletedOrInactiveAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.IsBuildingDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Buildings>> GetBuildingsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsWithPriceAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetBuildingsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingsWithPriceCountAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingsWithPriceCountAsync(type),
            null);
    }

    public Task<Buildings> GetBuildingByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "buildings.view.getBuildingByIdAsync",
            Perm.Of(Module.BUILDINGS, Action.VIEW),
            () => _inner.GetBuildingByIdAsync(Id),
            null);
    }

    public Task<Buildings> SumPowerBuildingsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "buildings.view.sumPowerBuildingsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBuildingsPercentAsync(userId),
            null);
    }

}
