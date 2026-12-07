using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserScienceFictionsServiceGuard : IUserScienceFictionsService
{
    private readonly UserScienceFictionsService _inner;
    private readonly ServiceGuard _guard;

    public UserScienceFictionsServiceGuard(UserScienceFictionsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserScienceFictions> GetUserScienceFictionsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_science_fictions.view.getUserScienceFictionsAsync",
            userId,
            Perm.Of(Module.USER_SCIENCE_FICTIONS, Action.VIEW),
            () => _inner.GetUserScienceFictionsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserScienceFictionsAsync(string userId, UserScienceFictions scienceFiction, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_science_fictions.create.insertOrUpdateUserScienceFictionsAsync",
            userId,
            Perm.Of(Module.USER_SCIENCE_FICTIONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserScienceFictionsAsync(userId, scienceFiction, type, totalDeductions),
            null);
    }

    public Task<UserScienceFictions> GetSumUserScienceFictionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_science_fictions.view.getSumUserScienceFictionsAsync",
            userId,
            Perm.Of(Module.USER_SCIENCE_FICTIONS, Action.VIEW),
            () => _inner.GetSumUserScienceFictionsAsync(userId),
            null);
    }

}
