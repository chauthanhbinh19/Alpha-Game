using System.Threading.Tasks;

public interface IResearchsService
{
    Task<Researchs> GetResearchByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertResearchAsync(ResearchCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateResearchAsync(ResearchUpdateDTO dto);
}