using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class RanksService : IRanksService
{
    private readonly IRanksRepository _ranksRepository;

    public RanksService(IRanksRepository ranksRepository)
    {
        _ranksRepository = ranksRepository;
    }

    public static IRanksService Create() => ServiceContainer.GetService<IRanksService>();

    public async Task<Ranks> GetRankByIdAsync(string id)
    {
        return await _ranksRepository.GetRankByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertRankAsync(RankCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Ranks entity = RankMapperHelper.ToEntity(dto);

        var result = await _ranksRepository.InsertRankAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateRankAsync(RankUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Ranks rank = await _ranksRepository.GetRankByIdAsync(dto.Id);
        Ranks entity = RankMapperHelper.UpdateEntity(rank, dto);

        var result = await _ranksRepository.UpdateRankAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}