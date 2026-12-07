using System.Threading.Tasks;

public interface IPrimordialImprintsRepository
{
    Task<PrimordialImprints> GetPrimordialImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<PrimordialImprints>> InsertPrimordialImprintAsync(PrimordialImprints hisn);
    Task<DatabaseResponseResultDTO<PrimordialImprints>> UpdatePrimordialImprintAsync(PrimordialImprints hisn);
}