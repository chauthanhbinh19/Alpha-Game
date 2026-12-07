using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PuppetsService : IPuppetsService
{
    private readonly IPuppetsRepository _puppetsRepository;

    public PuppetsService(IPuppetsRepository puppetsRepository)
    {
        _puppetsRepository = puppetsRepository;
    }

    public static IPuppetsService Create() => ServiceContainer.GetService<IPuppetsService>();

    public async Task<List<string>> GetUniquePuppetsTypesAsync()
    {
        return await _puppetsRepository.GetUniquePuppetsTypesAsync();
    }

    public async Task<List<Puppets>> GetPuppetsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Puppets> list = await _puppetsRepository.GetPuppetsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Puppets>> GetPuppetsSimpleAsync()
    {
        return await _puppetsRepository.GetPuppetsSimpleAsync();
    }

    public async Task<int> GetPuppetsCountAsync(string search, string type, string rare)
    {
        return await _puppetsRepository.GetPuppetsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertPuppetAsync(PuppetCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Puppets entity = PuppetMapperHelper.ToEntity(dto);

        var result = await _puppetsRepository.InsertPuppetAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePuppetAsync(PuppetUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Puppets puppet = await _puppetsRepository.GetPuppetByIdAsync(dto.Id);
        Puppets entity = PuppetMapperHelper.UpdateEntity(puppet, dto);

        var result = await _puppetsRepository.UpdatePuppetAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsPuppetDeletedOrInactiveAsync(string id)
    {
        return _puppetsRepository.IsPuppetDeletedOrInactiveAsync(id);
    }

    public async Task<List<Puppets>> GetPuppetsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Puppets> list = await _puppetsRepository.GetPuppetsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetPuppetsWithPriceCountAsync(string type)
    {
        return await _puppetsRepository.GetPuppetsWithPriceCountAsync(type);
    }

    public async Task<Puppets> GetPuppetByIdAsync(string Id)
    {
        return await _puppetsRepository.GetPuppetByIdAsync(Id);
    }

    public async Task<Puppets> SumPowerPuppetsPercentAsync(string userId)
    {
        return await _puppetsRepository.SumPowerPuppetsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniquePuppetsIdAsync()
    {
        return await _puppetsRepository.GetUniquePuppetsIdAsync();
    }

    public async Task<List<Puppets>> GetPuppetsWithoutLimitAsync()
    {
        return await _puppetsRepository.GetPuppetsWithoutLimitAsync();
    }
}
