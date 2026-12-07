using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserArtworksServiceGuard : IUserArtworksService
{
    private readonly UserArtworksService _inner;
    private readonly ServiceGuard _guard;

    public UserArtworksServiceGuard(UserArtworksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Artworks>> GetUserArtworksAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_artworks.view.getUserArtworksAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.VIEW),
            () => _inner.GetUserArtworksAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserArtworksCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_artworks.view.getUserArtworksCountAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.VIEW),
            () => _inner.GetUserArtworksCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtworkAsync(string userId, Artworks artwork)
    {
        return _guard.RunForUserAsync(
            "user_artworks.create.insertOrUpdateUserArtworkAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtworkAsync(userId, artwork),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtworksBatchAsync(string userId, List<Artworks> artworks)
    {
        return _guard.RunForUserAsync(
            "user_artworks.create.insertOrUpdateUserArtworksBatchAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtworksBatchAsync(userId, artworks),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkLevelAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artworks.update.updateUserArtworkLevelAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.UPDATE),
            () => _inner.UpdateUserArtworkLevelAsync(userId, artwork, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkStarAsync(string userId, Artworks artwork)
    {
        return _guard.RunForUserAsync(
            "user_artworks.update.updateUserArtworkStarAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.UPDATE),
            () => _inner.UpdateUserArtworkStarAsync(userId, artwork),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkQuantityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artworks.update.updateUserArtworkQuantityAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.UPDATE),
            () => _inner.UpdateUserArtworkQuantityAsync(userId, artwork, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkAffinityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_artworks.update.updateUserArtworkAffinityAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.UPDATE),
            () => _inner.UpdateUserArtworkAffinityAsync(userId, artwork, totalDeductions),
            null);
    }

    public Task<Artworks> GetUserArtworkByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_artworks.view.getUserArtworkByIdAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.VIEW),
            () => _inner.GetUserArtworkByIdAsync(userId, Id),
            null);
    }

    public Task<Artworks> SumPowerUserArtworksAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_artworks.view.sumPowerUserArtworksAsync",
            userId,
            Perm.Of(Module.USER_ARTWORKS, Action.VIEW),
            () => _inner.SumPowerUserArtworksAsync(userId),
            null);
    }

}
