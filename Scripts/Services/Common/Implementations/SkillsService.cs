using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class SkillsService : ISkillsService
{
    private readonly ISkillsRepository _skillsRepository;

    public SkillsService(ISkillsRepository skillsRepository)
    {
        _skillsRepository = skillsRepository;
    }

    public static ISkillsService Create() => ServiceContainer.GetService<ISkillsService>();

    public async Task<List<string>> GetUniqueSkillsTypesAsync()
    {
        return await _skillsRepository.GetUniqueSkillsTypesAsync();
    }

    public async Task<List<Skills>> GetSkillsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Skills> list = await _skillsRepository.GetSkillsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Skills>> GetSkillsSimpleAsync()
    {
        return await _skillsRepository.GetSkillsSimpleAsync();
    }

    public async Task<int> GetSkillsCountAsync(string search, string type, string rare)
    {
        return await _skillsRepository.GetSkillsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertSkillAsync(SkillCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Skills entity = SkillMapperHelper.ToEntity(dto);

        var result = await _skillsRepository.InsertSkillAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateSkillAsync(SkillUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Skills skill = await _skillsRepository.GetSkillByIdAsync(dto.Id);
        Skills entity = SkillMapperHelper.UpdateEntity(skill, dto);

        var result = await _skillsRepository.UpdateSkillAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsSkillDeletedOrInactiveAsync(string id)
    {
        return _skillsRepository.IsSkillDeletedOrInactiveAsync(id);
    }

    public async Task<List<Skills>> GetSkillsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Skills> list = await _skillsRepository.GetSkillsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetSkillsWithPriceCountAsync(string type)
    {
        return await _skillsRepository.GetSkillsWithPriceCountAsync(type);
    }

    public async Task<Skills> GetSkillByIdAsync(string Id)
    {
        return await _skillsRepository.GetSkillByIdAsync(Id);
    }

    public async Task<Skills> SumPowerSkillsPercentAsync(string userId)
    {
        return await _skillsRepository.SumPowerSkillsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueSkillsIdAsync()
    {
        return await _skillsRepository.GetUniqueSkillsIdAsync();
    }

    public async Task<List<Skills>> GetSkillsWithoutLimitAsync()
    {
        return await _skillsRepository.GetSkillsWithoutLimitAsync();
    }
}
