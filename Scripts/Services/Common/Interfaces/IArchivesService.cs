using System.Threading.Tasks;

public interface IArchivesService
{
    Task<Archives> GetArchiveByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertArchiveAsync(ArchiveCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateArchiveAsync(ArchiveUpdateDTO dto);
}