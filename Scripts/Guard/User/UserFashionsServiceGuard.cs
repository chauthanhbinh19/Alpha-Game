using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserFashionsServiceGuard : IUserFashionsService
{
    private readonly UserFashionsService _inner;
    private readonly ServiceGuard _guard;

    public UserFashionsServiceGuard(UserFashionsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Fashions>> GetUserFashionsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_fashions.view.getUserFashionsAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.VIEW),
            () => _inner.GetUserFashionsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserFashionsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_fashions.view.getUserFashionsCountAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.VIEW),
            () => _inner.GetUserFashionsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFashionAsync(string userId, Fashions fashion)
    {
        return _guard.RunForUserAsync(
            "user_fashions.create.insertOrUpdateUserFashionAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserFashionAsync(userId, fashion),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFashionsBatchAsync(string userId, List<Fashions> fashions)
    {
        return _guard.RunForUserAsync(
            "user_fashions.create.insertOrUpdateUserFashionsBatchAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.CREATE),
            () => _inner.InsertOrUpdateUserFashionsBatchAsync(userId, fashions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionLevelAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_fashions.update.updateUserFashionLevelAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.UPDATE),
            () => _inner.UpdateUserFashionLevelAsync(userId, fashion, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionStarAsync(string userId, Fashions fashion)
    {
        return _guard.RunForUserAsync(
            "user_fashions.update.updateUserFashionStarAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.UPDATE),
            () => _inner.UpdateUserFashionStarAsync(userId, fashion),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionQuantityAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_fashions.update.updateUserFashionQuantityAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.UPDATE),
            () => _inner.UpdateUserFashionQuantityAsync(userId, fashion, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionAffinityAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_fashions.update.updateUserFashionAffinityAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.UPDATE),
            () => _inner.UpdateUserFashionAffinityAsync(userId, fashion, totalDeductions),
            null);
    }

    public Task<Fashions> GetUserFashionByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_fashions.view.getUserFashionByIdAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.VIEW),
            () => _inner.GetUserFashionByIdAsync(userId, Id),
            null);
    }

    public Task<Fashions> SumPowerUserFashionsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_fashions.view.sumPowerUserFashionsAsync",
            userId,
            Perm.Of(Module.USER_FASHIONS, Action.VIEW),
            () => _inner.SumPowerUserFashionsAsync(userId),
            null);
    }

}
