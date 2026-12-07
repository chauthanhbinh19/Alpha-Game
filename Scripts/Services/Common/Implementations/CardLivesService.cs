using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardLivesService : ICardLivesService
{
    private readonly ICardLivesRepository _cardLivesRepository;

    public CardLivesService(ICardLivesRepository cardLivesRepository)
    {
        _cardLivesRepository = cardLivesRepository;
    }

    public static ICardLivesService Create() => ServiceContainer.GetService<ICardLivesService>();

    public async Task<List<string>> GetUniqueCardLivesTypesAsync()
    {
        return await _cardLivesRepository.GetUniqueCardLivesTypesAsync();
    }

    public async Task<List<CardLives>> GetCardLivesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardLives> list = await _cardLivesRepository.GetCardLivesAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardLives>> GetCardLivesSimpleAsync()
    {
        return await _cardLivesRepository.GetCardLivesSimpleAsync();
    }

    public async Task<int> GetCardLivesCountAsync(string search, string type, string rare)
    {
        return await _cardLivesRepository.GetCardLivesCountAsync(search, type, rare);
    }

    public Task<bool> IsCardLifeDeletedOrInactiveAsync(string id)
    {
        return _cardLivesRepository.IsCardLifeDeletedOrInactiveAsync(id);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardLifeAsync(CardLifeCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardLives entity = CardLifeMapperHelper.ToEntity(dto);

        var result = await _cardLivesRepository.InsertCardLifeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardLifeAsync(CardLifeUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardLives cardLife = await _cardLivesRepository.GetCardLifeByIdAsync(dto.Id);
        CardLives entity = CardLifeMapperHelper.UpdateEntity(cardLife, dto);

        var result = await _cardLivesRepository.UpdateCardLifeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<List<CardLives>> GetCardLivesWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardLives> list = await _cardLivesRepository.GetCardLivesWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardLivesWithPriceCountAsync(string type)
    {
        return await _cardLivesRepository.GetCardLivesWithPriceCountAsync(type);
    }

    public async Task<CardLives> GetCardLifeByIdAsync(string Id)
    {
        return await _cardLivesRepository.GetCardLifeByIdAsync(Id);
    }

    public async Task<CardLives> SumPowerCardLivesPercentAsync(string userId)
    {
        return await _cardLivesRepository.SumPowerCardLivesPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueCardLivesIdAsync()
    {
        return await _cardLivesRepository.GetUniqueCardLivesIdAsync();
    }

    public async Task<List<CardLives>> GetCardLivesWithoutLimitAsync()
    {
        return await _cardLivesRepository.GetCardLivesWithoutLimitAsync();
    }
}