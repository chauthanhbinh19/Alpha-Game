using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardMonstersService : ICardMonstersService
{
    private readonly ICardMonstersRepository _cardMonstersRepository;

    public CardMonstersService(ICardMonstersRepository cardMonstersRepository)
    {
        _cardMonstersRepository = cardMonstersRepository;
    }

    public static ICardMonstersService Create() => ServiceContainer.GetService<ICardMonstersService>();

    public async Task<List<string>> GetUniqueCardMonstersTypesAsync()
    {
        return await _cardMonstersRepository.GetUniqueCardMonstersTypesAsync();
    }

    public async Task<List<CardMonsters>> GetCardMonstersAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardMonsters> list = await _cardMonstersRepository.GetCardMonstersAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardMonsters>> GetCardMonstersSimpleAsync()
    {
        return await _cardMonstersRepository.GetCardMonstersSimpleAsync();
    }

    public async Task<int> GetCardMonstersCountAsync(string search, string type, string rare)
    {
        return await _cardMonstersRepository.GetCardMonstersCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardMonsterAsync(CardMonsterCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardMonsters entity = CardMonsterMapperHelper.ToEntity(dto);

        var result = await _cardMonstersRepository.InsertCardMonsterAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardMonsterAsync(CardMonsterUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardMonsters cardMonster = await _cardMonstersRepository.GetCardMonsterByIdAsync(dto.Id);
        CardMonsters entity = CardMonsterMapperHelper.UpdateEntity(cardMonster, dto);

        var result = await _cardMonstersRepository.UpdateCardMonsterAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardMonsterDeletedOrInactiveAsync(string id)
    {
        return _cardMonstersRepository.IsCardMonsterDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardMonsters>> GetCardMonstersRandomAsync(string type, int pageSize)
    {
        return await _cardMonstersRepository.GetCardMonstersRandomAsync(type, pageSize);
    }

    public async Task<List<CardMonsters>> GetAllCardMonstersAsync(string type)
    {
        return await _cardMonstersRepository.GetAllCardMonstersAsync(type);
    }

    public async Task<CardMonsters> GetCardMonsterByIdAsync(string Id)
    {
        return await _cardMonstersRepository.GetCardMonsterByIdAsync(Id);
    }

    public async Task<List<CardMonsters>> GetCardMonstersWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardMonsters> list = await _cardMonstersRepository.GetCardMonstersWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardMonstersWithPriceCountAsync(string type)
    {
        return await _cardMonstersRepository.GetCardMonstersWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardMonstersIdAsync()
    {
        return await _cardMonstersRepository.GetUniqueCardMonstersIdAsync();
    }

    public async Task<List<CardMonsters>> GetCardMonstersWithoutLimitAsync()
    {
        return await _cardMonstersRepository.GetCardMonstersWithoutLimitAsync();
    }
}
