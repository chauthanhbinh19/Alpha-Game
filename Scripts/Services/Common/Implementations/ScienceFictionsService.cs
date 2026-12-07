using System;
using System.Collections.Generic;
using System.Threading.Tasks;
public class ScienceFictionsService : IScienceFictionsService
{
    private readonly IScienceFictionsRepository _scienceFictionsRepository;

    public ScienceFictionsService(IScienceFictionsRepository scienceFictionsRepository)
    {
        _scienceFictionsRepository = scienceFictionsRepository;
    }

    public static IScienceFictionsService Create() => ServiceContainer.GetService<IScienceFictionsService>();

    public async Task<ScienceFictions> GetScienceFictionByIdAsync(string id)
    {
        return await _scienceFictionsRepository.GetScienceFictionByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertScienceFictionAsync(ScienceFictionCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        ScienceFictions entity = ScienceFictionMapperHelper.ToEntity(dto);

        var result = await _scienceFictionsRepository.InsertScienceFictionAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateScienceFictionAsync(ScienceFictionUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        ScienceFictions scienceFiction = await _scienceFictionsRepository.GetScienceFictionByIdAsync(dto.Id);
        ScienceFictions entity = ScienceFictionMapperHelper.UpdateEntity(scienceFiction, dto);

        var result = await _scienceFictionsRepository.UpdateScienceFictionAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}