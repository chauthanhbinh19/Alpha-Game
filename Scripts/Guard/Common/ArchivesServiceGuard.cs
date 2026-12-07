using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ArchivesServiceGuard : IArchivesService
{
    private readonly ArchivesService _inner;
    private readonly ServiceGuard _guard;

    public ArchivesServiceGuard(ArchivesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Archives> GetArchiveByIdAsync(string id)
    {
        return _guard.RunAsync(
            "archives.view.getArchiveByIdAsync",
            Perm.Of(Module.ARCHIVES, Action.VIEW),
            () => _inner.GetArchiveByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertArchiveAsync(ArchiveCreateDTO dto)
    {
        return _guard.RunAsync(
            "archives.create.insertArchiveAsync",
            Perm.Of(Module.ARCHIVES, Action.CREATE),
            () => _inner.InsertArchiveAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateArchiveAsync(ArchiveUpdateDTO dto)
    {
        return _guard.RunAsync(
            "archives.update.updateArchiveAsync",
            Perm.Of(Module.ARCHIVES, Action.UPDATE),
            () => _inner.UpdateArchiveAsync(dto),
            dto);
    }

}
