using System.Threading.Tasks;

public interface IPathOfLordImprintsService
{
    Task<PathOfLordImprints> GetPathOfLordImprintByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertPathOfLordImprintAsync(PathOfLordImprintCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdatePathOfLordImprintAsync(PathOfLordImprintUpdateDTO dto);
}