using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BuildingsService : IBuildingsService
{
    private readonly IBuildingsRepository _buildingsRepository;

    public BuildingsService(IBuildingsRepository buildingsRepository)
    {
        _buildingsRepository = buildingsRepository;
    }

    public static IBuildingsService Create() => ServiceContainer.GetService<IBuildingsService>();

    public async Task<List<string>> GetUniqueBuildingsTypesAsync()
    {
        return await _buildingsRepository.GetUniqueBuildingsTypesAsync();
    }

    public async Task<List<Buildings>> GetBuildingsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Buildings> list = await _buildingsRepository.GetBuildingsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Buildings>> GetBuildingsSimpleAsync()
    {
        return await _buildingsRepository.GetBuildingsSimpleAsync();
    }

    public async Task<int> GetBuildingsCountAsync(string search, string type, string rare)
    {
        return await _buildingsRepository.GetBuildingsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertBuildingAsync(BuildingCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Buildings entity = BuildingMapperHelper.ToEntity(dto);

        var result = await _buildingsRepository.InsertBuildingAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBuildingAsync(BuildingUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Buildings building = await _buildingsRepository.GetBuildingByIdAsync(dto.Id);
        Buildings entity = BuildingMapperHelper.UpdateEntity(building, dto);

        var result = await _buildingsRepository.UpdateBuildingAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsBuildingDeletedOrInactiveAsync(string id)
    {
        return _buildingsRepository.IsBuildingDeletedOrInactiveAsync(id);
    }

    public async Task<List<Buildings>> GetBuildingsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Buildings> list = await _buildingsRepository.GetBuildingsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetBuildingsWithPriceCountAsync(string type)
    {
        return await _buildingsRepository.GetBuildingsWithPriceCountAsync(type);
    }

    public async Task<Buildings> GetBuildingByIdAsync(string Id)
    {
        return await _buildingsRepository.GetBuildingByIdAsync(Id);
    }

    public async Task<Buildings> SumPowerBuildingsPercentAsync(string userId)
    {
        return await _buildingsRepository.SumPowerBuildingsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueBuildingsIdAsync()
    {
        return await _buildingsRepository.GetUniqueBuildingsIdAsync();
    }

    public async Task<List<Buildings>> GetBuildingsWithoutLimitAsync()
    {
        return await _buildingsRepository.GetBuildingsWithoutLimitAsync();
    }
}
