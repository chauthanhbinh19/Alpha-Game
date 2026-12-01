using System.Threading.Tasks;

public interface ICosmicImprintsService
{
    Task<CosmicImprints> GetCosmicImprintByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertCosmicImprintAsync(CosmicImprintCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateCosmicImprintAsync(CosmicImprintUpdateDTO dto);
}