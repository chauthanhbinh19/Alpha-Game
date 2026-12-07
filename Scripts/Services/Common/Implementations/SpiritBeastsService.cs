using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SpiritBeastsService : ISpiritBeastsService
{
    private readonly ISpiritBeastsRepository _spiritBeastsRepository;

    public SpiritBeastsService(ISpiritBeastsRepository spiritBeastsRepository)
    {
        _spiritBeastsRepository = spiritBeastsRepository;
    }

    public static ISpiritBeastsService Create() => ServiceContainer.GetService<ISpiritBeastsService>();

    public async Task<List<SpiritBeasts>> GetSpiritBeastsAsync(string search, string rare, int pageSize, int offset)
    {
        List<SpiritBeasts> list = await _spiritBeastsRepository.GetSpiritBeastsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<SpiritBeasts>> GetSpiritBeastsSimpleAsync()
    {
        return await _spiritBeastsRepository.GetSpiritBeastsSimpleAsync();
    }

    public async Task<int> GetSpiritBeastsCountAsync(string search, string rare)
    {
        return await _spiritBeastsRepository.GetSpiritBeastCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastAsync(SpiritBeastCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SpiritBeasts entity = SpiritBeastMapperHelper.ToEntity(dto);

        var result = await _spiritBeastsRepository.InsertSpiritBeastAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastAsync(SpiritBeastUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SpiritBeasts spiritBeast = await _spiritBeastsRepository.GetSpiritBeastByIdAsync(dto.Id);
        SpiritBeasts entity = SpiritBeastMapperHelper.UpdateEntity(spiritBeast, dto);

        var result = await _spiritBeastsRepository.UpdateSpiritBeastAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsSpiritBeastDeletedOrInactiveAsync(string id)
    {
        return _spiritBeastsRepository.IsSpiritBeastDeletedOrInactiveAsync(id);
    }

    public async Task<List<SpiritBeasts>> GetSpiritBeastsWithPriceAsync(int pageSize, int offset)
    {
        List<SpiritBeasts> list = await _spiritBeastsRepository.GetSpiritBeastsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetSpiritBeastsWithPriceCountAsync()
    {
        return await _spiritBeastsRepository.GetSpiritBeastsWithPriceCountAsync();
    }

    public async Task<SpiritBeasts> GetSpiritBeastByIdAsync(string Id)
    {
        return await _spiritBeastsRepository.GetSpiritBeastByIdAsync(Id);
    }

    public async Task<SpiritBeasts> SumPowerSpiritBeastsPercentAsync(string userId)
    {
        return await _spiritBeastsRepository.SumPowerSpiritBeastsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueSpiritBeastsIdAsync()
    {
        return await _spiritBeastsRepository.GetUniqueSpiritBeastsIdAsync();
    }

    public async Task<List<SpiritBeasts>> GetSpiritBeastsWithoutLimitAsync()
    {
        return await _spiritBeastsRepository.GetSpiritBeastsWithoutLimitAsync();
    }
}
