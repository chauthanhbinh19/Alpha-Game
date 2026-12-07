using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserModulesServiceGuard : IUserModulesService
{
    private readonly UserModulesService _inner;
    private readonly ServiceGuard _guard;

    public UserModulesServiceGuard(UserModulesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserModules> GetUserModulesAsync(string userId, string moduleId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_modules.view.getUserModulesAsync",
            userId,
            Perm.Of(Module.USER_MODULES, Action.VIEW),
            () => _inner.GetUserModulesAsync(userId, moduleId, stat),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserModulesAsync(string userId, UserModules module, IStats stat, List<RecipeItemDetailDTO> totalDeductions = null)
    {
        return _guard.RunForUserAsync(
            "user_modules.create.insertOrUpdateUserModulesAsync",
            userId,
            Perm.Of(Module.USER_MODULES, Action.CREATE),
            () => _inner.InsertOrUpdateUserModulesAsync(userId, module, stat, totalDeductions),
            null);
    }

    public Task<UserModules> GetSumUserModulesAsync(string userId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_modules.view.getSumUserModulesAsync",
            userId,
            Perm.Of(Module.USER_MODULES, Action.VIEW),
            () => _inner.GetSumUserModulesAsync(userId, stat),
            null);
    }

}
