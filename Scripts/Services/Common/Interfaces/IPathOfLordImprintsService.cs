using System.Threading.Tasks;

public interface IPathOfLordImprintsService
{
    Task<PathOfLordImprints> GetPathOfLordImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertPathOfLordImprintAsync(PathOfLordImprintCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdatePathOfLordImprintAsync(PathOfLordImprintUpdateDTO dto);
}