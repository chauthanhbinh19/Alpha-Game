using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HICAsService : IHICAsService
{
    private readonly IHICAsRepository _hicasRepository;

    public HICAsService(IHICAsRepository hicasRepository)
    {
        _hicasRepository = hicasRepository;
    }

    public static IHICAsService Create() => ServiceContainer.GetService<IHICAsService>();

    public async Task<HICAs> GetHICAByIdAsync(string id)
    {
        return await _hicasRepository.GetHICAByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertHICAAsync(HICACreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HICAs entity = HICAMapperHelper.ToEntity(dto);

        var result = await _hicasRepository.InsertHICAAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateHICAAsync(HICAUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HICAs hica = await _hicasRepository.GetHICAByIdAsync(dto.Id);
        HICAs entity = HICAMapperHelper.UpdateEntity(hica, dto);

        var result = await _hicasRepository.UpdateHICAAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}