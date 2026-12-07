using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class TechnologiesServiceGuard : ITechnologiesService
{
    private readonly TechnologiesService _inner;
    private readonly ServiceGuard _guard;

    public TechnologiesServiceGuard(TechnologiesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueTechnologiesIdAsync()
    {
        return _guard.RunAsync(
            "technologies.view.getUniqueTechnologiesIdAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetUniqueTechnologiesIdAsync(),
            null);
    }

    public Task<List<Technologies>> GetTechnologiesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Technologies>> GetTechnologiesSimpleAsync()
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesSimpleAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesSimpleAsync(),
            null);
    }

    public Task<List<Technologies>> GetTechnologiesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesWithoutLimitAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetTechnologiesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesCountAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertTechnologyAsync(TechnologyCreateDTO dto)
    {
        return _guard.RunAsync(
            "technologies.create.insertTechnologyAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.CREATE),
            () => _inner.InsertTechnologyAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTechnologyAsync(TechnologyUpdateDTO dto)
    {
        return _guard.RunAsync(
            "technologies.update.updateTechnologyAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.UPDATE),
            () => _inner.UpdateTechnologyAsync(dto),
            dto);
    }

    public Task<bool> IsTechnologyDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "technologies.view.isTechnologyDeletedOrInactiveAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.IsTechnologyDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Technologies>> GetTechnologiesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesWithPriceAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetTechnologiesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologiesWithPriceCountAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologiesWithPriceCountAsync(),
            null);
    }

    public Task<Technologies> GetTechnologyByIdAsync(string id)
    {
        return _guard.RunAsync(
            "technologies.view.getTechnologyByIdAsync",
            Perm.Of(Module.TECHNOLOGIES, Action.VIEW),
            () => _inner.GetTechnologyByIdAsync(id),
            null);
    }

    public Task<Technologies> SumPowerTechnologiesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "technologies.view.sumPowerTechnologiesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerTechnologiesPercentAsync(userId),
            null);
    }

}
