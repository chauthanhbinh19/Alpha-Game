using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardSpellsService : ICardSpellsService
{
    private readonly ICardSpellsRepository _cardSpellsRepository;

    public CardSpellsService(ICardSpellsRepository cardSpellsRepository)
    {
        _cardSpellsRepository = cardSpellsRepository;
    }

    public static ICardSpellsService Create() => ServiceContainer.GetService<ICardSpellsService>();

    public async Task<List<string>> GetUniqueCardSpellsTypesAsync()
    {
        return await _cardSpellsRepository.GetUniqueCardSpellsTypesAsync();
    }

    public async Task<List<CardSpells>> GetCardSpellsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardSpells> list = await _cardSpellsRepository.GetCardSpellsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardSpells>> GetCardSpellsSimpleAsync()
    {
        return await _cardSpellsRepository.GetCardSpellsSimpleAsync();
    }

    public async Task<int> GetCardSpellsCountAsync(string search, string type, string rare)
    {
        return await _cardSpellsRepository.GetCardSpellsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardSpellAsync(CardSpellCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardSpells entity = CardSpellMapperHelper.ToEntity(dto);

        var result = await _cardSpellsRepository.InsertCardSpellAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardSpellAsync(CardSpellUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardSpells cardSpell = await _cardSpellsRepository.GetCardSpellByIdAsync(dto.Id);
        CardSpells entity = CardSpellMapperHelper.UpdateEntity(cardSpell, dto);

        var result = await _cardSpellsRepository.UpdateCardSpellAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardSpellDeletedOrInactiveAsync(string id)
    {
        return _cardSpellsRepository.IsCardSpellDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardSpells>> GetCardSpellsRandomAsync(string type, int pageSize)
    {
        return await _cardSpellsRepository.GetCardSpellsRandomAsync(type, pageSize);
    }

    public async Task<List<CardSpells>> GetAllCardSpellsAsync(string type)
    {
        return await _cardSpellsRepository.GetAllCardSpellsAsync(type);
    }

    public async Task<CardSpells> GetCardSpellByIdAsync(string Id)
    {
        return await _cardSpellsRepository.GetCardSpellByIdAsync(Id);
    }

    public async Task<List<CardSpells>> GetCardSpellsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardSpells> list = await _cardSpellsRepository.GetCardSpellsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardSpellsWithPriceCountAsync(string type)
    {
        return await _cardSpellsRepository.GetCardSpellsWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardSpellsIdAsync()
    {
        return await _cardSpellsRepository.GetUniqueCardSpellsIdAsync();
    }

    public async Task<List<CardSpells>> GetCardSpellsWithoutLimitAsync()
    {
        return await _cardSpellsRepository.GetCardSpellsWithoutLimitAsync();
    }
}
