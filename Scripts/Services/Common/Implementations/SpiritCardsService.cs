using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SpiritCardsService : ISpiritCardsService
{
    private readonly ISpiritCardsRepository _spiritCardsRepository;

    public SpiritCardsService(ISpiritCardsRepository spiritCardsRepository)
    {
        _spiritCardsRepository = spiritCardsRepository;
    }

    public static ISpiritCardsService Create() => ServiceContainer.GetService<ISpiritCardsService>();

    public async Task<List<string>> GetUniqueSpiritCardsTypesAsync()
    {
        return await _spiritCardsRepository.GetUniqueSpiritCardsTypesAsync();
    }

    public async Task<List<SpiritCards>> GetSpiritCardsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<SpiritCards> list = await _spiritCardsRepository.GetSpiritCardsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<SpiritCards>> GetSpiritCardsSimpleAsync()
    {
        return await _spiritCardsRepository.GetSpiritCardsSimpleAsync();
    }

    public async Task<int> GetSpiritCardsCountAsync(string search, string type, string rare)
    {
        return await _spiritCardsRepository.GetSpiritCardsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertSpiritCardAsync(SpiritCardCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SpiritCards entity = SpiritCardMapperHelper.ToEntity(dto);

        var result = await _spiritCardsRepository.InsertSpiritCardAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateSpiritCardAsync(SpiritCardUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SpiritCards spiritCard = await _spiritCardsRepository.GetSpiritCardByIdAsync(dto.Id);
        SpiritCards entity = SpiritCardMapperHelper.UpdateEntity(spiritCard, dto);

        var result = await _spiritCardsRepository.UpdateSpiritCardAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsSpiritCardDeletedOrInactiveAsync(string id)
    {
        return _spiritCardsRepository.IsSpiritCardDeletedOrInactiveAsync(id);
    }

    public async Task<List<SpiritCards>> GetSpiritCardsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<SpiritCards> list = await _spiritCardsRepository.GetSpiritCardsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetSpiritCardsWithPriceCountAsync(string type)
    {
        return await _spiritCardsRepository.GetSpiritCardsWithPriceCountAsync(type);
    }

    public async Task<SpiritCards> GetSpiritCardByIdAsync(string Id)
    {
        return await _spiritCardsRepository.GetSpiritCardByIdAsync(Id);
    }

    public async Task<SpiritCards> SumPowerSpiritCardsPercentAsync(string userId)
    {
        return await _spiritCardsRepository.SumPowerSpiritCardsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueSpiritCardsIdAsync()
    {
        return await _spiritCardsRepository.GetUniqueSpiritCardsIdAsync();
    }

    public async Task<List<SpiritCards>> GetSpiritCardsWithoutLimitAsync()
    {
        return await _spiritCardsRepository.GetSpiritCardsWithoutLimitAsync();
    }
}
