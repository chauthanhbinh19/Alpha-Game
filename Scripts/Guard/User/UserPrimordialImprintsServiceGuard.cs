using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPrimordialImprintsServiceGuard : IUserPrimordialImprintsService
{
    private readonly UserPrimordialImprintsService _inner;
    private readonly ServiceGuard _guard;

    public UserPrimordialImprintsServiceGuard(UserPrimordialImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserPrimordialImprints> GetUserPrimordialImprintsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_primordial_imprints.view.getUserPrimordialImprintsAsync",
            userId,
            Perm.Of(Module.USER_PRIMORDIAL_IMPRINTS, Action.VIEW),
            () => _inner.GetUserPrimordialImprintsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPrimordialImprintsAsync(string userId, UserPrimordialImprints PrimordialImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_primordial_imprints.create.insertOrUpdateUserPrimordialImprintsAsync",
            userId,
            Perm.Of(Module.USER_PRIMORDIAL_IMPRINTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPrimordialImprintsAsync(userId, PrimordialImprints, type, totalDeductions),
            null);
    }

    public Task<UserPrimordialImprints> GetSumUserPrimordialImprintsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_primordial_imprints.view.getSumUserPrimordialImprintsAsync",
            userId,
            Perm.Of(Module.USER_PRIMORDIAL_IMPRINTS, Action.VIEW),
            () => _inner.GetSumUserPrimordialImprintsAsync(userId),
            null);
    }

}
