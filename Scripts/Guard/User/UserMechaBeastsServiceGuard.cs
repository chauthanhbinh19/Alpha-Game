using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMechaBeastsServiceGuard : IUserMechaBeastsService
{
    private readonly UserMechaBeastsService _inner;
    private readonly ServiceGuard _guard;

    public UserMechaBeastsServiceGuard(UserMechaBeastsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<MechaBeasts>> GetUserMechaBeastsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.view.getUserMechaBeastsAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.VIEW),
            () => _inner.GetUserMechaBeastsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserMechaBeastsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.view.getUserMechaBeastsCountAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.VIEW),
            () => _inner.GetUserMechaBeastsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMechaBeastAsync(string userId, MechaBeasts mechaBeast)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.create.insertOrUpdateUserMechaBeastAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserMechaBeastAsync(userId, mechaBeast),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMechaBeastsBatchAsync(string userId, List<MechaBeasts> mechaBeasts)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.create.insertOrUpdateUserMechaBeastsBatchAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserMechaBeastsBatchAsync(userId, mechaBeasts),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastLevelAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.update.updateUserMechaBeastLevelAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserMechaBeastLevelAsync(userId, mechaBeast, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastStarAsync(string userId, MechaBeasts mechaBeast)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.update.updateUserMechaBeastStarAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserMechaBeastStarAsync(userId, mechaBeast),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastQuantityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.update.updateUserMechaBeastQuantityAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserMechaBeastQuantityAsync(userId, mechaBeast, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastAffinityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.update.updateUserMechaBeastAffinityAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserMechaBeastAffinityAsync(userId, mechaBeast, totalDeductions),
            null);
    }

    public Task<MechaBeasts> GetUserMechaBeastByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.view.getUserMechaBeastByIdAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.VIEW),
            () => _inner.GetUserMechaBeastByIdAsync(userId, Id),
            null);
    }

    public Task<MechaBeasts> SumPowerUserMechaBeastsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_mecha_beasts.view.sumPowerUserMechaBeastsAsync",
            userId,
            Perm.Of(Module.USER_MECHA_BEASTS, Action.VIEW),
            () => _inner.SumPowerUserMechaBeastsAsync(userId),
            null);
    }

}
