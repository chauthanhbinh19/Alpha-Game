using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArtifactsService
{
    Task<List<string>> GetUniqueArtifactsIdAsync();
    Task<List<Artifacts>> GetArtifactsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Artifacts>> GetArtifactsSimpleAsync();
    Task<List<Artifacts>> GetArtifactsWithoutLimitAsync();
    Task<int> GetArtifactsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertArtifactAsync(ArtifactCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateArtifactAsync(ArtifactUpdateDTO dto);
    Task<bool> IsArtifactDeletedOrInactiveAsync(string id);
    Task<List<Artifacts>> GetArtifactsWithPriceAsync(int pageSize, int offset);
    Task<int> GetArtifactsWithPriceCountAsync();
    Task<Artifacts> GetArtifactByIdAsync(string Id);
    Task<Artifacts> SumPowerArtifactsPercentAsync(string userId);
}
