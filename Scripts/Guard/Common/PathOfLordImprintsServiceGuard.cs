using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PathOfLordImprintsServiceGuard : IPathOfLordImprintsService
{
    private readonly PathOfLordImprintsService _inner;
    private readonly ServiceGuard _guard;

    public PathOfLordImprintsServiceGuard(PathOfLordImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<PathOfLordImprints> GetPathOfLordImprintByIdAsync(string id)
    {
        return _guard.RunAsync(
            "path_of_lord_imprints.view.getPathOfLordImprintByIdAsync",
            Perm.Of(Module.PATH_OF_LORD_IMPRINTS, Action.VIEW),
            () => _inner.GetPathOfLordImprintByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPathOfLordImprintAsync(PathOfLordImprintCreateDTO dto)
    {
        return _guard.RunAsync(
            "path_of_lord_imprints.create.insertPathOfLordImprintAsync",
            Perm.Of(Module.PATH_OF_LORD_IMPRINTS, Action.CREATE),
            () => _inner.InsertPathOfLordImprintAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePathOfLordImprintAsync(PathOfLordImprintUpdateDTO dto)
    {
        return _guard.RunAsync(
            "path_of_lord_imprints.update.updatePathOfLordImprintAsync",
            Perm.Of(Module.PATH_OF_LORD_IMPRINTS, Action.UPDATE),
            () => _inner.UpdatePathOfLordImprintAsync(dto),
            dto);
    }

}
