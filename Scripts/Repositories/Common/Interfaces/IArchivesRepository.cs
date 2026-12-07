using System.Threading.Tasks;

public interface IArchivesRepository
{
    Task<Archives> GetArchiveByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Archives>> InsertArchiveAsync(Archives archive);
    Task<DatabaseResponseResultDTO<Archives>> UpdateArchiveAsync(Archives archive);
}