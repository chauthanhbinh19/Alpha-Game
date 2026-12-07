using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ModulesServiceGuard : IModulesService
{
    private readonly ModulesService _inner;
    private readonly ServiceGuard _guard;

    public ModulesServiceGuard(ModulesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Modules> GetModuleByIdAsync(string id)
    {
        return _guard.RunAsync(
            "modules.view.getModuleByIdAsync",
            Perm.Of(Module.MODULES, Action.VIEW),
            () => _inner.GetModuleByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertModuleAsync(ModuleCreateDTO dto)
    {
        return _guard.RunAsync(
            "modules.create.insertModuleAsync",
            Perm.Of(Module.MODULES, Action.CREATE),
            () => _inner.InsertModuleAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateModuleAsync(ModuleUpdateDTO dto)
    {
        return _guard.RunAsync(
            "modules.update.updateModuleAsync",
            Perm.Of(Module.MODULES, Action.UPDATE),
            () => _inner.UpdateModuleAsync(dto),
            dto);
    }

}
