using System.Threading.Tasks;

public interface IPathOfLordImprintsRepository
{
    Task<PathOfLordImprints> GetPathOfLordImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<PathOfLordImprints>> InsertPathOfLordImprintAsync(PathOfLordImprints hisn);
    Task<DatabaseResponseResultDTO<PathOfLordImprints>> UpdatePathOfLordImprintAsync(PathOfLordImprints hisn);
}