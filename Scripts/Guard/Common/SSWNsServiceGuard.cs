using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SSWNsServiceGuard : ISSWNsService
{
    private readonly SSWNsService _inner;
    private readonly ServiceGuard _guard;

    public SSWNsServiceGuard(SSWNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<SSWNs> GetSSWNByIdAsync(string id)
    {
        return _guard.RunAsync(
            "sswns.view.getSSWNByIdAsync",
            Perm.Of(Module.SSWNS, Action.VIEW),
            () => _inner.GetSSWNByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSSWNAsync(SSWNCreateDTO dto)
    {
        return _guard.RunAsync(
            "sswns.create.insertSSWNAsync",
            Perm.Of(Module.SSWNS, Action.CREATE),
            () => _inner.InsertSSWNAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSSWNAsync(SSWNUpdateDTO dto)
    {
        return _guard.RunAsync(
            "sswns.update.updateSSWNAsync",
            Perm.Of(Module.SSWNS, Action.UPDATE),
            () => _inner.UpdateSSWNAsync(dto),
            dto);
    }

}
