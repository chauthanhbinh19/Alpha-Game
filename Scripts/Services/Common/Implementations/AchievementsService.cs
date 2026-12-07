using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;

public class AchievementsService : IAchievementsService
{
    private readonly IAchievementsRepository _achievementsRepository;

    public AchievementsService(IAchievementsRepository achievementsRepository)
    {
        _achievementsRepository = achievementsRepository;
    }

    public static IAchievementsService Create() => ServiceContainer.GetService<IAchievementsService>();

    public async Task<List<Achievements>> GetAchievementsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Achievements> list = await _achievementsRepository.GetAchievementsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Achievements>> GetAchievementsSimpleAsync()
    {
        return await _achievementsRepository.GetAchievementsSimpleAsync();
    }

    public async Task<int> GetAchievementsCountAsync(string search, string rare)
    {
        return await _achievementsRepository.GetAchievementsCountAsync(search, rare);
    }

    public async Task<Achievements> GetAchievementByIdAsync(string Id)
    {
        return await _achievementsRepository.GetAchievementByIdAsync(Id);
    }

    public async Task<List<Achievements>> GetAchievementsWithPriceAsync(int pageSize, int offset)
    {
        List<Achievements> list = await _achievementsRepository.GetAchievementsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetAchievementsWithPriceCountAsync()
    {
        return await _achievementsRepository.GetAchievementsWithPriceCountAsync();
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertAchievementAsync(AchievementCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Achievements entity = AchievementMapperHelper.ToEntity(dto);

        var result = await _achievementsRepository.InsertAchievementAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAchievementAsync(AchievementUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Achievements achievement = await _achievementsRepository.GetAchievementByIdAsync(dto.Id);
        Achievements entity = AchievementMapperHelper.UpdateEntity(achievement, dto);

        var result = await _achievementsRepository.UpdateAchievementAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsAchievementDeletedOrInactiveAsync(string id)
    {
        return _achievementsRepository.IsAchievementDeletedOrInactiveAsync(id);
    }

    public async Task<Achievements> SumPowerAchievementsPercentAsync(string userId)
    {
        return await _achievementsRepository.SumPowerAchievementsPercentAsync(userId);
    }

    public async Task<List<Achievements>> GetAchievementsWithoutLimitAsync()
    {
        return await _achievementsRepository.GetAchievementsWithoutLimitAsync();
    }
}