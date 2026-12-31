using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ClassesServiceGuard : IClassesService
{
    private readonly ClassesService _inner;
    private readonly ServiceGuard _guard;

    public ClassesServiceGuard(ClassesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Classes>> GetClassesAsync()
    {
        return _guard.RunAsync(
            "classes.view.getClassesAsync",
            Perm.Of(Module.CLASSES, Action.VIEW),
            () => _inner.GetClassesAsync(),
            null);
    }

    public Task<Classes> GetClassesByIdAsync(string id)
    {
        return _guard.RunAsync(
            "classes.view.getClassesById",
            Perm.Of(Module.CLASSES, Action.VIEW),
            () => _inner.GetClassesByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertClassesAsync(ClassCreateDTO dto)
    {
        return _guard.RunAsync(
            "classes.create.insertClassesAsync",
            Perm.Of(Module.CLASSES, Action.CREATE),
            () => _inner.InsertClassesAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateClassesAsync(ClassUpdateDTO dto)
    {
        return _guard.RunAsync(
            "classes.update.updateClassesAsync",
            Perm.Of(Module.CLASSES, Action.UPDATE),
            () => _inner.UpdateClassesAsync(dto),
            dto);
    }

    public Task<bool> DeleteClassesAsync(string id)
    {
        return _guard.RunAsync(
            "classes.delete.deleteClassesAsync",
            Perm.Of(Module.CLASSES, Action.DELETE),
            () => _inner.DeleteClassesAsync(id),
            null);
    }
}