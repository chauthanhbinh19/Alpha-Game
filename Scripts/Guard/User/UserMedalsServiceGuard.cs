using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMedalsServiceGuard : IUserMedalsService
{
    private readonly UserMedalsService _inner;
    private readonly ServiceGuard _guard;

    public UserMedalsServiceGuard(UserMedalsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Medals>> GetUserMedalsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_medals.view.getUserMedalsAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.VIEW),
            () => _inner.GetUserMedalsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserMedalsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_medals.view.getUserMedalsCountAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.VIEW),
            () => _inner.GetUserMedalsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMedalAsync(string userId, Medals medal)
    {
        return _guard.RunForUserAsync(
            "user_medals.create.insertOrUpdateUserMedalAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserMedalAsync(userId, medal),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMedalsBatchAsync(string userId, List<Medals> medals)
    {
        return _guard.RunForUserAsync(
            "user_medals.create.insertOrUpdateUserMedalsBatchAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserMedalsBatchAsync(userId, medals),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalLevelAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_medals.update.updateUserMedalLevelAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.UPDATE),
            () => _inner.UpdateUserMedalLevelAsync(userId, medal, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalStarAsync(string userId, Medals medal)
    {
        return _guard.RunForUserAsync(
            "user_medals.update.updateUserMedalStarAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.UPDATE),
            () => _inner.UpdateUserMedalStarAsync(userId, medal),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalQuantityAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_medals.update.updateUserMedalQuantityAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.UPDATE),
            () => _inner.UpdateUserMedalQuantityAsync(userId, medal, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalAffinityAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_medals.update.updateUserMedalAffinityAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.UPDATE),
            () => _inner.UpdateUserMedalAffinityAsync(userId, medal, totalDeductions),
            null);
    }

    public Task<Medals> GetUserMedalByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_medals.view.getUserMedalByIdAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.VIEW),
            () => _inner.GetUserMedalByIdAsync(userId, Id),
            null);
    }

    public Task<Medals> SumPowerUserMedalsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_medals.view.sumPowerUserMedalsAsync",
            userId,
            Perm.Of(Module.USER_MEDALS, Action.VIEW),
            () => _inner.SumPowerUserMedalsAsync(userId),
            null);
    }

}
