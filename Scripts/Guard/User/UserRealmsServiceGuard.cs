using System.Threading;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserRealmsServiceGuard : IUserRealmsService
{
    private readonly UserRealmsService _inner;
    private readonly ServiceGuard _guard;

    public UserRealmsServiceGuard(UserRealmsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    private Task<UserRealmsDTO> GuardUserSumAsync(
        string operation,
        string userId,
        System.Func<CancellationToken, Task<UserRealmsDTO>> action,
        CancellationToken cancellationToken)
    {
        return _guard.RunForUserAsync(
            operation,
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => action(cancellationToken),
            null);
    }

    public Task<UserRealmsDTO> SumAchievementsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumAchievementsAsync", userId, ct => _inner.SumAchievementsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumAlchemiesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumAlchemiesAsync", userId, ct => _inner.SumAlchemiesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumArchitecturesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumArchitecturesAsync", userId, ct => _inner.SumArchitecturesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumArtifactsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumArtifactsAsync", userId, ct => _inner.SumArtifactsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumArtworksAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumArtworksAsync", userId, ct => _inner.SumArtworksAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumAvatarsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumAvatarsAsync", userId, ct => _inner.SumAvatarsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumBadgesAsync", userId, ct => _inner.SumBadgesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumBeveragesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumBeveragesAsync", userId, ct => _inner.SumBeveragesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumBooksAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumBooksAsync", userId, ct => _inner.SumBooksAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumBordersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumBordersAsync", userId, ct => _inner.SumBordersAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumBuildingsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumBuildingsAsync", userId, ct => _inner.SumBuildingsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardAdmiralsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardAdmiralsAsync", userId, ct => _inner.SumCardAdmiralsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardCaptainsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardCaptainsAsync", userId, ct => _inner.SumCardCaptainsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardColonelsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardColonelsAsync", userId, ct => _inner.SumCardColonelsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardGeneralsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardGeneralsAsync", userId, ct => _inner.SumCardGeneralsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardHeroesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardHeroesAsync", userId, ct => _inner.SumCardHeroesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardLivesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardLivesAsync", userId, ct => _inner.SumCardLivesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardMilitariesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardMilitariesAsync", userId, ct => _inner.SumCardMilitariesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardMonstersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardMonstersAsync", userId, ct => _inner.SumCardMonstersAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardSoldiersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardSoldiersAsync", userId, ct => _inner.SumCardSoldiersAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCardSpellsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCardSpellsAsync", userId, ct => _inner.SumCardSpellsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCollaborationEquipmentsAsync", userId, ct => _inner.SumCollaborationEquipmentsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCollaborationsAsync", userId, ct => _inner.SumCollaborationsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumCoresAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumCoresAsync", userId, ct => _inner.SumCoresAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumEmojisAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumEmojisAsync", userId, ct => _inner.SumEmojisAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumEquipmentsAsync", userId, ct => _inner.SumEquipmentsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumFashionsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumFashionsAsync", userId, ct => _inner.SumFashionsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumFoodsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumFoodsAsync", userId, ct => _inner.SumFoodsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumForgesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumForgesAsync", userId, ct => _inner.SumForgesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumFurnituresAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumFurnituresAsync", userId, ct => _inner.SumFurnituresAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumItemsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumItemsAsync", userId, ct => _inner.SumItemsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumMagicFormationCirclesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumMagicFormationCirclesAsync", userId, ct => _inner.SumMagicFormationCirclesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumMechaBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumMechaBeastsAsync", userId, ct => _inner.SumMechaBeastsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumMedalsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumMedalsAsync", userId, ct => _inner.SumMedalsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumOutfitsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumOutfitsAsync", userId, ct => _inner.SumOutfitsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumPetsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumPetsAsync", userId, ct => _inner.SumPetsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumPlantsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumPlantsAsync", userId, ct => _inner.SumPlantsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumPuppetsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumPuppetsAsync", userId, ct => _inner.SumPuppetsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumRelicsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumRelicsAsync", userId, ct => _inner.SumRelicsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumRobotsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumRobotsAsync", userId, ct => _inner.SumRobotsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumRunesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumRunesAsync", userId, ct => _inner.SumRunesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumSkillsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumSkillsAsync", userId, ct => _inner.SumSkillsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumSpiritBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumSpiritBeastsAsync", userId, ct => _inner.SumSpiritBeastsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumSpiritCardsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumSpiritCardsAsync", userId, ct => _inner.SumSpiritCardsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumSymbolsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumSymbolsAsync", userId, ct => _inner.SumSymbolsAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumTalismansAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumTalismansAsync", userId, ct => _inner.SumTalismansAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumTechnologiesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumTechnologiesAsync", userId, ct => _inner.SumTechnologiesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumTitlesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumTitlesAsync", userId, ct => _inner.SumTitlesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumVehiclesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumVehiclesAsync", userId, ct => _inner.SumVehiclesAsync(userId, ct), cancellationToken);

    public Task<UserRealmsDTO> SumWeaponsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserSumAsync("userRealms.view.sumWeaponsAsync", userId, ct => _inner.SumWeaponsAsync(userId, ct), cancellationToken);
}
