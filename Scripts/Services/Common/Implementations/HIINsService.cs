using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HIINsService : IHIINsService
{
    private readonly IHIINsRepository _hiinsRepository;

    public HIINsService(IHIINsRepository hiinsRepository)
    {
        _hiinsRepository = hiinsRepository;
    }

    public static IHIINsService Create() => ServiceContainer.GetService<IHIINsService>();

    public async Task<HIINs> GetHIINByIdAsync(string id)
    {
        return await _hiinsRepository.GetHIINByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertHIINAsync(HIINCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIINs entity = HIINMapperHelper.ToEntity(dto);

        var result = await _hiinsRepository.InsertHIINAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateHIINAsync(HIINUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIINs hiin = await _hiinsRepository.GetHIINByIdAsync(dto.Id);
        HIINs entity = HIINMapperHelper.UpdateEntity(hiin, dto);

        var result = await _hiinsRepository.UpdateHIINAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}