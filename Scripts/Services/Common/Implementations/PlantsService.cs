using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PlantsService : IPlantsService
{
    private readonly IPlantsRepository _plantsRepository;

    public PlantsService(IPlantsRepository PlantsRepository)
    {
        _plantsRepository = PlantsRepository;
    }

    public static IPlantsService Create() => ServiceContainer.GetService<IPlantsService>();

    public async Task<List<Plants>> GetPlantsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Plants> list = await _plantsRepository.GetPlantsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Plants>> GetPlantsSimpleAsync()
    {
        return await _plantsRepository.GetPlantsSimpleAsync();
    }

    public async Task<int> GetPlantsCountAsync(string search, string rare)
    {
        return await _plantsRepository.GetPlantsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertPlantAsync(PlantCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Plants entity = PlantMapperHelper.ToEntity(dto);

        var result = await _plantsRepository.InsertPlantAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePlantAsync(PlantUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Plants plant = await _plantsRepository.GetPlantByIdAsync(dto.Id);
        Plants entity = PlantMapperHelper.UpdateEntity(plant, dto);

        var result = await _plantsRepository.UpdatePlantAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsPlantDeletedOrInactiveAsync(string id)
    {
        return _plantsRepository.IsPlantDeletedOrInactiveAsync(id);
    }

    public async Task<List<Plants>> GetPlantsWithPriceAsync(int pageSize, int offset)
    {
        List<Plants> list = await _plantsRepository.GetPlantsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetPlantsWithPriceCountAsync()
    {
        return await _plantsRepository.GetPlantsWithPriceCountAsync();
    }

    public async Task<Plants> GetPlantByIdAsync(string Id)
    {
        return await _plantsRepository.GetPlantByIdAsync(Id);
    }

    public async Task<Plants> SumPowerPlantsPercentAsync(string userId)
    {
        return await _plantsRepository.SumPowerPlantsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniquePlantsIdAsync()
    {
        return await _plantsRepository.GetUniquePlantsIdAsync();
    }

    public async Task<List<Plants>> GetPlantsWithoutLimitAsync()
    {
        return await _plantsRepository.GetPlantsWithoutLimitAsync();
    }
}
