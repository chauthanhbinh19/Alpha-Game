using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IRealmsRepository
{
    // 1. realm_paths
    Task<List<RealmPath>> GetAllPathsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmPath>> InsertPathAsync(RealmPath model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmPath>> UpdatePathAsync(RealmPath model, CancellationToken ct = default);
    Task<int> DeletePathAsync(uint id, CancellationToken ct = default);

    // 2. realm_branches
    Task<List<RealmBranch>> GetAllBranchesAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmBranch>> InsertBranchAsync(RealmBranch model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmBranch>> UpdateBranchAsync(RealmBranch model, CancellationToken ct = default);
    Task<int> DeleteBranchAsync(uint id, CancellationToken ct = default);

    // 3. realm_steps
    Task<List<RealmStep>> GetAllStepsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmStep>> InsertStepAsync(RealmStep model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmStep>> UpdateStepAsync(RealmStep model, CancellationToken ct = default);
    Task<int> DeleteStepAsync(uint id, CancellationToken ct = default);

    // 4. realm_ascensions
    Task<List<RealmAscension>> GetAllAscensionsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmAscension>> InsertAscensionAsync(RealmAscension model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmAscension>> UpdateAscensionAsync(RealmAscension model, CancellationToken ct = default);
    Task<int> DeleteAscensionAsync(uint id, CancellationToken ct = default);

    // 5. realm_majors
    Task<List<RealmMajor>> GetAllMajorsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmMajor>> InsertMajorAsync(RealmMajor model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmMajor>> UpdateMajorAsync(RealmMajor model, CancellationToken ct = default);
    Task<int> DeleteMajorAsync(uint id, CancellationToken ct = default);

    // 6. realm_path_branch
    Task<List<RealmPathBranch>> GetAllPathBranchesAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmPathBranch>> InsertPathBranchAsync(RealmPathBranch model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmPathBranch>> UpdatePathBranchAsync(RealmPathBranch model, CancellationToken ct = default);
    Task<int> DeletePathBranchAsync(uint id, CancellationToken ct = default);

    // 7. realm_step_ascension
    Task<List<RealmStepAscension>> GetAllStepAscensionsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmStepAscension>> InsertStepAscensionAsync(RealmStepAscension model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmStepAscension>> UpdateStepAscensionAsync(RealmStepAscension model, CancellationToken ct = default);
    Task<int> DeleteStepAscensionAsync(uint id, CancellationToken ct = default);

    // 8. realm_ascension_major
    Task<List<RealmAscensionMajor>> GetAllAscensionMajorsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmAscensionMajor>> InsertAscensionMajorAsync(RealmAscensionMajor model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmAscensionMajor>> UpdateAscensionMajorAsync(RealmAscensionMajor model, CancellationToken ct = default);
    Task<int> DeleteAscensionMajorAsync(uint id, CancellationToken ct = default);

    // 9. realm_branch_step
    Task<List<RealmBranchStep>> GetAllBranchStepsAsync(CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmBranchStep>> InsertBranchStepAsync(RealmBranchStep model, CancellationToken ct = default);
    Task<DatabaseResponseResultDTO<RealmBranchStep>> UpdateBranchStepAsync(RealmBranchStep model, CancellationToken ct = default);
    Task<int> DeleteBranchStepAsync(uint id, CancellationToken ct = default);
}
