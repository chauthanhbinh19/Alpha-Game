using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CardAdmiralsService : ICardAdmiralsService
{
    private readonly ICardAdmiralsRepository _cardAdmiralsRepository;

    public CardAdmiralsService(ICardAdmiralsRepository cardAdmiralsRepository)
    {
        _cardAdmiralsRepository = cardAdmiralsRepository;
    }

    public static ICardAdmiralsService Create() => ServiceContainer.GetService<ICardAdmiralsService>();

    public async Task<List<string>> GetUniqueCardAdmiralsTypesAsync()
    {
        return await _cardAdmiralsRepository.GetUniqueCardAdmiralsTypesAsync();
    }

    public async Task<List<CardAdmirals>> GetCardAdmiralsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardAdmirals> list = await _cardAdmiralsRepository.GetCardAdmiralsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardAdmirals>> GetCardAdmiralsSimpleAsync()
    {
        return await _cardAdmiralsRepository.GetCardAdmiralsSimpleAsync();
    }

    public async Task<int> GetCardAdmiralsCountAsync(string search, string type, string rare)
    {
        return await _cardAdmiralsRepository.GetCardAdmiralsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardAdmiralAsync(CardAdmiralCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardAdmirals entity = CardAdmiralMapperHelper.ToEntity(dto);

        var result = await _cardAdmiralsRepository.InsertCardAdmiralAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardAdmiralAsync(CardAdmiralUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardAdmirals cardAdmiral = await _cardAdmiralsRepository.GetCardAdmiralByIdAsync(dto.Id);
        CardAdmirals entity = CardAdmiralMapperHelper.UpdateEntity(cardAdmiral, dto);

        var result = await _cardAdmiralsRepository.UpdateCardAdmiralAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardAdmiralDeletedOrInactiveAsync(string id)
    {
        return _cardAdmiralsRepository.IsCardAdmiralDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardAdmirals>> GetCardAdmiralsRandomAsync(string type, int pageSize)
    {
        return await _cardAdmiralsRepository.GetCardAdmiralsRandomAsync(type, pageSize);
    }

    public async Task<List<CardAdmirals>> GetAllCardAdmiralsAsync(string type)
    {
        return await _cardAdmiralsRepository.GetAllCardAdmiralsAsync(type);
    }

    public async Task<CardAdmirals> GetCardAdmiralByIdAsync(string Id)
    {
        return await _cardAdmiralsRepository.GetCardAdmiralByIdAsync(Id);
    }

    public async Task<List<CardAdmirals>> GetCardAdmiralsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardAdmirals> list = await _cardAdmiralsRepository.GetCardAdmiralsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardAdmiralsWithPriceCountAsync(string type)
    {
        return await _cardAdmiralsRepository.GetCardAdmiralsWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardAdmiralsIdAsync()
    {
        return await _cardAdmiralsRepository.GetUniqueCardAdmiralsIdAsync();
    }

    public async Task<List<CardAdmirals>> GetCardAdmiralsWithoutLimitAsync()
    {
        return await _cardAdmiralsRepository.GetCardAdmiralsWithoutLimitAsync();
    }
}