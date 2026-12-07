using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class TalismansService : ITalismansService
{
    private readonly ITalismansRepository _talismansRepository;

    public TalismansService(ITalismansRepository talismansRepository)
    {
        _talismansRepository = talismansRepository;
    }

    public static ITalismansService Create() => ServiceContainer.GetService<ITalismansService>();

    public async Task<List<Talismans>> GetTalismansAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Talismans> list = await _talismansRepository.GetTalismansAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Talismans>> GetTalismansSimpleAsync()
    {
        return await _talismansRepository.GetTalismansSimpleAsync();
    }

    public async Task<int> GetTalismansCountAsync(string search, string type, string rare)
    {
        return await _talismansRepository.GetTalismansCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertTalismanAsync(TalismanCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Talismans entity = TalismanMapperHelper.ToEntity(dto);

        var result = await _talismansRepository.InsertTalismanAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTalismanAsync(TalismanUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Talismans talisman = await _talismansRepository.GetTalismanByIdAsync(dto.Id);
        Talismans entity = TalismanMapperHelper.UpdateEntity(talisman, dto);

        var result = await _talismansRepository.UpdateTalismanAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsTalismanDeletedOrInactiveAsync(string id)
    {
        return _talismansRepository.IsTalismanDeletedOrInactiveAsync(id);
    }

    public async Task<List<Talismans>> GetTalismansWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Talismans> list = await _talismansRepository.GetTalismansWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetTalismansWithPriceCountAsync(string type)
    {
        return await _talismansRepository.GetTalismansWithPriceCountAsync(type);
    }

    public async Task<Talismans> GetTalismanByIdAsync(string Id)
    {
        return await _talismansRepository.GetTalismanByIdAsync(Id);
    }

    public async Task<Talismans> SumPowerTalismansPercentAsync(string userId)
    {
        return await _talismansRepository.SumPowerTalismansPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueTalismansTypesAsync()
    {
        return await _talismansRepository.GetUniqueTalismansTypesAsync();
    }

    public async Task<List<string>> GetUniqueTalismansIdAsync()
    {
        return await _talismansRepository.GetUniqueTalismansIdAsync();
    }

    public async Task<List<Talismans>> GetTalismansWithoutLimitAsync()
    {
        return await _talismansRepository.GetTalismansWithoutLimitAsync();
    }
}
