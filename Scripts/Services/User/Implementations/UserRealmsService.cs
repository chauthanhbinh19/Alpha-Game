using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public sealed class UserRealmsService : IUserRealmsService
{
    private readonly IUserRealmsRepository _userRealmsRepository;

    public UserRealmsService(IUserRealmsRepository userRealmsRepository)
    {
        _userRealmsRepository = userRealmsRepository;
    }

    public static IUserRealmsService Create() => ServiceContainer.GetService<IUserRealmsService>();

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateAsync(string userId, string objectType, string objectId, string realmType, uint pathId, uint branchId, uint stepId, uint ascensionId, uint majorId, List<RecipeItemDetailDTO> totalDeductions)
        => _userRealmsRepository.InsertOrUpdateAsync(userId, objectType, objectId, realmType, pathId, branchId, stepId, ascensionId, majorId, totalDeductions);

    public Task<List<UserRealms>> GetAllAchievementsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ACHIEVEMENTS, cancellationToken);

    public Task<List<UserRealms>> GetAllAlchemiesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ALCHEMIES, cancellationToken);

    public Task<List<UserRealms>> GetAllArchitecturesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ARCHITECTURES, cancellationToken);

    public Task<List<UserRealms>> GetAllArtifactsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ARTIFACTS, cancellationToken);

    public Task<List<UserRealms>> GetAllArtworksAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ARTWORKS, cancellationToken);

    public Task<List<UserRealms>> GetAllAvatarsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.AVATARS, cancellationToken);

    public Task<List<UserRealms>> GetAllBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.BADGES, cancellationToken);

    public Task<List<UserRealms>> GetAllBeveragesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.BEVERAGES, cancellationToken);

    public Task<List<UserRealms>> GetAllBooksAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.BOOKS, cancellationToken);

    public Task<List<UserRealms>> GetAllBordersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.BORDERS, cancellationToken);

    public Task<List<UserRealms>> GetAllBuildingsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.BUILDINGS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardAdmiralsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_ADMIRALS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardCaptainsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_CAPTAINS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardColonelsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_COLONELS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardGeneralsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_GENERALS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardHeroesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_HEROES, cancellationToken);

    public Task<List<UserRealms>> GetAllCardLivesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_LIVES, cancellationToken);

    public Task<List<UserRealms>> GetAllCardMilitariesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_MILITARIES, cancellationToken);

    public Task<List<UserRealms>> GetAllCardMonstersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_MONSTERS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardSoldiersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_SOLDIERS, cancellationToken);

    public Task<List<UserRealms>> GetAllCardSpellsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CARD_SPELLS, cancellationToken);

    public Task<List<UserRealms>> GetAllCollaborationEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, cancellationToken);

    public Task<List<UserRealms>> GetAllCollaborationsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.COLLABORATIONS, cancellationToken);

    public Task<List<UserRealms>> GetAllCoresAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.CORES, cancellationToken);

    public Task<List<UserRealms>> GetAllEmojisAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.EMOJIS, cancellationToken);

    public Task<List<UserRealms>> GetAllEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.EQUIPMENTS, cancellationToken);

    public Task<List<UserRealms>> GetAllFashionsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.FASHIONS, cancellationToken);

    public Task<List<UserRealms>> GetAllFoodsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.FOODS, cancellationToken);

    public Task<List<UserRealms>> GetAllForgesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.FORGES, cancellationToken);

    public Task<List<UserRealms>> GetAllFurnituresAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.FURNITURES, cancellationToken);

    public Task<List<UserRealms>> GetAllItemsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ITEMS, cancellationToken);

    public Task<List<UserRealms>> GetAllMagicFormationCirclesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, cancellationToken);

    public Task<List<UserRealms>> GetAllMechaBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.MECHA_BEASTS, cancellationToken);

    public Task<List<UserRealms>> GetAllMedalsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.MEDALS, cancellationToken);

    public Task<List<UserRealms>> GetAllOutfitsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.OUTFITS, cancellationToken);

    public Task<List<UserRealms>> GetAllPetsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.PETS, cancellationToken);

    public Task<List<UserRealms>> GetAllPlantsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.PLANTS, cancellationToken);

    public Task<List<UserRealms>> GetAllPuppetsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.PUPPETS, cancellationToken);

    public Task<List<UserRealms>> GetAllRelicsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.RELICS, cancellationToken);

    public Task<List<UserRealms>> GetAllRobotsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.ROBOTS, cancellationToken);

    public Task<List<UserRealms>> GetAllRunesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.RUNES, cancellationToken);

    public Task<List<UserRealms>> GetAllSkillsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.SKILLS, cancellationToken);

    public Task<List<UserRealms>> GetAllSpiritBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.SPIRIT_BEASTS, cancellationToken);

    public Task<List<UserRealms>> GetAllSpiritCardsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.SPIRIT_CARDS, cancellationToken);

    public Task<List<UserRealms>> GetAllSymbolsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.SYMBOLS, cancellationToken);

    public Task<List<UserRealms>> GetAllTalismansAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.TALISMANS, cancellationToken);

    public Task<List<UserRealms>> GetAllTechnologiesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.TECHNOLOGIES, cancellationToken);

    public Task<List<UserRealms>> GetAllTitlesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.TITLES, cancellationToken);

    public Task<List<UserRealms>> GetAllVehiclesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.VEHICLES, cancellationToken);

    public Task<List<UserRealms>> GetAllWeaponsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.GetAllAsync(userId, AppConstants.ObjectType.WEAPONS, cancellationToken);

    public Task<UserRealmsDTO> SumAchievementsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ACHIEVEMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumAlchemiesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ALCHEMIES, cancellationToken);

    public Task<UserRealmsDTO> SumArchitecturesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ARCHITECTURES, cancellationToken);

    public Task<UserRealmsDTO> SumArtifactsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ARTIFACTS, cancellationToken);

    public Task<UserRealmsDTO> SumArtworksAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ARTWORKS, cancellationToken);

    public Task<UserRealmsDTO> SumAvatarsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.AVATARS, cancellationToken);

    public Task<UserRealmsDTO> SumBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.BADGES, cancellationToken);

    public Task<UserRealmsDTO> SumBeveragesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.BEVERAGES, cancellationToken);

    public Task<UserRealmsDTO> SumBooksAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.BOOKS, cancellationToken);

    public Task<UserRealmsDTO> SumBordersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.BORDERS, cancellationToken);

    public Task<UserRealmsDTO> SumBuildingsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.BUILDINGS, cancellationToken);

    public Task<UserRealmsDTO> SumCardAdmiralsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_ADMIRALS, cancellationToken);

    public Task<UserRealmsDTO> SumCardCaptainsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_CAPTAINS, cancellationToken);

    public Task<UserRealmsDTO> SumCardColonelsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_COLONELS, cancellationToken);

    public Task<UserRealmsDTO> SumCardGeneralsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_GENERALS, cancellationToken);

    public Task<UserRealmsDTO> SumCardHeroesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_HEROES, cancellationToken);

    public Task<UserRealmsDTO> SumCardLivesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_LIVES, cancellationToken);

    public Task<UserRealmsDTO> SumCardMilitariesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_MILITARIES, cancellationToken);

    public Task<UserRealmsDTO> SumCardMonstersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_MONSTERS, cancellationToken);

    public Task<UserRealmsDTO> SumCardSoldiersAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_SOLDIERS, cancellationToken);

    public Task<UserRealmsDTO> SumCardSpellsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CARD_SPELLS, cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.COLLABORATIONS, cancellationToken);

    public Task<UserRealmsDTO> SumCoresAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.CORES, cancellationToken);

    public Task<UserRealmsDTO> SumEmojisAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.EMOJIS, cancellationToken);

    public Task<UserRealmsDTO> SumEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.EQUIPMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumFashionsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.FASHIONS, cancellationToken);

    public Task<UserRealmsDTO> SumFoodsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.FOODS, cancellationToken);

    public Task<UserRealmsDTO> SumForgesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.FORGES, cancellationToken);

    public Task<UserRealmsDTO> SumFurnituresAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.FURNITURES, cancellationToken);

    public Task<UserRealmsDTO> SumItemsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ITEMS, cancellationToken);

    public Task<UserRealmsDTO> SumMagicFormationCirclesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, cancellationToken);

    public Task<UserRealmsDTO> SumMechaBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.MECHA_BEASTS, cancellationToken);

    public Task<UserRealmsDTO> SumMedalsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.MEDALS, cancellationToken);

    public Task<UserRealmsDTO> SumOutfitsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.OUTFITS, cancellationToken);

    public Task<UserRealmsDTO> SumPetsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.PETS, cancellationToken);

    public Task<UserRealmsDTO> SumPlantsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.PLANTS, cancellationToken);

    public Task<UserRealmsDTO> SumPuppetsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.PUPPETS, cancellationToken);

    public Task<UserRealmsDTO> SumRelicsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.RELICS, cancellationToken);

    public Task<UserRealmsDTO> SumRobotsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.ROBOTS, cancellationToken);

    public Task<UserRealmsDTO> SumRunesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.RUNES, cancellationToken);

    public Task<UserRealmsDTO> SumSkillsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.SKILLS, cancellationToken);

    public Task<UserRealmsDTO> SumSpiritBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.SPIRIT_BEASTS, cancellationToken);

    public Task<UserRealmsDTO> SumSpiritCardsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.SPIRIT_CARDS, cancellationToken);

    public Task<UserRealmsDTO> SumSymbolsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.SYMBOLS, cancellationToken);

    public Task<UserRealmsDTO> SumTalismansAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.TALISMANS, cancellationToken);

    public Task<UserRealmsDTO> SumTechnologiesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.TECHNOLOGIES, cancellationToken);

    public Task<UserRealmsDTO> SumTitlesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.TITLES, cancellationToken);

    public Task<UserRealmsDTO> SumVehiclesAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.VEHICLES, cancellationToken);

    public Task<UserRealmsDTO> SumWeaponsAsync(string userId, CancellationToken cancellationToken = default)
        => _userRealmsRepository.SumAsync(userId, AppConstants.ObjectType.WEAPONS, cancellationToken);
}