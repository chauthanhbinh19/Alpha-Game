using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ArtworksService : IArtworksService
{
    private readonly IArtworksRepository _artworksRepository;

    public ArtworksService(IArtworksRepository artworksRepository)
    {
        _artworksRepository = artworksRepository;
    }

    public static IArtworksService Create() => ServiceContainer.GetService<IArtworksService>();

    public async Task<List<string>> GetUniqueArtworksTypesAsync()
    {
        return await _artworksRepository.GetUniqueArtworksTypesAsync();
    }

    public async Task<List<Artworks>> GetArtworksAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Artworks> list = await _artworksRepository.GetArtworksAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Artworks>> GetArtworksSimpleAsync()
    {
        return await _artworksRepository.GetArtworksSimpleAsync();
    }

    public async Task<int> GetArtworksCountAsync(string search, string type, string rare)
    {
        return await _artworksRepository.GetArtworksCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertArtworkAsync(ArtworkCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Artworks entity = ArtworkMapperHelper.ToEntity(dto);

        var result = await _artworksRepository.InsertArtworkAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateArtworkAsync(ArtworkUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Artworks artwork = await _artworksRepository.GetArtworkByIdAsync(dto.Id);
        Artworks entity = ArtworkMapperHelper.UpdateEntity(artwork, dto);

        var result = await _artworksRepository.UpdateArtworkAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsArtworkDeletedOrInactiveAsync(string id)
    {
        return _artworksRepository.IsArtworkDeletedOrInactiveAsync(id);
    }

    public async Task<List<Artworks>> GetArtworksWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Artworks> list = await _artworksRepository.GetArtworksWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetArtworksWithPriceCountAsync(string type)
    {
        return await _artworksRepository.GetArtworksWithPriceCountAsync(type);
    }

    public async Task<Artworks> GetArtworkByIdAsync(string Id)
    {
        return await _artworksRepository.GetArtworkByIdAsync(Id);
    }

    public async Task<Artworks> SumPowerArtworksPercentAsync(string userId)
    {
        return await _artworksRepository.SumPowerArtworksPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueArtworksIdAsync()
    {
        return await _artworksRepository.GetUniqueArtworksIdAsync();
    }

    public async Task<List<Artworks>> GetArtworksWithoutLimitAsync()
    {
        return await _artworksRepository.GetArtworksWithoutLimitAsync();
    }
}