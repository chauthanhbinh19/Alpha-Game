using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TitlesService : ITitlesService
{
    private readonly ITitlesRepository _titlesRepository;

    public TitlesService(ITitlesRepository titlesRepository)
    {
        _titlesRepository = titlesRepository;
    }

    public static ITitlesService Create() => ServiceContainer.GetService<ITitlesService>();

    public async Task<List<Titles>> GetTitlesAsync(string search, string rare, int pageSize, int offset)
    {
        List<Titles> list = await _titlesRepository.GetTitlesAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Titles>> GetTitlesSimpleAsync()
    {
        return await _titlesRepository.GetTitlesSimpleAsync();
    }

    public async Task<int> GetTitlesCountAsync(string search, string rare)
    {
        return await _titlesRepository.GetTitlesCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertTitleAsync(TitleCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Titles entity = TitleMapperHelper.ToEntity(dto);

        var result = await _titlesRepository.InsertTitleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTitleAsync(TitleUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Titles title = await _titlesRepository.GetTitleByIdAsync(dto.Id);
        Titles entity = TitleMapperHelper.UpdateEntity(title, dto);

        var result = await _titlesRepository.UpdateTitleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsTitleDeletedOrInactiveAsync(string id)
    {
        return _titlesRepository.IsTitleDeletedOrInactiveAsync(id);
    }

    public async Task<List<Titles>> GetTitlesWithPriceAsync(int pageSize, int offset)
    {
        List<Titles> list = await _titlesRepository.GetTitlesWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetTitlesWithPriceCountAsync()
    {
        return await _titlesRepository.GetTitlesWithPriceCountAsync();
    }

    public async Task<Titles> GetTitleByIdAsync(string Id)
    {
        return await _titlesRepository.GetTitleByIdAsync(Id);
    }

    public async Task<Titles> SumPowerTitlesPercentAsync(string userId)
    {
        return await _titlesRepository.SumPowerTitlesPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueTitlesIdAsync()
    {
        return await _titlesRepository.GetUniqueTitlesIdAsync();
    }

    public async Task<List<Titles>> GetTitlesWithoutLimitAsync()
    {
        return await _titlesRepository.GetTitlesWithoutLimitAsync();
    }
}
