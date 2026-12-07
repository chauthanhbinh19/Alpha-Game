using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArtifactsRepository
{
    Task<List<string>> GetUniqueArtifactsIdAsync();
    Task<List<Artifacts>> GetArtifactsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Artifacts>> GetArtifactsSimpleAsync();
    Task<List<Artifacts>> GetArtifactsWithoutLimitAsync();
    Task<int> GetArtifactsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Artifacts>> InsertArtifactAsync(Artifacts entity);
    Task<DatabaseResponseResultDTO<Artifacts>> UpdateArtifactAsync(Artifacts entity);
    Task<bool> IsArtifactDeletedOrInactiveAsync(string id);
    Task<List<Artifacts>> GetArtifactsWithPriceAsync(int pageSize, int offset);
    Task<int> GetArtifactsWithPriceCountAsync();
    Task<Artifacts> GetArtifactByIdAsync(string Id);
    Task<Artifacts> SumPowerArtifactsPercentAsync(string userId);
}
