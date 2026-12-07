using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AlchemiesService : IAlchemiesService
{
    private readonly IAlchemiesRepository _alchemiesRepository;

    public AlchemiesService(IAlchemiesRepository alchemiesRepository)
    {
        _alchemiesRepository = alchemiesRepository;
    }

    public static IAlchemiesService Create() => ServiceContainer.GetService<IAlchemiesService>();

    public async Task<List<string>> GetUniqueAlchemiesTypesAsync()
    {
        return await _alchemiesRepository.GetUniqueAlchemiesTypesAsync();
    }

    public async Task<List<Alchemies>> GetAlchemiesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Alchemies> list = await _alchemiesRepository.GetAlchemiesAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Alchemies>> GetAlchemiesSimpleAsync()
    {
        return await _alchemiesRepository.GetAlchemiesSimpleAsync();
    }

    public async Task<int> GetAlchemiesCountAsync(string search, string type, string rare)
    {
        return await _alchemiesRepository.GetAlchemiesCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertAlchemyAsync(AlchemyCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Alchemies entity = AlchemyMapperHelper.ToEntity(dto);

        var result = await _alchemiesRepository.InsertAlchemyAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAlchemyAsync(AlchemyUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Alchemies alchemy = await _alchemiesRepository.GetAlchemyByIdAsync(dto.Id);
        Alchemies entity = AlchemyMapperHelper.UpdateEntity(alchemy, dto);

        var result = await _alchemiesRepository.UpdateAlchemyAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsAlchemyDeletedOrInactiveAsync(string id)
    {
        return _alchemiesRepository.IsAlchemyDeletedOrInactiveAsync(id);
    }

    public async Task<List<Alchemies>> GetAlchemiesWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Alchemies> list = await _alchemiesRepository.GetAlchemiesWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetAlchemiesWithPriceCountAsync(string type)
    {
        return await _alchemiesRepository.GetAlchemiesWithPriceCountAsync(type);
    }

    public async Task<Alchemies> GetAlchemyByIdAsync(string Id)
    {
        return await _alchemiesRepository.GetAlchemyByIdAsync(Id);
    }

    public async Task<Alchemies> SumPowerAlchemiesPercentAsync(string userId)
    {
        return await _alchemiesRepository.SumPowerAlchemiesPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueAlchemiesIdAsync()
    {
        return await _alchemiesRepository.GetUniqueAlchemiesIdAsync();
    }

    public async Task<List<Alchemies>> GetAlchemiesWithoutLimitAsync()
    {
        return await _alchemiesRepository.GetAlchemiesWithoutLimitAsync();
    }
}