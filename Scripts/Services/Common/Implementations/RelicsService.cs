using System;
using System.Collections.Generic;
using System.Threading.Tasks;
public class RelicsService : IRelicsService
{
    private readonly IRelicsRepository _relicsRepository;

    public RelicsService(IRelicsRepository relicsRepository)
    {
        _relicsRepository = relicsRepository;
    }

    public static IRelicsService Create() => ServiceContainer.GetService<IRelicsService>();

    public async Task<List<string>> GetUniqueRelicsTypesAsync()
    {
        return await _relicsRepository.GetUniqueRelicsTypesAsync();
    }

    public async Task<List<Relics>> GetRelicsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Relics> list = await _relicsRepository.GetRelicsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Relics>> GetRelicsSimpleAsync()
    {
        return await _relicsRepository.GetRelicsSimpleAsync();
    }

    public async Task<int> GetRelicsCountAsync(string search, string type, string rare)
    {
        return await _relicsRepository.GetRelicsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertRelicAsync(RelicCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Relics entity = RelicMapperHelper.ToEntity(dto);

        var result = await _relicsRepository.InsertRelicAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateRelicAsync(RelicUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Relics relic = await _relicsRepository.GetRelicByIdAsync(dto.Id);
        Relics entity = RelicMapperHelper.UpdateEntity(relic, dto);

        var result = await _relicsRepository.UpdateRelicAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsRelicDeletedOrInactiveAsync(string id)
    {
        return _relicsRepository.IsRelicDeletedOrInactiveAsync(id);
    }

    public async Task<List<Relics>> GetRelicsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Relics> list = await _relicsRepository.GetRelicsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetRelicsWithPriceCountAsync(string type)
    {
        return await _relicsRepository.GetRelicsWithPriceCountAsync(type);
    }

    public async Task<Relics> GetRelicByIdAsync(string Id)
    {
        return await _relicsRepository.GetRelicByIdAsync(Id);
    }

    public async Task<Relics> SumPowerRelicsPercentAsync(string userId)
    {
        return await _relicsRepository.SumPowerRelicsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueRelicsIdAsync()
    {
        return await _relicsRepository.GetUniqueRelicsIdAsync();
    }

    public async Task<List<Relics>> GetRelicsWithoutLimitAsync()
    {
        return await _relicsRepository.GetRelicsWithoutLimitAsync();
    }
}
