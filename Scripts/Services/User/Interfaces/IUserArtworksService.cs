using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading.Tasks;

public interface IUserArtworksService
{
    Task<List<Artworks>> GetUserArtworksAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserArtworksCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtworkAsync(string userId, Artworks artwork);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtworksBatchAsync(string userId, List<Artworks> artworks);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkLevelAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkStarAsync(string userId, Artworks artwork);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkQuantityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkAffinityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<Artworks> GetUserArtworkByIdAsync(string userId, string Id);
    Task<Artworks> SumPowerUserArtworksAsync(string userId);
}
