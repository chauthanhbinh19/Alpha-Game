using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserEmojisServiceGuard : IUserEmojisService
{
    private readonly UserEmojisService _inner;
    private readonly ServiceGuard _guard;

    public UserEmojisServiceGuard(UserEmojisService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Emojis>> GetUserEmojisAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_emojis.view.getUserEmojisAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.VIEW),
            () => _inner.GetUserEmojisAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserEmojisCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_emojis.view.getUserEmojisCountAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.VIEW),
            () => _inner.GetUserEmojisCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEmojiAsync(string userId, Emojis emoji)
    {
        return _guard.RunForUserAsync(
            "user_emojis.create.insertOrUpdateUserEmojiAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.CREATE),
            () => _inner.InsertOrUpdateUserEmojiAsync(userId, emoji),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEmojisBatchAsync(string userId, List<Emojis> emojis)
    {
        return _guard.RunForUserAsync(
            "user_emojis.create.insertOrUpdateUserEmojisBatchAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.CREATE),
            () => _inner.InsertOrUpdateUserEmojisBatchAsync(userId, emojis),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiLevelAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_emojis.update.updateUserEmojiLevelAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.UPDATE),
            () => _inner.UpdateUserEmojiLevelAsync(userId, emoji, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiStarAsync(string userId, Emojis emoji)
    {
        return _guard.RunForUserAsync(
            "user_emojis.update.updateUserEmojiStarAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.UPDATE),
            () => _inner.UpdateUserEmojiStarAsync(userId, emoji),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiQuantityAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_emojis.update.updateUserEmojiQuantityAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.UPDATE),
            () => _inner.UpdateUserEmojiQuantityAsync(userId, emoji, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEmojiAffinityAsync(string userId, Emojis emoji, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_emojis.update.updateUserEmojiAffinityAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.UPDATE),
            () => _inner.UpdateUserEmojiAffinityAsync(userId, emoji, totalDeductions),
            null);
    }

    public Task<Emojis> GetUserEmojiByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_emojis.view.getUserEmojiByIdAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.VIEW),
            () => _inner.GetUserEmojiByIdAsync(userId, Id),
            null);
    }

    public Task<Emojis> SumPowerUserEmojisAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_emojis.view.sumPowerUserEmojisAsync",
            userId,
            Perm.Of(Module.USER_EMOJIS, Action.VIEW),
            () => _inner.SumPowerUserEmojisAsync(userId),
            null);
    }

}
