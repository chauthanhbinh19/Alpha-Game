using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class CosmicImprintsService : ICosmicImprintsService
{
    private readonly ICosmicImprintsRepository _cosmicImprintsRepository;

    public CosmicImprintsService(ICosmicImprintsRepository cosmicImprintsRepository)
    {
        _cosmicImprintsRepository = cosmicImprintsRepository;
    }

    public static ICosmicImprintsService Create() => ServiceContainer.GetService<ICosmicImprintsService>();

    public async Task<CosmicImprints> GetCosmicImprintByIdAsync(string id)
    {
        return await _cosmicImprintsRepository.GetCosmicImprintByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertCosmicImprintAsync(CosmicImprintCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CosmicImprints entity = CosmicImprintMapperHelper.ToEntity(dto);

        var result = await _cosmicImprintsRepository.InsertCosmicImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateCosmicImprintAsync(CosmicImprintUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CosmicImprints cosmicImprint = await _cosmicImprintsRepository.GetCosmicImprintByIdAsync(dto.Id);
        CosmicImprints entity = CosmicImprintMapperHelper.UpdateEntity(cosmicImprint, dto);

        var result = await _cosmicImprintsRepository.UpdateCosmicImprintAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}