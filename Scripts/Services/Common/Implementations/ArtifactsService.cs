using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ArtifactsService : IArtifactsService
{
    private readonly IArtifactsRepository _artifactsRepository;

    public ArtifactsService(IArtifactsRepository artifactsRepository)
    {
        _artifactsRepository = artifactsRepository;
    }

    public static IArtifactsService Create() => ServiceContainer.GetService<IArtifactsService>();

    public async Task<List<Artifacts>> GetArtifactsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Artifacts> list = await _artifactsRepository.GetArtifactsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Artifacts>> GetArtifactsSimpleAsync()
    {
        return await _artifactsRepository.GetArtifactsSimpleAsync();
    }

    public async Task<int> GetArtifactsCountAsync(string search, string rare)
    {
        return await _artifactsRepository.GetArtifactsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertArtifactAsync(ArtifactCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Artifacts entity = ArtifactMapperHelper.ToEntity(dto);

        var result = await _artifactsRepository.InsertArtifactAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateArtifactAsync(ArtifactUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Artifacts artifact = await _artifactsRepository.GetArtifactByIdAsync(dto.Id);
        Artifacts entity = ArtifactMapperHelper.UpdateEntity(artifact, dto);

        var result = await _artifactsRepository.UpdateArtifactAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsArtifactDeletedOrInactiveAsync(string id)
    {
        return _artifactsRepository.IsArtifactDeletedOrInactiveAsync(id);
    }

    public async Task<List<Artifacts>> GetArtifactsWithPriceAsync(int pageSize, int offset)
    {
        List<Artifacts> list = await _artifactsRepository.GetArtifactsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetArtifactsWithPriceCountAsync()
    {
        return await _artifactsRepository.GetArtifactsWithPriceCountAsync();
    }

    public async Task<Artifacts> GetArtifactByIdAsync(string Id)
    {
        return await _artifactsRepository.GetArtifactByIdAsync(Id);
    }

    public async Task<Artifacts> SumPowerArtifactsPercentAsync(string userId)
    {
        return await _artifactsRepository.SumPowerArtifactsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueArtifactsIdAsync()
    {
        return await _artifactsRepository.GetUniqueArtifactsIdAsync();
    }

    public async Task<List<Artifacts>> GetArtifactsWithoutLimitAsync()
    {
        return await _artifactsRepository.GetArtifactsWithoutLimitAsync();
    }
}
