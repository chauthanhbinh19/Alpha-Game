using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HIENsService : IHIENsService
{
    private readonly IHIENsRepository _hiensRepository;

    public HIENsService(IHIENsRepository hiensRepository)
    {
        _hiensRepository = hiensRepository;
    }

    public static IHIENsService Create() => ServiceContainer.GetService<IHIENsService>();

    public async Task<HIENs> GetHIENByIdAsync(string id)
    {
        return await _hiensRepository.GetHIENByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertHIENAsync(HIENCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIENs entity = HIENMapperHelper.ToEntity(dto);

        var result = await _hiensRepository.InsertHIENAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateHIENAsync(HIENUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIENs hien = await _hiensRepository.GetHIENByIdAsync(dto.Id);
        HIENs entity = HIENMapperHelper.UpdateEntity(hien, dto);

        var result = await _hiensRepository.UpdateHIENAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}