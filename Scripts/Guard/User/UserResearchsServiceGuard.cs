using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserResearchsServiceGuard : IUserResearchsService
{
    private readonly UserResearchsService _inner;
    private readonly ServiceGuard _guard;

    public UserResearchsServiceGuard(UserResearchsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserResearchs> GetUserResearchsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_researchs.view.getUserResearchsAsync",
            userId,
            Perm.Of(Module.USER_RESEARCHS, Action.VIEW),
            () => _inner.GetUserResearchsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserResearchsAsync(string userId, UserResearchs Researchs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_researchs.create.insertOrUpdateUserResearchsAsync",
            userId,
            Perm.Of(Module.USER_RESEARCHS, Action.CREATE),
            () => _inner.InsertOrUpdateUserResearchsAsync(userId, Researchs, type, totalDeductions),
            null);
    }

    public Task<UserResearchs> GetSumUserResearchsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_researchs.view.getSumUserResearchsAsync",
            userId,
            Perm.Of(Module.USER_RESEARCHS, Action.VIEW),
            () => _inner.GetSumUserResearchsAsync(userId),
            null);
    }

}
