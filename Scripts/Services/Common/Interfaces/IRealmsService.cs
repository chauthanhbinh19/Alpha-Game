using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IRealmsService
{
    // 1. RealmPath
    Task<List<RealmPath>> GetAllPathsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreatePathAsync(RealmPathCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdatePathAsync(RealmPathUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeletePathAsync(uint id, CancellationToken ct = default);

    // 2. RealmBranch
    Task<List<RealmBranch>> GetAllBranchesAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateBranchAsync(RealmBranchCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateBranchAsync(RealmBranchUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteBranchAsync(uint id, CancellationToken ct = default);

    // 3. RealmStep
    Task<List<RealmStep>> GetAllStepsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateStepAsync(RealmStepCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateStepAsync(RealmStepUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteStepAsync(uint id, CancellationToken ct = default);

    // 4. RealmAscension
    Task<List<RealmAscension>> GetAllAscensionsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateAscensionAsync(RealmAscensionCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateAscensionAsync(RealmAscensionUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteAscensionAsync(uint id, CancellationToken ct = default);

    // 5. RealmMajor
    Task<List<RealmMajor>> GetAllMajorsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateMajorAsync(RealmMajorCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateMajorAsync(RealmMajorUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteMajorAsync(uint id, CancellationToken ct = default);

    // 6. RealmPathBranch
    Task<List<RealmPathBranch>> GetAllPathBranchesAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreatePathBranchAsync(RealmPathBranchCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdatePathBranchAsync(RealmPathBranchUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeletePathBranchAsync(uint id, CancellationToken ct = default);

    // 7. RealmStepAscension
    Task<List<RealmStepAscension>> GetAllStepAscensionsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateStepAscensionAsync(RealmStepAscensionCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateStepAscensionAsync(RealmStepAscensionUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteStepAscensionAsync(uint id, CancellationToken ct = default);

    // 8. RealmAscensionMajor
    Task<List<RealmAscensionMajor>> GetAllAscensionMajorsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateAscensionMajorAsync(RealmAscensionMajorCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateAscensionMajorAsync(RealmAscensionMajorUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteAscensionMajorAsync(uint id, CancellationToken ct = default);

    // 9. RealmBranchStep
    Task<List<RealmBranchStep>> GetAllBranchStepsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> CreateBranchStepAsync(RealmBranchStepCreateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> UpdateBranchStepAsync(RealmBranchStepUpdateDTO dto, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<bool>> DeleteBranchStepAsync(uint id, CancellationToken ct = default);
}
