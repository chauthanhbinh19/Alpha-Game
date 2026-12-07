using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MastersServiceGuard : IMastersService
{
    private readonly MastersService _inner;
    private readonly ServiceGuard _guard;

    public MastersServiceGuard(MastersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Masters> GetMasterByIdAsync(string id)
    {
        return _guard.RunAsync(
            "masters.view.getMasterByIdAsync",
            Perm.Of(Module.MASTERS, Action.VIEW),
            () => _inner.GetMasterByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMasterAsync(MasterCreateDTO dto)
    {
        return _guard.RunAsync(
            "masters.create.insertMasterAsync",
            Perm.Of(Module.MASTERS, Action.CREATE),
            () => _inner.InsertMasterAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMasterAsync(MasterUpdateDTO dto)
    {
        return _guard.RunAsync(
            "masters.update.updateMasterAsync",
            Perm.Of(Module.MASTERS, Action.UPDATE),
            () => _inner.UpdateMasterAsync(dto),
            dto);
    }

}
