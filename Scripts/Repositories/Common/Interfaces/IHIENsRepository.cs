using System.Threading.Tasks;

public interface IHIENsRepository
{
    Task<HIENs> GetHIENByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HIENs>> InsertHIENAsync(HIENs hien);
    Task<DatabaseResponseResultDTO<HIENs>> UpdateHIENAsync(HIENs hien);
}