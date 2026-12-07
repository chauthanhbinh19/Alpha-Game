using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class ResearchsServiceGuard : IResearchsService
{
    private readonly ResearchsService _inner;
    private readonly ServiceGuard _guard;

    public ResearchsServiceGuard(ResearchsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<Researchs> GetResearchByIdAsync(string id)
    {
        return _guard.RunAsync(
            "researchs.view.getResearchByIdAsync",
            Perm.Of(Module.RESEARCHS, Action.VIEW),
            () => _inner.GetResearchByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertResearchAsync(ResearchCreateDTO dto)
    {
        return _guard.RunAsync(
            "researchs.create.insertResearchAsync",
            Perm.Of(Module.RESEARCHS, Action.CREATE),
            () => _inner.InsertResearchAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateResearchAsync(ResearchUpdateDTO dto)
    {
        return _guard.RunAsync(
            "researchs.update.updateResearchAsync",
            Perm.Of(Module.RESEARCHS, Action.UPDATE),
            () => _inner.UpdateResearchAsync(dto),
            dto);
    }

}
