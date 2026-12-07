using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBooksServiceGuard : IUserBooksService
{
    private readonly UserBooksService _inner;
    private readonly ServiceGuard _guard;

    public UserBooksServiceGuard(UserBooksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Books>> GetUserBooksAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_books.view.getUserBooksAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.GetUserBooksAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserBooksTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_books.view.getUniqueUserBooksTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.GetUniqueUserBooksTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<int> GetUserBooksCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_books.view.getUserBooksCountAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.GetUserBooksCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBookAsync(string userId, Books book)
    {
        return _guard.RunForUserAsync(
            "user_books.create.insertOrUpdateUserBookAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBookAsync(userId, book),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBooksBatchAsync(string userId, List<Books> books)
    {
        return _guard.RunForUserAsync(
            "user_books.create.insertOrUpdateUserBooksBatchAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBooksBatchAsync(userId, books),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBookLevelAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_books.update.updateUserBookLevelAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.UPDATE),
            () => _inner.UpdateUserBookLevelAsync(userId, book, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBookStarAsync(string userId, Books book)
    {
        return _guard.RunForUserAsync(
            "user_books.update.updateUserBookStarAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.UPDATE),
            () => _inner.UpdateUserBookStarAsync(userId, book),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBookQuantityAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_books.update.updateUserBookQuantityAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.UPDATE),
            () => _inner.UpdateUserBookQuantityAsync(userId, book, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBookAffinityAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_books.update.updateUserBookAffinityAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.UPDATE),
            () => _inner.UpdateUserBookAffinityAsync(userId, book, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserBookAsync(string userId, string teamId, string position, string bookId)
    {
        return _guard.RunForUserAsync(
            "user_books.update.updateTeamUserBookAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.UPDATE),
            () => _inner.UpdateTeamUserBookAsync(userId, teamId, position, bookId),
            null);
    }

    public Task<Books> GetUserBookByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_books.view.getUserBookByIdAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.GetUserBookByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId, UserStatsContextDTO sharedContext = null)
    {
        return _guard.RunForUserAsync(
            "user_books.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId, sharedContext),
            sharedContext);
    }

    public Task<Books> SumPowerUserBooksAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_books.view.sumPowerUserBooksAsync",
            userId,
            Perm.Of(Module.USER_BOOKS, Action.VIEW),
            () => _inner.SumPowerUserBooksAsync(userId),
            null);
    }

}
