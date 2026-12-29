using System.Collections.Generic;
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

    private Task<List<UserRealms>> GuardUserAsync(
        string operation,
        string userId,
        System.Func<CancellationToken, Task<List<UserRealms>>> action,
        CancellationToken cancellationToken)
    {
        return _guard.RunForUserAsync(
            operation,
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => action(cancellationToken),
            null);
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

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateAsync(string userId, string objectType, string objectId, string realmType, uint pathId, uint branchId, uint stepId, uint ascensionId, uint majorId, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_realms.create.insertOrUpdateAsync",
            userId,
            Perm.Of(Module.USER_REALMS, Action.CREATE),
            () => _inner.InsertOrUpdateAsync(userId, objectType, objectId, realmType, pathId, branchId, stepId, ascensionId, majorId, totalDeductions),
            null);
    }

    public Task<List<UserRealms>> GetAllAchievementsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllAchievementsAsync", userId, ct => _inner.GetAllAchievementsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllAlchemiesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllAlchemiesAsync", userId, ct => _inner.GetAllAlchemiesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllArchitecturesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllArchitecturesAsync", userId, ct => _inner.GetAllArchitecturesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllArtifactsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllArtifactsAsync", userId, ct => _inner.GetAllArtifactsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllArtworksAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllArtworksAsync", userId, ct => _inner.GetAllArtworksAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllAvatarsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllAvatarsAsync", userId, ct => _inner.GetAllAvatarsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllBadgesAsync", userId, ct => _inner.GetAllBadgesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllBeveragesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllBeveragesAsync", userId, ct => _inner.GetAllBeveragesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllBooksAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllBooksAsync", userId, ct => _inner.GetAllBooksAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllBordersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllBordersAsync", userId, ct => _inner.GetAllBordersAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllBuildingsAsync", userId, ct => _inner.GetAllBuildingsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardAdmiralsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardAdmiralsAsync", userId, ct => _inner.GetAllCardAdmiralsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardCaptainsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardCaptainsAsync", userId, ct => _inner.GetAllCardCaptainsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardColonelsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardColonelsAsync", userId, ct => _inner.GetAllCardColonelsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardGeneralsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardGeneralsAsync", userId, ct => _inner.GetAllCardGeneralsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardHeroesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardHeroesAsync", userId, ct => _inner.GetAllCardHeroesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardLivesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardLivesAsync", userId, ct => _inner.GetAllCardLivesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardMilitariesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardMilitariesAsync", userId, ct => _inner.GetAllCardMilitariesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardMonstersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardMonstersAsync", userId, ct => _inner.GetAllCardMonstersAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardSoldiersAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardSoldiersAsync", userId, ct => _inner.GetAllCardSoldiersAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCardSpellsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCardSpellsAsync", userId, ct => _inner.GetAllCardSpellsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCollaborationEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCollaborationEquipmentsAsync", userId, ct => _inner.GetAllCollaborationEquipmentsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCollaborationsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCollaborationsAsync", userId, ct => _inner.GetAllCollaborationsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllCoresAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllCoresAsync", userId, ct => _inner.GetAllCoresAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllEmojisAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllEmojisAsync", userId, ct => _inner.GetAllEmojisAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllEquipmentsAsync", userId, ct => _inner.GetAllEquipmentsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllFashionsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllFashionsAsync", userId, ct => _inner.GetAllFashionsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllFoodsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllFoodsAsync", userId, ct => _inner.GetAllFoodsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllForgesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllForgesAsync", userId, ct => _inner.GetAllForgesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllFurnituresAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllFurnituresAsync", userId, ct => _inner.GetAllFurnituresAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllItemsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllItemsAsync", userId, ct => _inner.GetAllItemsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllMagicFormationCirclesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllMagicFormationCirclesAsync", userId, ct => _inner.GetAllMagicFormationCirclesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllMechaBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllMechaBeastsAsync", userId, ct => _inner.GetAllMechaBeastsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllMedalsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllMedalsAsync", userId, ct => _inner.GetAllMedalsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllOutfitsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllOutfitsAsync", userId, ct => _inner.GetAllOutfitsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllPetsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllPetsAsync", userId, ct => _inner.GetAllPetsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllPlantsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllPlantsAsync", userId, ct => _inner.GetAllPlantsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllPuppetsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllPuppetsAsync", userId, ct => _inner.GetAllPuppetsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllRelicsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllRelicsAsync", userId, ct => _inner.GetAllRelicsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllRobotsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllRobotsAsync", userId, ct => _inner.GetAllRobotsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllRunesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllRunesAsync", userId, ct => _inner.GetAllRunesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllSkillsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllSkillsAsync", userId, ct => _inner.GetAllSkillsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllSpiritBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllSpiritBeastsAsync", userId, ct => _inner.GetAllSpiritBeastsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllSpiritCardsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllSpiritCardsAsync", userId, ct => _inner.GetAllSpiritCardsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllSymbolsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllSymbolsAsync", userId, ct => _inner.GetAllSymbolsAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllTalismansAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllTalismansAsync", userId, ct => _inner.GetAllTalismansAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllTechnologiesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllTechnologiesAsync", userId, ct => _inner.GetAllTechnologiesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllTitlesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllTitlesAsync", userId, ct => _inner.GetAllTitlesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllVehiclesAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllVehiclesAsync", userId, ct => _inner.GetAllVehiclesAsync(userId, ct), cancellationToken);

    public Task<List<UserRealms>> GetAllWeaponsAsync(string userId, CancellationToken cancellationToken = default)
        => GuardUserAsync("userRealms.view.getAllWeaponsAsync", userId, ct => _inner.GetAllWeaponsAsync(userId, ct), cancellationToken);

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
