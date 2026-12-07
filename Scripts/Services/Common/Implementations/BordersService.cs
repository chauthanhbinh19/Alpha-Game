using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BordersService : IBordersService
{
    private readonly IBordersRepository _bordersRepository;

    public BordersService(IBordersRepository bordersRepository)
    {
        _bordersRepository = bordersRepository;
    }

    public static IBordersService Create() => ServiceContainer.GetService<IBordersService>();

    public async Task<List<Borders>> GetBordersAsync(string search, string rare, int pageSize, int offset)
    {
        List<Borders> list = await _bordersRepository.GetBordersAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Borders>> GetBordersSimpleAsync()
    {
        return await _bordersRepository.GetBordersSimpleAsync();
    }

    public async Task<int> GetBordersCountAsync(string search, string rare)
    {
        return await _bordersRepository.GetBordersCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertBorderAsync(BorderCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Borders entity = BorderMapperHelper.ToEntity(dto);

        var result = await _bordersRepository.InsertBorderAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBorderAsync(BorderUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Borders border = await _bordersRepository.GetBorderByIdAsync(dto.Id);
        Borders entity = BorderMapperHelper.UpdateEntity(border, dto);

        var result = await _bordersRepository.UpdateBorderAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsBorderDeletedOrInactiveAsync(string id)
    {
        return _bordersRepository.IsBorderDeletedOrInactiveAsync(id);
    }

    public async Task<List<Borders>> GetBordersWithPriceAsync(int pageSize, int offset)
    {
        List<Borders> list = await _bordersRepository.GetBordersWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetBordersWithPriceCountAsync()
    {
        return await _bordersRepository.GetBordersWithPriceCountAsync();
    }

    public async Task<Borders> GetBorderByIdAsync(string Id)
    {
        return await _bordersRepository.GetBorderByIdAsync(Id);
    }

    public async Task<Borders> SumPowerBordersPercentAsync(string userId)
    {
        return await _bordersRepository.SumPowerBordersPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueBordersIdAsync()
    {
        return await _bordersRepository.GetUniqueBordersIdAsync();
    }

    public async Task<List<Borders>> GetBordersWithoutLimitAsync()
    {
        return await _bordersRepository.GetBordersWithoutLimitAsync();
    }
}