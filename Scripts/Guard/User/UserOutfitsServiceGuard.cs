using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserOutfitsServiceGuard : IUserOutfitsService
{
    private readonly UserOutfitsService _inner;
    private readonly ServiceGuard _guard;

    public UserOutfitsServiceGuard(UserOutfitsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Outfits>> GetUserOutfitsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_outfits.view.getUserOutfitsAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.VIEW),
            () => _inner.GetUserOutfitsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserOutfitsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_outfits.view.getUserOutfitsCountAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.VIEW),
            () => _inner.GetUserOutfitsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserOutfitAsync(string userId, Outfits outfit)
    {
        return _guard.RunForUserAsync(
            "user_outfits.create.insertOrUpdateUserOutfitAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.CREATE),
            () => _inner.InsertOrUpdateUserOutfitAsync(userId, outfit),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserOutfitsBatchAsync(string userId, List<Outfits> outfits)
    {
        return _guard.RunForUserAsync(
            "user_outfits.create.insertOrUpdateUserOutfitsBatchAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.CREATE),
            () => _inner.InsertOrUpdateUserOutfitsBatchAsync(userId, outfits),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitLevelAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_outfits.update.updateUserOutfitLevelAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.UPDATE),
            () => _inner.UpdateUserOutfitLevelAsync(userId, outfit, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitStarAsync(string userId, Outfits outfit)
    {
        return _guard.RunForUserAsync(
            "user_outfits.update.updateUserOutfitStarAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.UPDATE),
            () => _inner.UpdateUserOutfitStarAsync(userId, outfit),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitQuantityAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_outfits.update.updateUserOutfitQuantityAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.UPDATE),
            () => _inner.UpdateUserOutfitQuantityAsync(userId, outfit, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitAffinityAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_outfits.update.updateUserOutfitAffinityAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.UPDATE),
            () => _inner.UpdateUserOutfitAffinityAsync(userId, outfit, totalDeductions),
            null);
    }

    public Task<Outfits> GetUserOutfitByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_outfits.view.getUserOutfitByIdAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.VIEW),
            () => _inner.GetUserOutfitByIdAsync(userId, Id),
            null);
    }

    public Task<Outfits> SumPowerUserOutfitsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_outfits.view.sumPowerUserOutfitsAsync",
            userId,
            Perm.Of(Module.USER_OUTFITS, Action.VIEW),
            () => _inner.SumPowerUserOutfitsAsync(userId),
            null);
    }

}
