using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCosmicImprintsServiceGuard : IUserCosmicImprintsService
{
    private readonly UserCosmicImprintsService _inner;
    private readonly ServiceGuard _guard;

    public UserCosmicImprintsServiceGuard(UserCosmicImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserCosmicImprints> GetUserCosmicImprintsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_cosmic_imprints.view.getUserCosmicImprintsAsync",
            userId,
            Perm.Of(Module.USER_COSMIC_IMPRINTS, Action.VIEW),
            () => _inner.GetUserCosmicImprintsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCosmicImprintsAsync(string userId, UserCosmicImprints CosmicImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_cosmic_imprints.create.insertOrUpdateUserCosmicImprintsAsync",
            userId,
            Perm.Of(Module.USER_COSMIC_IMPRINTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCosmicImprintsAsync(userId, CosmicImprints, type, totalDeductions),
            null);
    }

    public Task<UserCosmicImprints> GetSumUserCosmicImprintsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_cosmic_imprints.view.getSumUserCosmicImprintsAsync",
            userId,
            Perm.Of(Module.USER_COSMIC_IMPRINTS, Action.VIEW),
            () => _inner.GetSumUserCosmicImprintsAsync(userId),
            null);
    }

}
