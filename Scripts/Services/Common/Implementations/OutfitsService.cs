using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class OutfitsService : IOutfitsService
{
    private readonly IOutfitsRepository _outfitsRepository;

    public OutfitsService(IOutfitsRepository outfitsRepository)
    {
        _outfitsRepository = outfitsRepository;
    }

    public static IOutfitsService Create() => ServiceContainer.GetService<IOutfitsService>();

    public async Task<List<string>> GetUniqueOutfitsTypesAsync()
    {
        return await _outfitsRepository.GetUniqueOutfitsTypesAsync();
    }

    public async Task<List<Outfits>> GetOutfitsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Outfits> list = await _outfitsRepository.GetOutfitsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Outfits>> GetOutfitsSimpleAsync()
    {
        return await _outfitsRepository.GetOutfitsSimpleAsync();
    }

    public async Task<int> GetOutfitsCountAsync(string search, string type, string rare)
    {
        return await _outfitsRepository.GetOutfitsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOutfitAsync(OutfitCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Outfits entity = OutfitMapperHelper.ToEntity(dto);

        var result = await _outfitsRepository.InsertOutfitAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateOutfitAsync(OutfitUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Outfits outfit = await _outfitsRepository.GetOutfitByIdAsync(dto.Id);
        Outfits entity = OutfitMapperHelper.UpdateEntity(outfit, dto);

        var result = await _outfitsRepository.UpdateOutfitAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsOutfitDeletedOrInactiveAsync(string id)
    {
        return _outfitsRepository.IsOutfitDeletedOrInactiveAsync(id);
    }

    public async Task<List<Outfits>> GetOutfitsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Outfits> list = await _outfitsRepository.GetOutfitsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetOutfitsWithPriceCountAsync(string type)
    {
        return await _outfitsRepository.GetOutfitsWithPriceCountAsync(type);
    }

    public async Task<Outfits> GetOutfitByIdAsync(string Id)
    {
        return await _outfitsRepository.GetOutfitByIdAsync(Id);
    }

    public async Task<Outfits> SumPowerOutfitsPercentAsync(string userId)
    {
        return await _outfitsRepository.SumPowerOutfitsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueOutfitsIdAsync()
    {
        return await _outfitsRepository.GetUniqueOutfitsIdAsync();
    }

    public async Task<List<Outfits>> GetOutfitsWithoutLimitAsync()
    {
        return await _outfitsRepository.GetOutfitsWithoutLimitAsync();
    }
}
