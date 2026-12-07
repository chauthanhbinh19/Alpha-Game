using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBooksGalleryRepository
{
    Task<List<Books>> GetBooksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetBooksCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Books>> InsertBookGalleryAsync(string userId, string Id, Books BookFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusBookGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBooksGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarBookGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarBookGalleryAsync(string userId, string bookId);
    Task<DatabaseResponseResultDTO<List<(string BookId, double CurrentStar)>>> UpdateBatchCurrentStarBooksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Books>>> InsertBatchBooksGalleryAsync(string userId, List<Books> books);
    Task<Books> GetBookCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBookGalleryPowerAsync(string userId, string Id, Books BookFromDB);
    Task<Books> SumPowerBooksGalleryAsync(string userId);
}