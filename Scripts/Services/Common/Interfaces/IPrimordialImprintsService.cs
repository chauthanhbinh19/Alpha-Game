using System.Threading.Tasks;

public interface IPrimordialImprintsService
{
    Task<PrimordialImprints> GetPrimordialImprintByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertPrimordialImprintAsync(PrimordialImprintCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdatePrimordialImprintAsync(PrimordialImprintUpdateDTO dto);
}