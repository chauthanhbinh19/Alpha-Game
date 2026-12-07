using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CosmicImprintsServiceGuard : ICosmicImprintsService
{
    private readonly CosmicImprintsService _inner;
    private readonly ServiceGuard _guard;

    public CosmicImprintsServiceGuard(CosmicImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<CosmicImprints> GetCosmicImprintByIdAsync(string id)
    {
        return _guard.RunAsync(
            "cosmic_imprints.view.getCosmicImprintByIdAsync",
            Perm.Of(Module.COSMIC_IMPRINTS, Action.VIEW),
            () => _inner.GetCosmicImprintByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCosmicImprintAsync(CosmicImprintCreateDTO dto)
    {
        return _guard.RunAsync(
            "cosmic_imprints.create.insertCosmicImprintAsync",
            Perm.Of(Module.COSMIC_IMPRINTS, Action.CREATE),
            () => _inner.InsertCosmicImprintAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCosmicImprintAsync(CosmicImprintUpdateDTO dto)
    {
        return _guard.RunAsync(
            "cosmic_imprints.update.updateCosmicImprintAsync",
            Perm.Of(Module.COSMIC_IMPRINTS, Action.UPDATE),
            () => _inner.UpdateCosmicImprintAsync(dto),
            dto);
    }

}
