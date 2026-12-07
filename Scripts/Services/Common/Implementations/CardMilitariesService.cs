using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardMilitariesService : ICardMilitariesService
{
    private readonly ICardMilitariesRepository _cardMilitariesRepository;

    public CardMilitariesService(ICardMilitariesRepository cardMilitariesRepository)
    {
        _cardMilitariesRepository = cardMilitariesRepository;
    }

    public static ICardMilitariesService Create() => ServiceContainer.GetService<ICardMilitariesService>();

    public async Task<List<string>> GetUniqueCardMilitariesTypesAsync()
    {
        return await _cardMilitariesRepository.GetUniqueCardMilitariesTypesAsync();
    }

    public async Task<List<CardMilitaries>> GetCardMilitariesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardMilitaries> list = await _cardMilitariesRepository.GetCardMilitariesAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardMilitaries>> GetCardMilitariesSimpleAsync()
    {
        return await _cardMilitariesRepository.GetCardMilitariesSimpleAsync();
    }

    public async Task<int> GetCardMilitariesCountAsync(string search, string type, string rare)
    {
        return await _cardMilitariesRepository.GetCardMilitariesCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardMilitaryAsync(CardMilitaryCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardMilitaries entity = CardMilitaryMapperHelper.ToEntity(dto);

        var result = await _cardMilitariesRepository.InsertCardMilitaryAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardMilitaryAsync(CardMilitaryUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardMilitaries cardMilitary = await _cardMilitariesRepository.GetCardMilitaryByIdAsync(dto.Id);
        CardMilitaries entity = CardMilitaryMapperHelper.UpdateEntity(cardMilitary, dto);

        var result = await _cardMilitariesRepository.UpdateCardMilitaryAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardMilitaryDeletedOrInactiveAsync(string id)
    {
        return _cardMilitariesRepository.IsCardMilitaryDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardMilitaries>> GetCardMilitariesRandomAsync(string type, int pageSize)
    {
        return await _cardMilitariesRepository.GetCardMilitariesRandomAsync(type, pageSize);
    }

    public async Task<List<CardMilitaries>> GetAllCardMilitariesAsync(string type)
    {
        return await _cardMilitariesRepository.GetAllCardMilitariesAsync(type);
    }

    public async Task<CardMilitaries> GetCardMilitaryByIdAsync(string Id)
    {
        return await _cardMilitariesRepository.GetCardMilitaryByIdAsync(Id);
    }

    public async Task<List<CardMilitaries>> GetCardMilitariesWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardMilitaries> list = await _cardMilitariesRepository.GetCardMilitariesWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardMilitariesWithPriceCountAsync(string type)
    {
        return await _cardMilitariesRepository.GetCardMilitariesWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardMilitariesIdAsync()
    {
        return await _cardMilitariesRepository.GetUniqueCardMilitariesIdAsync();
    }

    public async Task<List<CardMilitaries>> GetCardMilitariesWithoutLimitAsync()
    {
        return await _cardMilitariesRepository.GetCardMilitariesWithoutLimitAsync();
    }
}