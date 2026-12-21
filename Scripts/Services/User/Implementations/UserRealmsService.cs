using System.Threading;
using System.Threading.Tasks;

public sealed class UserRealmsService : IUserRealmsService
{
    private readonly UserRealmsRepository _repository;

    public UserRealmsService(UserRealmsRepository repository)
    {
        _repository = repository;
    }

    public Task<UserRealmsDTO> SumAchievementsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ACHIEVEMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumAlchemiesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ALCHEMIES, cancellationToken);

    public Task<UserRealmsDTO> SumArchitecturesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ARCHITECTURES, cancellationToken);

    public Task<UserRealmsDTO> SumArtifactsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ARTIFACTS, cancellationToken);

    public Task<UserRealmsDTO> SumArtworksAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ARTWORKS, cancellationToken);

    public Task<UserRealmsDTO> SumAvatarsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.AVATARS, cancellationToken);

    public Task<UserRealmsDTO> SumBadgesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.BADGES, cancellationToken);

    public Task<UserRealmsDTO> SumBeveragesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.BEVERAGES, cancellationToken);

    public Task<UserRealmsDTO> SumBooksAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.BOOKS, cancellationToken);

    public Task<UserRealmsDTO> SumBordersAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.BORDERS, cancellationToken);

    public Task<UserRealmsDTO> SumBuildingsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.BUILDINGS, cancellationToken);

    public Task<UserRealmsDTO> SumCardAdmiralsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_ADMIRALS, cancellationToken);

    public Task<UserRealmsDTO> SumCardCaptainsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_CAPTAINS, cancellationToken);

    public Task<UserRealmsDTO> SumCardColonelsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_COLONELS, cancellationToken);

    public Task<UserRealmsDTO> SumCardGeneralsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_GENERALS, cancellationToken);

    public Task<UserRealmsDTO> SumCardHeroesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_HEROES, cancellationToken);

    public Task<UserRealmsDTO> SumCardLivesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_LIVES, cancellationToken);

    public Task<UserRealmsDTO> SumCardMilitariesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_MILITARIES, cancellationToken);

    public Task<UserRealmsDTO> SumCardMonstersAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_MONSTERS, cancellationToken);

    public Task<UserRealmsDTO> SumCardSoldiersAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_SOLDIERS, cancellationToken);

    public Task<UserRealmsDTO> SumCardSpellsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CARD_SPELLS, cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumCollaborationsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.COLLABORATIONS, cancellationToken);

    public Task<UserRealmsDTO> SumCoresAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.CORES, cancellationToken);

    public Task<UserRealmsDTO> SumEmojisAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.EMOJIS, cancellationToken);

    public Task<UserRealmsDTO> SumEquipmentsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.EQUIPMENTS, cancellationToken);

    public Task<UserRealmsDTO> SumFashionsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.FASHIONS, cancellationToken);

    public Task<UserRealmsDTO> SumFoodsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.FOODS, cancellationToken);

    public Task<UserRealmsDTO> SumForgesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.FORGES, cancellationToken);

    public Task<UserRealmsDTO> SumFurnituresAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.FURNITURES, cancellationToken);

    public Task<UserRealmsDTO> SumItemsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ITEMS, cancellationToken);

    public Task<UserRealmsDTO> SumMagicFormationCirclesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, cancellationToken);

    public Task<UserRealmsDTO> SumMechaBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.MECHA_BEASTS, cancellationToken);

    public Task<UserRealmsDTO> SumMedalsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.MEDALS, cancellationToken);

    public Task<UserRealmsDTO> SumOutfitsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.OUTFITS, cancellationToken);

    public Task<UserRealmsDTO> SumPetsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.PETS, cancellationToken);

    public Task<UserRealmsDTO> SumPlantsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.PLANTS, cancellationToken);

    public Task<UserRealmsDTO> SumPuppetsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.PUPPETS, cancellationToken);

    public Task<UserRealmsDTO> SumRelicsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.RELICS, cancellationToken);

    public Task<UserRealmsDTO> SumRobotsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.ROBOTS, cancellationToken);

    public Task<UserRealmsDTO> SumRunesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.RUNES, cancellationToken);

    public Task<UserRealmsDTO> SumSkillsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.SKILLS, cancellationToken);

    public Task<UserRealmsDTO> SumSpiritBeastsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.SPIRIT_BEASTS, cancellationToken);

    public Task<UserRealmsDTO> SumSpiritCardsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.SPIRIT_CARDS, cancellationToken);

    public Task<UserRealmsDTO> SumSymbolsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.SYMBOLS, cancellationToken);

    public Task<UserRealmsDTO> SumTalismansAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.TALISMANS, cancellationToken);

    public Task<UserRealmsDTO> SumTechnologiesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.TECHNOLOGIES, cancellationToken);

    public Task<UserRealmsDTO> SumTitlesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.TITLES, cancellationToken);

    public Task<UserRealmsDTO> SumVehiclesAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.VEHICLES, cancellationToken);

    public Task<UserRealmsDTO> SumWeaponsAsync(string userId, CancellationToken cancellationToken = default)
        => _repository.SumAsync(userId, AppConstants.ObjectType.WEAPONS, cancellationToken);
}
