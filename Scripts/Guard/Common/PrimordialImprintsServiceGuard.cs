using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PrimordialImprintsServiceGuard : IPrimordialImprintsService
{
    private readonly PrimordialImprintsService _inner;
    private readonly ServiceGuard _guard;

    public PrimordialImprintsServiceGuard(PrimordialImprintsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<PrimordialImprints> GetPrimordialImprintByIdAsync(string id)
    {
        return _guard.RunAsync(
            "primordial_imprints.view.getPrimordialImprintByIdAsync",
            Perm.Of(Module.PRIMORDIAL_IMPRINTS, Action.VIEW),
            () => _inner.GetPrimordialImprintByIdAsync(id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPrimordialImprintAsync(PrimordialImprintCreateDTO dto)
    {
        return _guard.RunAsync(
            "primordial_imprints.create.insertPrimordialImprintAsync",
            Perm.Of(Module.PRIMORDIAL_IMPRINTS, Action.CREATE),
            () => _inner.InsertPrimordialImprintAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePrimordialImprintAsync(PrimordialImprintUpdateDTO dto)
    {
        return _guard.RunAsync(
            "primordial_imprints.update.updatePrimordialImprintAsync",
            Perm.Of(Module.PRIMORDIAL_IMPRINTS, Action.UPDATE),
            () => _inner.UpdatePrimordialImprintAsync(dto),
            dto);
    }

}
