using System.Collections.Generic;
using System.Threading.Tasks;

public interface IOutfitsService
{
    Task<List<string>> GetUniqueOutfitsTypesAsync();
    Task<List<string>> GetUniqueOutfitsIdAsync();
    Task<List<Outfits>> GetOutfitsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Outfits>> GetOutfitsSimpleAsync();
    Task<List<Outfits>> GetOutfitsWithoutLimitAsync();
    Task<int> GetOutfitsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOutfitAsync(OutfitCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateOutfitAsync(OutfitUpdateDTO dto);
    Task<bool> IsOutfitDeletedOrInactiveAsync(string id);
    Task<List<Outfits>> GetOutfitsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetOutfitsWithPriceCountAsync(string type);
    Task<Outfits> GetOutfitByIdAsync(string id);
    Task<Outfits> SumPowerOutfitsPercentAsync(string userId);
}
