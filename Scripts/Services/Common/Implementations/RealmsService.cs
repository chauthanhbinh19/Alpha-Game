using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class RealmsService : IRealmsService
{
    private readonly IRealmsRepository _realmRepository;

    public RealmsService(IRealmsRepository realmRepository)
    {
        _realmRepository = realmRepository;
    }

    // =========================================================
    // 1. REALM PATH
    // =========================================================
    public async Task<List<RealmPath>> GetAllPathsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllPathsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreatePathAsync(RealmPathCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmPath entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertPathAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePathAsync(RealmPathUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllPathsAsync(ct);
        RealmPath current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_paths.");
        }

        RealmPath entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdatePathAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeletePathAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeletePathAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_paths để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 2. REALM BRANCH
    // =========================================================
    public async Task<List<RealmBranch>> GetAllBranchesAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllBranchesAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateBranchAsync(RealmBranchCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmBranch entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertBranchAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBranchAsync(RealmBranchUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllBranchesAsync(ct);
        RealmBranch current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_branches.");
        }

        RealmBranch entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateBranchAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteBranchAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteBranchAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_branches để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 3. REALM STEP
    // =========================================================
    public async Task<List<RealmStep>> GetAllStepsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllStepsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateStepAsync(RealmStepCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmStep entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertStepAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStepAsync(RealmStepUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllStepsAsync(ct);
        RealmStep current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_steps.");
        }

        RealmStep entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateStepAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteStepAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteStepAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_steps để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 4. REALM ASCENSION
    // =========================================================
    public async Task<List<RealmAscension>> GetAllAscensionsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllAscensionsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateAscensionAsync(RealmAscensionCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmAscension entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertAscensionAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAscensionAsync(RealmAscensionUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllAscensionsAsync(ct);
        RealmAscension current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_ascensions.");
        }

        RealmAscension entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateAscensionAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteAscensionAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteAscensionAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_ascensions để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 5. REALM MAJOR
    // =========================================================
    public async Task<List<RealmMajor>> GetAllMajorsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllMajorsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateMajorAsync(RealmMajorCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmMajor entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertMajorAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateMajorAsync(RealmMajorUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllMajorsAsync(ct);
        RealmMajor current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_majors.");
        }

        RealmMajor entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateMajorAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteMajorAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteMajorAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_majors để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 6. REALM PATH BRANCH
    // =========================================================
    public async Task<List<RealmPathBranch>> GetAllPathBranchesAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllPathBranchesAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreatePathBranchAsync(RealmPathBranchCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmPathBranch entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertPathBranchAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePathBranchAsync(RealmPathBranchUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllPathBranchesAsync(ct);
        RealmPathBranch current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_path_branch.");
        }

        RealmPathBranch entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdatePathBranchAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeletePathBranchAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeletePathBranchAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_path_branch để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 7. REALM STEP ASCENSION
    // =========================================================
    public async Task<List<RealmStepAscension>> GetAllStepAscensionsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllStepAscensionsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateStepAscensionAsync(RealmStepAscensionCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmStepAscension entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertStepAscensionAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStepAscensionAsync(RealmStepAscensionUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllStepAscensionsAsync(ct);
        RealmStepAscension current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_step_ascension.");
        }

        RealmStepAscension entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateStepAscensionAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteStepAscensionAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteStepAscensionAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_step_ascension để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 8. REALM ASCENSION MAJOR
    // =========================================================
    public async Task<List<RealmAscensionMajor>> GetAllAscensionMajorsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllAscensionMajorsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateAscensionMajorAsync(RealmAscensionMajorCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmAscensionMajor entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertAscensionMajorAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAscensionMajorAsync(RealmAscensionMajorUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllAscensionMajorsAsync(ct);
        RealmAscensionMajor current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_ascension_major.");
        }

        RealmAscensionMajor entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateAscensionMajorAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteAscensionMajorAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteAscensionMajorAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_ascension_major để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }

    // =========================================================
    // 9. REALM BRANCH STEP
    // =========================================================
    public async Task<List<RealmBranchStep>> GetAllBranchStepsAsync(CancellationToken ct = default)
        => await _realmRepository.GetAllBranchStepsAsync(ct);

    public async Task<DatabaseResponseResultDTO<bool>> CreateBranchStepAsync(RealmBranchStepCreateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        RealmBranchStep entity = RealmMapperHelper.ToEntity(dto);
        var repoResult = await _realmRepository.InsertBranchStepAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Inserted(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBranchStepAsync(RealmBranchStepUpdateDTO dto, CancellationToken ct = default)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        var all = await _realmRepository.GetAllBranchStepsAsync(ct);
        RealmBranchStep current = all.FirstOrDefault(x => x.Id == dto.Id);
        if (current == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_branch_step.");
        }

        RealmBranchStep entity = RealmMapperHelper.UpdateEntity(current, dto);
        var repoResult = await _realmRepository.UpdateBranchStepAsync(entity, ct);

        return repoResult.IsSuccess
            ? DatabaseResponseResultDTO<bool>.Updated(true, repoResult.Message, repoResult.IsChangePower, repoResult.AffectedRows)
            : DatabaseResponseResultDTO<bool>.Failure(repoResult.Message, repoResult.IsChangePower, repoResult.ErrorCode);
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteBranchStepAsync(uint id, CancellationToken ct = default)
    {
        try
        {
            int affected = await _realmRepository.DeleteBranchStepAsync(id, ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Không tìm thấy bản ghi realm_branch_step để xóa.");
            }

            return DatabaseResponseResultDTO<bool>.Deleted(true, affectedRows: affected);
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
}
