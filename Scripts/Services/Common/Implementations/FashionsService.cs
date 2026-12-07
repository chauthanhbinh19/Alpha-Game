using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FashionsService : IFashionsService
{
    private readonly IFashionsRepository _fashionsRepository;

    public FashionsService(IFashionsRepository fashionsRepository)
    {
        _fashionsRepository = fashionsRepository;
    }

    public static IFashionsService Create() => ServiceContainer.GetService<IFashionsService>();

    public async Task<List<string>> GetUniqueFashionsTypesAsync()
    {
        return await _fashionsRepository.GetUniqueFashionsTypesAsync();
    }

    public async Task<List<Fashions>> GetFashionsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Fashions> list = await _fashionsRepository.GetFashionsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Fashions>> GetFashionsSimpleAsync()
    {
        return await _fashionsRepository.GetFashionsSimpleAsync();
    }

    public async Task<int> GetFashionsCountAsync(string search, string type, string rare)
    {
        return await _fashionsRepository.GetFashionsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertFashionAsync(FashionCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Fashions entity = FashionMapperHelper.ToEntity(dto);

        var result = await _fashionsRepository.InsertFashionAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateFashionAsync(FashionUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Fashions fashion = await _fashionsRepository.GetFashionByIdAsync(dto.Id);
        Fashions entity = FashionMapperHelper.UpdateEntity(fashion, dto);

        var result = await _fashionsRepository.UpdateFashionAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsFashionDeletedOrInactiveAsync(string id)
    {
        return _fashionsRepository.IsFashionDeletedOrInactiveAsync(id);
    }

    public async Task<List<Fashions>> GetFashionsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Fashions> list = await _fashionsRepository.GetFashionsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetFashionsWithPriceCountAsync(string type)
    {
        return await _fashionsRepository.GetFashionsWithPriceCountAsync(type);
    }

    public async Task<Fashions> GetFashionByIdAsync(string Id)
    {
        return await _fashionsRepository.GetFashionByIdAsync(Id);
    }

    public async Task<Fashions> SumPowerFashionsPercentAsync(string userId)
    {
        return await _fashionsRepository.SumPowerFashionsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueFashionsIdAsync()
    {
        return await _fashionsRepository.GetUniqueFashionsIdAsync();
    }

    public async Task<List<Fashions>> GetFashionsWithoutLimitAsync()
    {
        return await _fashionsRepository.GetFashionsWithoutLimitAsync();
    }
}
