using System.Threading.Tasks;

public interface ICosmicImprintsService
{
    Task<CosmicImprints> GetCosmicImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertCosmicImprintAsync(CosmicImprintCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateCosmicImprintAsync(CosmicImprintUpdateDTO dto);
}