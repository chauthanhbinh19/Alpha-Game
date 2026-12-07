using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserSpiritCardsRepository
{
    Task<List<SpiritCards>> GetUserSpiritCardsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserSpiritCardsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<SpiritCards>> InsertOrUpdateUserSpiritCardAsync(string userId, SpiritCards spiritCard);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<SpiritCards>>> InsertOrUpdateUserSpiritCardsBatchAsync(string userId, List<SpiritCards> spiritCards);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardLevelAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardStarAsync(string userId, SpiritCards spiritCard);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardQuantityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardAffinityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions);
    Task<SpiritCards> GetUserSpiritCardByIdAsync(string userId, string Id);
    Task<SpiritCards> SumPowerUserSpiritCardsAsync(string userId);
}