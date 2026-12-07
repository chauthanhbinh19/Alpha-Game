using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class AnimesService : IAnimesService
{
    private readonly IAnimesRepository _animesRepository;

    public AnimesService(IAnimesRepository animesRepository)
    {
        _animesRepository = animesRepository;
    }

    public static IAnimesService Create() => ServiceContainer.GetService<IAnimesService>();

    public async Task<Animes> GetAnimeByIdAsync(string id)
    {
        return await _animesRepository.GetAnimeByIdAsync(id);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertAnimeAsync(AnimeCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Animes entity = AnimeMapperHelper.ToEntity(dto);

        var result = await _animesRepository.InsertAnimeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateAnimeAsync(AnimeUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Animes anime = await _animesRepository.GetAnimeByIdAsync(dto.Id);
        Animes entity = AnimeMapperHelper.UpdateEntity(anime, dto);

        var result = await _animesRepository.UpdateAnimeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}