using System.Threading.Tasks;

public interface IPrimordialImprintsService
{
    Task<PrimordialImprints> GetPrimordialImprintByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertPrimordialImprintAsync(PrimordialImprintCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdatePrimordialImprintAsync(PrimordialImprintUpdateDTO dto);
}