using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UpgradesServiceGuard : IUpgradesService
{
    private readonly UpgradesService _inner;
    private readonly ServiceGuard _guard;

    public UpgradesServiceGuard(UpgradesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Upgrades> GetUpgradeByIdAsync(string id)
    {
        return _guard.RunAsync(
            "upgrades.view.getUpgradeByIdAsync",
            Perm.Of(Module.UPGRADES, Action.VIEW),
            () => _inner.GetUpgradeByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUpgradeAsync(UpgradeCreateDTO dto)
    {
        return _guard.RunAsync(
            "upgrades.create.insertUpgradeAsync",
            Perm.Of(Module.UPGRADES, Action.CREATE),
            () => _inner.InsertUpgradeAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUpgradeAsync(UpgradeUpdateDTO dto)
    {
        return _guard.RunAsync(
            "upgrades.update.updateUpgradeAsync",
            Perm.Of(Module.UPGRADES, Action.UPDATE),
            () => _inner.UpdateUpgradeAsync(dto),
            dto);
    }

}
