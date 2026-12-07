using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SkillsServiceGuard : ISkillsService
{
    private readonly SkillsService _inner;
    private readonly ServiceGuard _guard;

    public SkillsServiceGuard(SkillsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueSkillsTypesAsync()
    {
        return _guard.RunAsync(
            "skills.view.getUniqueSkillsTypesAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetUniqueSkillsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueSkillsIdAsync()
    {
        return _guard.RunAsync(
            "skills.view.getUniqueSkillsIdAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetUniqueSkillsIdAsync(),
            null);
    }

    public Task<List<Skills>> GetSkillsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "skills.view.getSkillsAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Skills>> GetSkillsSimpleAsync()
    {
        return _guard.RunAsync(
            "skills.view.getSkillsSimpleAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsSimpleAsync(),
            null);
    }

    public Task<List<Skills>> GetSkillsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "skills.view.getSkillsWithoutLimitAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetSkillsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "skills.view.getSkillsCountAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSkillAsync(SkillCreateDTO dto)
    {
        return _guard.RunAsync(
            "skills.create.insertSkillAsync",
            Perm.Of(Module.SKILLS, Action.CREATE),
            () => _inner.InsertSkillAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSkillAsync(SkillUpdateDTO dto)
    {
        return _guard.RunAsync(
            "skills.update.updateSkillAsync",
            Perm.Of(Module.SKILLS, Action.UPDATE),
            () => _inner.UpdateSkillAsync(dto),
            dto);
    }

    public Task<bool> IsSkillDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "skills.view.isSkillDeletedOrInactiveAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.IsSkillDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Skills>> GetSkillsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "skills.view.getSkillsWithPriceAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetSkillsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "skills.view.getSkillsWithPriceCountAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillsWithPriceCountAsync(type),
            null);
    }

    public Task<Skills> GetSkillByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "skills.view.getSkillByIdAsync",
            Perm.Of(Module.SKILLS, Action.VIEW),
            () => _inner.GetSkillByIdAsync(Id),
            null);
    }

    public Task<Skills> SumPowerSkillsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "skills.view.sumPowerSkillsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerSkillsPercentAsync(userId),
            null);
    }

}
