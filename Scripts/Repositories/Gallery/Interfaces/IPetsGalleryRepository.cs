using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPetsGalleryRepository
{
    Task<List<Pets>> GetPetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetPetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Pets>> InsertPetGalleryAsync(string userId, string Id, Pets PetFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPetGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPetsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarPetGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarPetGalleryAsync(string userId, string petId);
    Task<DatabaseResponseResultDTO<List<(string PetId, double CurrentStar)>>> UpdateBatchCurrentStarPetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Pets>>> InsertBatchPetsGalleryAsync(string userId, List<Pets> pets);
    Task<Pets> GetPetCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePetGalleryPowerAsync(string userId, string Id, Pets PetFromDB);
    Task<Pets> SumPowerPetsGalleryAsync(string userId);
}