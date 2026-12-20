using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class StatsService : IStatsService
{
    private readonly IStatsRepository _statsRepository;

    public StatsService(IStatsRepository statsRepository)
    {
        _statsRepository = statsRepository;
    }

    public static IStatsService Create() => ServiceContainer.GetService<IStatsService>();

    public Task<DatabaseResponseResultDTO<bool>> DeleteStatsAsync(string id)
    {
        throw new NotImplementedException();
    }

    public async Task<Stats> GetStatByIdAsync(string codeName)
    {
        return await _statsRepository.GetStatByIdAsync(codeName);
    }

    public async Task<List<Stats>> GetAllStatsAsync()
    {
        return await _statsRepository.GetAllStatsAsync();
    }

    public async Task<Stats> GetStatsByCodeNameAsync(string codeName)
    {
        return await _statsRepository.GetStatsByCodeNameAsync(codeName);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertStatsAsync(StatsCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Stats entity = StatMapperHelper.ToEntity(dto);

        var result = await _statsRepository.InsertStatsAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatsAsync(StatsUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Stats stat = await _statsRepository.GetStatByIdAsync(dto.Id);
        Stats entity = StatMapperHelper.UpdateEntity(stat, dto);

        var result = await _statsRepository.UpdateStatsAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}