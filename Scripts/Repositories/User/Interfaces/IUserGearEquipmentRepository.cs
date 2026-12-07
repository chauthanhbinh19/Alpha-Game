using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserGearEquipmentRepository
{
    Task<List<UserGearEquipment>> GetUserGearEquipmentAsync(string userId);
    
    Task<DatabaseResponseResultDTO<UserGearEquipment>> InsertOrUpdateUserGearEquipmentAsync(string userId, int numberOfGear);
    
    Task<DatabaseResponseResultDTO<UserGearEquipmentDetail>> InsertOrUpdateUserGearEquipmentDetailAsync(string userId, int numberOfGear, string equipmentId, int position);

    // Các hàm InsertOrUpdate cho từng loại Card Gear Equipment
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateHeroGearEquipmentAsync(string userId, string cardHeroId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateCaptainGearEquipmentAsync(string userId, string cardCaptainId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateColonelGearEquipmentAsync(string userId, string cardColonelId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateGeneralGearEquipmentAsync(string userId, string cardGeneralId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateAdmiralGearEquipmentAsync(string userId, string cardAdmiralId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateMonsterGearEquipmentAsync(string userId, string cardMonsterId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateMilitaryGearEquipmentAsync(string userId, string cardMilitaryId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateSoldierGearEquipmentAsync(string userId, string cardSoldierId, int numberOfGear);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateSpellGearEquipmentAsync(string userId, string cardSpellId, int numberOfGear);
}