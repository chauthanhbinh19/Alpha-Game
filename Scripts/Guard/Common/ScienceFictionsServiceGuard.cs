using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ScienceFictionsServiceGuard : IScienceFictionsService
{
    private readonly ScienceFictionsService _inner;
    private readonly ServiceGuard _guard;

    public ScienceFictionsServiceGuard(ScienceFictionsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<ScienceFictions> GetScienceFictionByIdAsync(string id)
    {
        return _guard.RunAsync(
            "science_fictions.view.getScienceFictionByIdAsync",
            Perm.Of(Module.SCIENCE_FICTIONS, Action.VIEW),
            () => _inner.GetScienceFictionByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertScienceFictionAsync(ScienceFictionCreateDTO dto)
    {
        return _guard.RunAsync(
            "science_fictions.create.insertScienceFictionAsync",
            Perm.Of(Module.SCIENCE_FICTIONS, Action.CREATE),
            () => _inner.InsertScienceFictionAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateScienceFictionAsync(ScienceFictionUpdateDTO dto)
    {
        return _guard.RunAsync(
            "science_fictions.update.updateScienceFictionAsync",
            Perm.Of(Module.SCIENCE_FICTIONS, Action.UPDATE),
            () => _inner.UpdateScienceFictionAsync(dto),
            dto);
    }

}
