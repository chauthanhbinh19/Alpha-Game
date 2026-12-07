using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class PrimordialImprintsService : IPrimordialImprintsService
{
    private readonly IPrimordialImprintsRepository _primordialImprintsRepository;

    public PrimordialImprintsService(IPrimordialImprintsRepository primordialImprintsRepository)
    {
        _primordialImprintsRepository = primordialImprintsRepository;
    }

    public static IPrimordialImprintsService Create() => ServiceContainer.GetService<IPrimordialImprintsService>();

    public async Task<PrimordialImprints> GetPrimordialImprintByIdAsync(string id)
    {
        return await _primordialImprintsRepository.GetPrimordialImprintByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertPrimordialImprintAsync(PrimordialImprintCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        PrimordialImprints entity = PrimordialImprintMapperHelper.ToEntity(dto);

        var result = await _primordialImprintsRepository.InsertPrimordialImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePrimordialImprintAsync(PrimordialImprintUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        PrimordialImprints primordialImprint = await _primordialImprintsRepository.GetPrimordialImprintByIdAsync(dto.Id);
        PrimordialImprints entity = PrimordialImprintMapperHelper.UpdateEntity(primordialImprint, dto);

        var result = await _primordialImprintsRepository.UpdatePrimordialImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}