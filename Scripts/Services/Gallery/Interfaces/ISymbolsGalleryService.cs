using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISymbolsGalleryService
{
    Task<List<Symbols>> GetSymbolsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSymbolsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSymbolGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSymbolGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSymbolsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSymbolGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSymbolGalleryAsync(string userId, string symbolId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSymbolsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchSymbolsGalleryAsync(string userId, List<Symbols> symbols);
    Task<Symbols> GetSymbolCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSymbolGalleryPowerAsync(string userId, string Id);
    Task<Symbols> SumPowerSymbolsGalleryAsync(string userId);
}