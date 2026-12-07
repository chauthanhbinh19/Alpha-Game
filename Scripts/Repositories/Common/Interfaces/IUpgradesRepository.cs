using System.Threading.Tasks;

public interface IUpgradesRepository
{
    Task<Upgrades> GetUpgradeByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Upgrades>> InsertUpgradeAsync(Upgrades upgrade);
    Task<DatabaseResponseResultDTO<Upgrades>> UpdateUpgradeAsync(Upgrades upgrade);
}