using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class PathOfLordImprintsService : IPathOfLordImprintsService
{
    private readonly IPathOfLordImprintsRepository _pathOfLordImprintsRepository;

    public PathOfLordImprintsService(IPathOfLordImprintsRepository pathOfLordImprintsRepository)
    {
        _pathOfLordImprintsRepository = pathOfLordImprintsRepository;
    }

    public static IPathOfLordImprintsService Create() => ServiceContainer.GetService<IPathOfLordImprintsService>();

    public async Task<PathOfLordImprints> GetPathOfLordImprintByIdAsync(string id)
    {
        return await _pathOfLordImprintsRepository.GetPathOfLordImprintByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertPathOfLordImprintAsync(PathOfLordImprintCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        PathOfLordImprints entity = PathOfLordImprintMapperHelper.ToEntity(dto);

        var result = await _pathOfLordImprintsRepository.InsertPathOfLordImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePathOfLordImprintAsync(PathOfLordImprintUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        PathOfLordImprints pathOfLordImprint = await _pathOfLordImprintsRepository.GetPathOfLordImprintByIdAsync(dto.Id);
        PathOfLordImprints entity = PathOfLordImprintMapperHelper.UpdateEntity(pathOfLordImprint, dto);

        var result = await _pathOfLordImprintsRepository.UpdatePathOfLordImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}