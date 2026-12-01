using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HIRNsService : IHIRNsService
{
    private readonly IHIRNsRepository _hirnsRepository;

    public HIRNsService(IHIRNsRepository hirnsRepository)
    {
        _hirnsRepository = hirnsRepository;
    }

    public static IHIRNsService Create() => ServiceContainer.GetService<IHIRNsService>();

    public async Task<HIRNs> GetHIRNByIdAsync(string id)
    {
        return await _hirnsRepository.GetHIRNByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertHIRNAsync(HIRNCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIRNs entity = HIRNMapperHelper.ToEntity(dto);

        var result = await _hirnsRepository.InsertHIRNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateHIRNAsync(HIRNUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIRNs hirn = await _hirnsRepository.GetHIRNByIdAsync(dto.Id);
        HIRNs entity = HIRNMapperHelper.UpdateEntity(hirn, dto);

        var result = await _hirnsRepository.UpdateHIRNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}