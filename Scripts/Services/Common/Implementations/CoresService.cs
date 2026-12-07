using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CoresService : ICoresService
{
    private readonly ICoresRepository _coresRepository;

    public CoresService(ICoresRepository coresRepository)
    {
        _coresRepository = coresRepository;
    }

    public static ICoresService Create() => ServiceContainer.GetService<ICoresService>();

    public async Task<List<Cores>> GetCoresAsync(string search, string rare, int pageSize, int offset)
    {
        List<Cores> list = await _coresRepository.GetCoresAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Cores>> GetCoresSimpleAsync()
    {
        return await _coresRepository.GetCoresSimpleAsync();
    }

    public async Task<int> GetCoresCountAsync(string search, string rare)
    {
        return await _coresRepository.GetCoresCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCoreAsync(CoreCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Cores entity = CoreMapperHelper.ToEntity(dto);

        var result = await _coresRepository.InsertCoreAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCoreAsync(CoreUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Cores core = await _coresRepository.GetCoreByIdAsync(dto.Id);
        Cores entity = CoreMapperHelper.UpdateEntity(core, dto);

        var result = await _coresRepository.UpdateCoreAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCoreDeletedOrInactiveAsync(string id)
    {
        return _coresRepository.IsCoreDeletedOrInactiveAsync(id);
    }

    public async Task<List<Cores>> GetCoresWithPriceAsync(int pageSize, int offset)
    {
        List<Cores> list = await _coresRepository.GetCoresWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCoresWithPriceCountAsync()
    {
        return await _coresRepository.GetCoresWithPriceCountAsync();
    }

    public async Task<Cores> GetCoreByIdAsync(string Id)
    {
        return await _coresRepository.GetCoreByIdAsync(Id);
    }

    public async Task<Cores> SumPowerCoresPercentAsync(string userId)
    {
        return await _coresRepository.SumPowerCoresPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueCoresIdAsync()
    {
        return await _coresRepository.GetUniqueCoresIdAsync();
    }

    public async Task<List<Cores>> GetCoresWithoutLimitAsync()
    {
        return await _coresRepository.GetCoresWithoutLimitAsync();
    }
}
