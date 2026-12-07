using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class UniversesService : IUniversesService
{
    private readonly IUniversesRepository _universesRepository;

    public UniversesService(IUniversesRepository universesRepository)
    {
        _universesRepository = universesRepository;
    }

    public static IUniversesService Create() => ServiceContainer.GetService<IUniversesService>();

    public async Task<Universes> GetUniverseByIdAsync(string id)
    {
        return await _universesRepository.GetUniverseByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertUniverseAsync(UniverseCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Universes entity = UniverseMapperHelper.ToEntity(dto);

        var result = await _universesRepository.InsertUniverseAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUniverseAsync(UniverseUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Universes universe = await _universesRepository.GetUniverseByIdAsync(dto.Id);
        Universes entity = UniverseMapperHelper.UpdateEntity(universe, dto);

        var result = await _universesRepository.UpdateUniverseAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}