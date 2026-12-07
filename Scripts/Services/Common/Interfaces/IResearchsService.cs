using System.Threading.Tasks;

public interface IResearchsService
{
    Task<Researchs> GetResearchByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertResearchAsync(ResearchCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateResearchAsync(ResearchUpdateDTO dto);
}