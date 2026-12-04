using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBooksRankServiceGuard : IUserBooksRankService
{
    private readonly UserBooksRankService _inner;
    private readonly ServiceGuard _guard;

    public UserBooksRankServiceGuard(UserBooksRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserBookRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_books_rank.view.getUserBookRankAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_RANK, Action.VIEW),
            () => _inner.GetUserBookRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserBookRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_books_rank.create.insertOrUpdateUserBookRankAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserBookRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserBooksRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_books_rank.view.getSumUserBooksRankAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_RANK, Action.VIEW),
            () => _inner.GetSumUserBooksRankAsync(userId, cardId),
            null);
    }

}
