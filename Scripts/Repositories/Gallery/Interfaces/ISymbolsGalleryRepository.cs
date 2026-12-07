using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISymbolsGalleryRepository
{
    Task<List<Symbols>> GetSymbolsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSymbolsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Symbols>> InsertSymbolGalleryAsync(string userId, string Id, Symbols SymbolFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSymbolGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSymbolsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarSymbolGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarSymbolGalleryAsync(string userId, string symbolId);
    Task<DatabaseResponseResultDTO<List<(string SymbolId, double CurrentStar)>>> UpdateBatchCurrentStarSymbolsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Symbols>>> InsertBatchSymbolsGalleryAsync(string userId, List<Symbols> symbols);
    Task<Symbols> GetSymbolCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSymbolGalleryPowerAsync(string userId, string Id, Symbols SymbolFromDB);
    Task<Symbols> SumPowerSymbolsGalleryAsync(string userId);
}