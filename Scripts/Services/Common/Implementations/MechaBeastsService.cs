using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MechaBeastsService : IMechaBeastsService
{
    private readonly IMechaBeastsRepository _mechaBeastsRepository;

    public MechaBeastsService(IMechaBeastsRepository mechaBeastsRepository)
    {
        _mechaBeastsRepository = mechaBeastsRepository;
    }

    public static IMechaBeastsService Create() => ServiceContainer.GetService<IMechaBeastsService>();

    public async Task<List<MechaBeasts>> GetMechaBeastsAsync(string search, string rare, int pageSize, int offset)
    {
        List<MechaBeasts> list = await _mechaBeastsRepository.GetMechaBeastsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<MechaBeasts>> GetMechaBeastsSimpleAsync()
    {
        return await _mechaBeastsRepository.GetMechaBeastsSimpleAsync();
    }

    public async Task<int> GetMechaBeastsCountAsync(string search, string rare)
    {
        return await _mechaBeastsRepository.GetMechaBeastsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertMechaBeastAsync(MechaBeastCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        MechaBeasts entity = MechaBeastMapperHelper.ToEntity(dto);

        var result = await _mechaBeastsRepository.InsertMechaBeastAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateMechaBeastAsync(MechaBeastUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        MechaBeasts mechaBeast = await _mechaBeastsRepository.GetMechaBeastByIdAsync(dto.Id);
        MechaBeasts entity = MechaBeastMapperHelper.UpdateEntity(mechaBeast, dto);

        var result = await _mechaBeastsRepository.UpdateMechaBeastAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsMechaBeastDeletedOrInactiveAsync(string id)
    {
        return _mechaBeastsRepository.IsMechaBeastDeletedOrInactiveAsync(id);
    }

    public async Task<List<MechaBeasts>> GetMechaBeastsWithPriceAsync(int pageSize, int offset)
    {
        List<MechaBeasts> list = await _mechaBeastsRepository.GetMechaBeastsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetMechaBeastsWithPriceCountAsync()
    {
        return await _mechaBeastsRepository.GetMechaBeastsWithPriceCountAsync();
    }

    public async Task<MechaBeasts> GetMechaBeastByIdAsync(string Id)
    {
        return await _mechaBeastsRepository.GetMechaBeastByIdAsync(Id);
    }

    public async Task<MechaBeasts> SumPowerMechaBeastsPercentAsync(string userId)
    {
        return await _mechaBeastsRepository.SumPowerMechaBeastsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueMechaBeastsIdAsync()
    {
        return await _mechaBeastsRepository.GetUniqueMechaBeastsIdAsync();
    }

    public async Task<List<MechaBeasts>> GetMechaBeastsWithoutLimitAsync()
    {
        return await _mechaBeastsRepository.GetMechaBeastsWithoutLimitAsync();
    }
}
