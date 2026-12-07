using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PlantsServiceGuard : IPlantsService
{
    private readonly PlantsService _inner;
    private readonly ServiceGuard _guard;

    public PlantsServiceGuard(PlantsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniquePlantsIdAsync()
    {
        return _guard.RunAsync(
            "plants.view.getUniquePlantsIdAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetUniquePlantsIdAsync(),
            null);
    }

    public Task<List<Plants>> GetPlantsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "plants.view.getPlantsAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Plants>> GetPlantsSimpleAsync()
    {
        return _guard.RunAsync(
            "plants.view.getPlantsSimpleAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsSimpleAsync(),
            null);
    }

    public Task<List<Plants>> GetPlantsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "plants.view.getPlantsWithoutLimitAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetPlantsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "plants.view.getPlantsCountAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPlantAsync(PlantCreateDTO dto)
    {
        return _guard.RunAsync(
            "plants.create.insertPlantAsync",
            Perm.Of(Module.PLANTS, Action.CREATE),
            () => _inner.InsertPlantAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePlantAsync(PlantUpdateDTO dto)
    {
        return _guard.RunAsync(
            "plants.update.updatePlantAsync",
            Perm.Of(Module.PLANTS, Action.UPDATE),
            () => _inner.UpdatePlantAsync(dto),
            dto);
    }

    public Task<bool> IsPlantDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "plants.view.isPlantDeletedOrInactiveAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.IsPlantDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Plants>> GetPlantsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "plants.view.getPlantsWithPriceAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetPlantsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "plants.view.getPlantsWithPriceCountAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantsWithPriceCountAsync(),
            null);
    }

    public Task<Plants> GetPlantByIdAsync(string id)
    {
        return _guard.RunAsync(
            "plants.view.getPlantByIdAsync",
            Perm.Of(Module.PLANTS, Action.VIEW),
            () => _inner.GetPlantByIdAsync(id),
            null);
    }

    public Task<Plants> SumPowerPlantsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "plants.view.sumPowerPlantsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerPlantsPercentAsync(userId),
            null);
    }

}
