using System.Threading.Tasks;

public interface IHIDCsRepository
{
    Task<HIDCs> GetHIDCByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HIDCs>> InsertHIDCAsync(HIDCs hidc);
    Task<DatabaseResponseResultDTO<HIDCs>> UpdateHIDCAsync(HIDCs hidc);
}