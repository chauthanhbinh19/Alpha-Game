using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBooksMasterServiceGuard : IUserBooksMasterService
{
    private readonly UserBooksMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserBooksMasterServiceGuard(UserBooksMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserBookMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_books_master.view.getUserBookMasterAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_MASTER, Action.VIEW),
            () => _inner.GetUserBookMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserBookMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_books_master.create.insertOrUpdateUserBookMasterAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserBookMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserBooksMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_books_master.view.getSumUserBooksMasterAsync",
            userId,
            Perm.Of(Module.USER_BOOKS_MASTER, Action.VIEW),
            () => _inner.GetSumUserBooksMasterAsync(userId, cardId),
            null);
    }

}
