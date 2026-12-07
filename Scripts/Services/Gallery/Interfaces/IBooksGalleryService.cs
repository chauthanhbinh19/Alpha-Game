using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBooksGalleryService
{
    Task<List<Books>> GetBooksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetBooksCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertBookGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBookGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBooksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBookGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBookGalleryAsync(string userId, string bookId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBooksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchBooksGalleryAsync(string userId, List<Books> books);
    Task<Books> GetBookCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBookGalleryPowerAsync(string userId, string Id);
    Task<Books> SumPowerBooksGalleryAsync(string userId);
}