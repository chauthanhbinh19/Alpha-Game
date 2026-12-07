using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSpiritBeastsServiceGuard : IUserSpiritBeastsService
{
    private readonly UserSpiritBeastsService _inner;
    private readonly ServiceGuard _guard;

    public UserSpiritBeastsServiceGuard(UserSpiritBeastsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<SpiritBeasts>> GetUserSpiritBeastsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.view.getUserSpiritBeastsAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetUserSpiritBeastsAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserSpiritBeastsCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.view.getUserSpiritBeastsCountAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetUserSpiritBeastsCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritBeastAsync(string userId, SpiritBeasts spiritBeast)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.create.insertOrUpdateUserSpiritBeastAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritBeastAsync(userId, spiritBeast),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritBeastsBatchAsync(string userId, List<SpiritBeasts> spiritBeasts)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.create.insertOrUpdateUserSpiritBeastsBatchAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritBeastsBatchAsync(userId, spiritBeasts),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastLevelAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.update.updateUserSpiritBeastLevelAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserSpiritBeastLevelAsync(userId, spiritBeast, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastStarAsync(string userId, SpiritBeasts spiritBeast)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.update.updateUserSpiritBeastStarAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserSpiritBeastStarAsync(userId, spiritBeast),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastQuantityAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.update.updateUserSpiritBeastQuantityAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserSpiritBeastQuantityAsync(userId, spiritBeast, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastAffinityAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.update.updateUserSpiritBeastAffinityAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.UPDATE),
            () => _inner.UpdateUserSpiritBeastAffinityAsync(userId, spiritBeast, totalDeductions),
            null);
    }

    public Task<SpiritBeasts> GetUserSpiritBeastByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.view.getUserSpiritBeastByIdAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.VIEW),
            () => _inner.GetUserSpiritBeastByIdAsync(userId, Id),
            null);
    }

    public Task<SpiritBeasts> SumPowerUserSpiritBeastsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_spirit_beasts.view.sumPowerUserSpiritBeastsAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_BEASTS, Action.VIEW),
            () => _inner.SumPowerUserSpiritBeastsAsync(userId),
            null);
    }

}
