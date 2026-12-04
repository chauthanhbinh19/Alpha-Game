using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMasterBoardServiceGuard : IUserMasterBoardService
{
    private readonly UserMasterBoardService _inner;
    private readonly ServiceGuard _guard;

    public UserMasterBoardServiceGuard(UserMasterBoardService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<MasterBoard>> GetUserMasterBoardAsync(string userId, string name)
    {
        return _guard.RunForUserAsync(
            "user_master_board.view.getUserMasterBoardAsync",
            userId,
            Perm.Of(Module.USER_MASTER_BOARD, Action.VIEW),
            () => _inner.GetUserMasterBoardAsync(userId, name),
            null);
    }

    public async Task InsertUserMasterBoardAsync(string userId, MasterBoard masterBoard)
    {
        await _guard.RunForUserAsync<bool>(
            "user_master_board.create.insertUserMasterBoardAsync",
            userId,
            Perm.Of(Module.USER_MASTER_BOARD, Action.CREATE),
            async () => { await _inner.InsertUserMasterBoardAsync(userId, masterBoard); return true; },
            null);
    }

    public async Task UpdateUserMasterBoardAsync(string userId, MasterBoard masterBoard)
    {
        await _guard.RunForUserAsync<bool>(
            "user_master_board.update.updateUserMasterBoardAsync",
            userId,
            Perm.Of(Module.USER_MASTER_BOARD, Action.UPDATE),
            async () => { await _inner.UpdateUserMasterBoardAsync(userId, masterBoard); return true; },
            null);
    }

}
