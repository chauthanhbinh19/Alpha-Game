using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSpiritCardsServiceGuard : IUserSpiritCardsService
{
    private readonly UserSpiritCardsService _inner;
    private readonly ServiceGuard _guard;

    public UserSpiritCardsServiceGuard(UserSpiritCardsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<SpiritCards>> GetUserSpiritCardAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.view.getUserSpiritCardAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetUserSpiritCardAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserSpiritCardCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.view.getUserSpiritCardCountAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetUserSpiritCardCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritCardAsync(string userId, SpiritCards spiritCard)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.create.insertOrUpdateUserSpiritCardAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritCardAsync(userId, spiritCard),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritCardsBatchAsync(string userId, List<SpiritCards> spiritCards)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.create.insertOrUpdateUserSpiritCardsBatchAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritCardsBatchAsync(userId, spiritCards),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardLevelAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.update.updateUserSpiritCardLevelAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.UPDATE),
            () => _inner.UpdateUserSpiritCardLevelAsync(userId, spiritCard, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardStarAsync(string userId, SpiritCards spiritCard)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.update.updateUserSpiritCardStarAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.UPDATE),
            () => _inner.UpdateUserSpiritCardStarAsync(userId, spiritCard),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardQuantityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.update.updateUserSpiritCardQuantityAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.UPDATE),
            () => _inner.UpdateUserSpiritCardQuantityAsync(userId, spiritCard, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardAffinityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.update.updateUserSpiritCardAffinityAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.UPDATE),
            () => _inner.UpdateUserSpiritCardAffinityAsync(userId, spiritCard, totalDeductions),
            null);
    }

    public Task<SpiritCards> GetUserSpiritCardByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.view.getUserSpiritCardByIdAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.VIEW),
            () => _inner.GetUserSpiritCardByIdAsync(userId, Id),
            null);
    }

    public Task<SpiritCards> SumPowerUserSpiritCardsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_spirit_cards.view.sumPowerUserSpiritCardsAsync",
            userId,
            Perm.Of(Module.USER_SPIRIT_CARDS, Action.VIEW),
            () => _inner.SumPowerUserSpiritCardsAsync(userId),
            null);
    }

}
