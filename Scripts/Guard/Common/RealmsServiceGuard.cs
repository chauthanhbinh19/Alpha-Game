using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RealmsServiceGuard : IRealmsService
{
    private readonly RealmsService _inner;
    private readonly ServiceGuard _guard;

    public RealmsServiceGuard(RealmsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    // =========================================================
    // 1. REALM PATH
    // =========================================================

    public Task<List<RealmPath>> GetAllPathsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllPathsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllPathsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreatePathAsync(RealmPathCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createPathAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreatePathAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePathAsync(RealmPathUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updatePathAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdatePathAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeletePathAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deletePathAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeletePathAsync(id, ct),
            id);
    }

    // =========================================================
    // 2. REALM BRANCH
    // =========================================================

    public Task<List<RealmBranch>> GetAllBranchesAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllBranchesAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllBranchesAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateBranchAsync(RealmBranchCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createBranchAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateBranchAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBranchAsync(RealmBranchUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateBranchAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateBranchAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteBranchAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteBranchAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteBranchAsync(id, ct),
            id);
    }

    // =========================================================
    // 3. REALM STEP
    // =========================================================

    public Task<List<RealmStep>> GetAllStepsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllStepsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllStepsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateStepAsync(RealmStepCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createStepAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateStepAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStepAsync(RealmStepUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateStepAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateStepAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteStepAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteStepAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteStepAsync(id, ct),
            id);
    }

    // =========================================================
    // 4. REALM ASCENSION
    // =========================================================

    public Task<List<RealmAscension>> GetAllAscensionsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllAscensionsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllAscensionsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateAscensionAsync(RealmAscensionCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createAscensionAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateAscensionAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAscensionAsync(RealmAscensionUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateAscensionAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateAscensionAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteAscensionAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteAscensionAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteAscensionAsync(id, ct),
            id);
    }

    // =========================================================
    // 5. REALM MAJOR
    // =========================================================

    public Task<List<RealmMajor>> GetAllMajorsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllMajorsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllMajorsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateMajorAsync(RealmMajorCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createMajorAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateMajorAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMajorAsync(RealmMajorUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateMajorAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateMajorAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteMajorAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteMajorAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteMajorAsync(id, ct),
            id);
    }

    // =========================================================
    // 6. REALM PATH BRANCH
    // =========================================================

    public Task<List<RealmPathBranch>> GetAllPathBranchesAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllPathBranchesAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllPathBranchesAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreatePathBranchAsync(RealmPathBranchCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createPathBranchAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreatePathBranchAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePathBranchAsync(RealmPathBranchUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updatePathBranchAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdatePathBranchAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeletePathBranchAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deletePathBranchAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeletePathBranchAsync(id, ct),
            id);
    }

    // =========================================================
    // 7. REALM STEP ASCENSION
    // =========================================================

    public Task<List<RealmStepAscension>> GetAllStepAscensionsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllStepAscensionsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllStepAscensionsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateStepAscensionAsync(RealmStepAscensionCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createStepAscensionAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateStepAscensionAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStepAscensionAsync(RealmStepAscensionUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateStepAscensionAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateStepAscensionAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteStepAscensionAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteStepAscensionAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteStepAscensionAsync(id, ct),
            id);
    }

    // =========================================================
    // 8. REALM ASCENSION MAJOR
    // =========================================================

    public Task<List<RealmAscensionMajor>> GetAllAscensionMajorsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllAscensionMajorsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllAscensionMajorsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateAscensionMajorAsync(RealmAscensionMajorCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createAscensionMajorAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateAscensionMajorAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAscensionMajorAsync(RealmAscensionMajorUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateAscensionMajorAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateAscensionMajorAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteAscensionMajorAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteAscensionMajorAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteAscensionMajorAsync(id, ct),
            id);
    }

    // =========================================================
    // 9. REALM BRANCH STEP
    // =========================================================

    public Task<List<RealmBranchStep>> GetAllBranchStepsAsync(CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.view.getAllBranchStepsAsync",
            Perm.Of(Module.REALMS, Action.VIEW),
            () => _inner.GetAllBranchStepsAsync(ct),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> CreateBranchStepAsync(RealmBranchStepCreateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.create.createBranchStepAsync",
            Perm.Of(Module.REALMS, Action.CREATE),
            () => _inner.CreateBranchStepAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBranchStepAsync(RealmBranchStepUpdateDTO dto, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.update.updateBranchStepAsync",
            Perm.Of(Module.REALMS, Action.UPDATE),
            () => _inner.UpdateBranchStepAsync(dto, ct),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> DeleteBranchStepAsync(uint id, CancellationToken ct = default)
    {
        return _guard.RunAsync(
            "realms.delete.deleteBranchStepAsync",
            Perm.Of(Module.REALMS, Action.DELETE),
            () => _inner.DeleteBranchStepAsync(id, ct),
            id);
    }
}
