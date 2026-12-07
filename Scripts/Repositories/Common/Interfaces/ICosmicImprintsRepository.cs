using System.Threading.Tasks;

public interface ICosmicImprintsRepository
{
    Task<CosmicImprints> GetCosmicImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<CosmicImprints>> InsertCosmicImprintAsync(CosmicImprints hisn);
    Task<DatabaseResponseResultDTO<CosmicImprints>> UpdateCosmicImprintAsync(CosmicImprints hisn);
}