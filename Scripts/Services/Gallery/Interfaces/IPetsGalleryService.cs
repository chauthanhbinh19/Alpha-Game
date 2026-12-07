using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPetsGalleryService
{
    Task<List<Pets>> GetPetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetPetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertPetGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPetGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPetGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPetGalleryAsync(string userId, string petId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchPetsGalleryAsync(string userId, List<Pets> pets);
    Task<Pets> GetPetCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePetGalleryPowerAsync(string userId, string Id);
    Task<Pets> SumPowerPetsGalleryAsync(string userId);
}