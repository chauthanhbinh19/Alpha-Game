using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPathOfLordImprintsServiceGuard : IUserPathOfLordImprintsService
{
    private readonly UserPathOfLordImprintsService _inner;
    private readonly ServiceGuard _guard;

    public UserPathOfLordImprintsServiceGuard(UserPathOfLordImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserPathOfLordImprints> GetUserPathOfLordImprintsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_path_of_lord_imprints.view.getUserPathOfLordImprintsAsync",
            userId,
            Perm.Of(Module.USER_PATH_OF_LORD_IMPRINTS, Action.VIEW),
            () => _inner.GetUserPathOfLordImprintsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPathOfLordImprintsAsync(string userId, UserPathOfLordImprints PathOfLordImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_path_of_lord_imprints.create.insertOrUpdateUserPathOfLordImprintsAsync",
            userId,
            Perm.Of(Module.USER_PATH_OF_LORD_IMPRINTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPathOfLordImprintsAsync(userId, PathOfLordImprints, type, totalDeductions),
            null);
    }

    public Task<UserPathOfLordImprints> GetSumUserPathOfLordImprintsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_path_of_lord_imprints.view.getSumUserPathOfLordImprintsAsync",
            userId,
            Perm.Of(Module.USER_PATH_OF_LORD_IMPRINTS, Action.VIEW),
            () => _inner.GetSumUserPathOfLordImprintsAsync(userId),
            null);
    }

}
