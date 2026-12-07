using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMagicFormationCirclesServiceGuard : IUserMagicFormationCirclesService
{
    private readonly UserMagicFormationCirclesService _inner;
    private readonly ServiceGuard _guard;

    public UserMagicFormationCirclesServiceGuard(UserMagicFormationCirclesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<MagicFormationCircles>> GetUserMagicFormationCirclesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.view.getUserMagicFormationCirclesAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetUserMagicFormationCirclesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserMagicFormationCirclesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.view.getUserMagicFormationCirclesCountAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetUserMagicFormationCirclesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMagicFormationCircleAsync(string userId, MagicFormationCircles magicFormationCircle)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.create.insertOrUpdateUserMagicFormationCircleAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserMagicFormationCircleAsync(userId, magicFormationCircle),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMagicFormationCirclesBatchAsync(string userId, List<MagicFormationCircles> magicFormationCircles)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.create.insertOrUpdateUserMagicFormationCirclesBatchAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserMagicFormationCirclesBatchAsync(userId, magicFormationCircles),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleLevelAsync(string userId, MagicFormationCircles magicFormationCircle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.update.updateUserMagicFormationCircleLevelAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.UPDATE),
            () => _inner.UpdateUserMagicFormationCircleLevelAsync(userId, magicFormationCircle, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleStarAsync(string userId, MagicFormationCircles magicFormationCircle)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.update.updateUserMagicFormationCircleStarAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.UPDATE),
            () => _inner.UpdateUserMagicFormationCircleStarAsync(userId, magicFormationCircle),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleQuantityAsync(string userId, MagicFormationCircles magicFormationCircle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.update.updateUserMagicFormationCircleQuantityAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.UPDATE),
            () => _inner.UpdateUserMagicFormationCircleQuantityAsync(userId, magicFormationCircle, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleAffinityAsync(string userId, MagicFormationCircles magicFormationCircle, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.update.updateUserMagicFormationCircleAffinityAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.UPDATE),
            () => _inner.UpdateUserMagicFormationCircleAffinityAsync(userId, magicFormationCircle, totalDeductions),
            null);
    }

    public Task<MagicFormationCircles> GetUserMagicFormationCircleByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.view.getUserMagicFormationCircleByIdAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.GetUserMagicFormationCircleByIdAsync(userId, Id),
            null);
    }

    public Task<MagicFormationCircles> SumPowerUserMagicFormationCirclesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_magic_formation_circles.view.sumPowerUserMagicFormationCirclesAsync",
            userId,
            Perm.Of(Module.USER_MAGIC_FORMATION_CIRCLES, Action.VIEW),
            () => _inner.SumPowerUserMagicFormationCirclesAsync(userId),
            null);
    }

}
