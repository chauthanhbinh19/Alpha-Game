using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MasterBoardServiceGuard : IMasterBoardService
{
    private readonly MasterBoardService _inner;
    private readonly ServiceGuard _guard;

    public MasterBoardServiceGuard(MasterBoardService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueNameAsync()
    {
        return _guard.RunAsync(
            "master_board.view.getUniqueNameAsync",
            Perm.Of(Module.MASTER_BOARD, Action.VIEW),
            () => _inner.GetUniqueNameAsync(),
            null);
    }

}
