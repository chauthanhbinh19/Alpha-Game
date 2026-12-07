using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HITNsService : IHITNsService
{
    private readonly IHITNsRepository _hitnsRepository;

    public HITNsService(IHITNsRepository hitnsRepository)
    {
        _hitnsRepository = hitnsRepository;
    }

    public static IHITNsService Create() => ServiceContainer.GetService<IHITNsService>();

    public async Task<HITNs> GetHITNByIdAsync(string id)
    {
        return await _hitnsRepository.GetHITNByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertHITNAsync(HITNCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HITNs entity = HITNMapperHelper.ToEntity(dto);

        var result = await _hitnsRepository.InsertHITNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateHITNAsync(HITNUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HITNs hitn = await _hitnsRepository.GetHITNByIdAsync(dto.Id);
        HITNs entity = HITNMapperHelper.UpdateEntity(hitn, dto);

        var result = await _hitnsRepository.UpdateHITNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}