using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardColonelsService : ICardColonelsService
{
    private readonly ICardColonelsRepository _cardColonelsRepository;

    public CardColonelsService(ICardColonelsRepository cardColonelsRepository)
    {
        _cardColonelsRepository = cardColonelsRepository;
    }

    public static ICardColonelsService Create() => ServiceContainer.GetService<ICardColonelsService>();

    public async Task<List<string>> GetUniqueCardColonelsTypesAsync()
    {
        return await _cardColonelsRepository.GetUniqueCardColonelsTypesAsync();
    }

    public async Task<List<CardColonels>> GetCardColonelsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardColonels> list = await _cardColonelsRepository.GetCardColonelsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardColonels>> GetCardColonelsSimpleAsync()
    {
        return await _cardColonelsRepository.GetCardColonelsSimpleAsync();
    }

    public async Task<int> GetCardColonelsCountAsync(string search, string type, string rare)
    {
        return await _cardColonelsRepository.GetCardColonelsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardColonelAsync(CardColonelCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardColonels entity = CardColonelMapperHelper.ToEntity(dto);

        var result = await _cardColonelsRepository.InsertCardColonelAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardColonelAsync(CardColonelUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardColonels cardColonel = await _cardColonelsRepository.GetCardColonelByIdAsync(dto.Id);
        CardColonels entity = CardColonelMapperHelper.UpdateEntity(cardColonel, dto);

        var result = await _cardColonelsRepository.UpdateCardColonelAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardColonelDeletedOrInactiveAsync(string id)
    {
        return _cardColonelsRepository.IsCardColonelDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardColonels>> GetCardColonelsRandomAsync(string type, int pageSize)
    {
        return await _cardColonelsRepository.GetCardColonelsRandomAsync(type, pageSize);
    }

    public async Task<List<CardColonels>> GetAllCardColonelsAsync(string type)
    {
        return await _cardColonelsRepository.GetAllCardColonelsAsync(type);
    }

    public async Task<CardColonels> GetCardColonelByIdAsync(string Id)
    {
        return await _cardColonelsRepository.GetCardColonelByIdAsync(Id);
    }

    public async Task<List<CardColonels>> GetCardColonelsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardColonels> list = await _cardColonelsRepository.GetCardColonelsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardColonelsWithPriceCountAsync(string type)
    {
        return await _cardColonelsRepository.GetCardColonelsWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardColonelsIdAsync()
    {
        return await _cardColonelsRepository.GetUniqueCardColonelsIdAsync();
    }

    public async Task<List<CardColonels>> GetCardColonelsWithoutLimitAsync()
    {
        return await _cardColonelsRepository.GetCardColonelsWithoutLimitAsync();
    }
}