using System.Threading.Tasks;

public interface IResearchsRepository
{
    Task<Researchs> GetResearchByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Researchs>> InsertResearchAsync(Researchs research);
    Task<DatabaseResponseResultDTO<Researchs>> UpdateResearchAsync(Researchs research);
}