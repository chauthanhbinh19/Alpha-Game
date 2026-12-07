using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TechnologiesService : ITechnologiesService
{
    private readonly ITechnologiesRepository _technologiesRepository;

    public TechnologiesService(ITechnologiesRepository technologiesRepository)
    {
        _technologiesRepository = technologiesRepository;
    }

    public static ITechnologiesService Create() => ServiceContainer.GetService<ITechnologiesService>();

    public async Task<List<Technologies>> GetTechnologiesAsync(string search, string rare, int pageSize, int offset)
    {
        List<Technologies> list = await _technologiesRepository.GetTechnologiesAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Technologies>> GetTechnologiesSimpleAsync()
    {
        return await _technologiesRepository.GetTechnologiesSimpleAsync();
    }

    public async Task<int> GetTechnologiesCountAsync(string search, string rare)
    {
        return await _technologiesRepository.GetTechnologiesCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertTechnologyAsync(TechnologyCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Technologies entity = TechnologyMapperHelper.ToEntity(dto);

        var result = await _technologiesRepository.InsertTechnologyAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTechnologyAsync(TechnologyUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Technologies technology = await _technologiesRepository.GetTechnologyByIdAsync(dto.Id);
        Technologies entity = TechnologyMapperHelper.UpdateEntity(technology, dto);

        var result = await _technologiesRepository.UpdateTechnologyAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsTechnologyDeletedOrInactiveAsync(string id)
    {
        return _technologiesRepository.IsTechnologyDeletedOrInactiveAsync(id);
    }

    public async Task<List<Technologies>> GetTechnologiesWithPriceAsync(int pageSize, int offset)
    {
        List<Technologies> list = await _technologiesRepository.GetTechnologiesWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetTechnologiesWithPriceCountAsync()
    {
        return await _technologiesRepository.GetTechnologiesWithPriceCountAsync();
    }

    public async Task<Technologies> GetTechnologyByIdAsync(string Id)
    {
        return await _technologiesRepository.GetTechnologyByIdAsync(Id);
    }

    public async Task<Technologies> SumPowerTechnologiesPercentAsync(string userId)
    {
        return await _technologiesRepository.SumPowerTechnologiesPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueTechnologiesIdAsync()
    {
        return await _technologiesRepository.GetUniqueTechnologiesIdAsync();
    }

    public async Task<List<Technologies>> GetTechnologiesWithoutLimitAsync()
    {
        return await _technologiesRepository.GetTechnologiesWithoutLimitAsync();
    }
}
