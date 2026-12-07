using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardGeneralsService : ICardGeneralsService
{
    private readonly ICardGeneralsRepository _cardGeneralsRepository;

    public CardGeneralsService(ICardGeneralsRepository cardGeneralsRepository)
    {
        _cardGeneralsRepository = cardGeneralsRepository;
    }

    public static ICardGeneralsService Create() => ServiceContainer.GetService<ICardGeneralsService>();

    public async Task<List<string>> GetUniqueCardGeneralsTypesAsync()
    {
        return await _cardGeneralsRepository.GetUniqueCardGeneralsTypesAsync();
    }

    public async Task<List<CardGenerals>> GetCardGeneralsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardGenerals> list = await _cardGeneralsRepository.GetCardGeneralsAsync(search, rare, type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardGenerals>> GetCardGeneralsSimpleAsync()
    {
        return await _cardGeneralsRepository.GetCardGeneralsSimpleAsync();
    }

    public async Task<int> GetCardGeneralsCountAsync(string search, string type, string rare)
    {
        return await _cardGeneralsRepository.GetCardGeneralsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardGeneralAsync(CardGeneralCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardGenerals entity = CardGeneralMapperHelper.ToEntity(dto);

        var result = await _cardGeneralsRepository.InsertCardGeneralAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardGeneralAsync(CardGeneralUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardGenerals cardGeneral = await _cardGeneralsRepository.GetCardGeneralByIdAsync(dto.Id);
        CardGenerals entity = CardGeneralMapperHelper.UpdateEntity(cardGeneral, dto);

        var result = await _cardGeneralsRepository.UpdateCardGeneralAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardGeneralDeletedOrInactiveAsync(string id)
    {
        return _cardGeneralsRepository.IsCardGeneralDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardGenerals>> GetCardGeneralsRandomAsync(string type, int pageSize)
    {
        return await _cardGeneralsRepository.GetCardGeneralsRandomAsync(type, pageSize);
    }

    public async Task<List<CardGenerals>> GetAllCardGeneralsAsync(string type)
    {
        return await _cardGeneralsRepository.GetAllCardGeneralsAsync(type);
    }

    public async Task<CardGenerals> GetCardGeneralByIdAsync(string Id)
    {
        return await _cardGeneralsRepository.GetCardGeneralByIdAsync(Id);
    }

    public async Task<List<CardGenerals>> GetCardGeneralsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardGenerals> list = await _cardGeneralsRepository.GetCardGeneralsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardGeneralsWithPriceCountAsync(string type)
    {
        return await _cardGeneralsRepository.GetCardGeneralsWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardGeneralsIdAsync()
    {
        return await _cardGeneralsRepository.GetUniqueCardGeneralsIdAsync();
    }

    public async Task<List<CardGenerals>> GetCardGeneralsWithoutLimitAsync()
    {
        return await _cardGeneralsRepository.GetCardGeneralsWithoutLimitAsync();
    }
}