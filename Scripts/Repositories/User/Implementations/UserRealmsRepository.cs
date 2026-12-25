using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

public class UserRealmsRepository : IUserRealmsRepository
{
    // Whitelist giúp đảm bảo tên bảng/cột từ mapping chỉ nằm trong tập hợp hợp lệ
    private static readonly HashSet<string> AllowedTables = new(StringComparer.OrdinalIgnoreCase)
    {
        DataBaseConstants.Table.USER_ACHIEVEMENTS_REALM,
        DataBaseConstants.Table.USER_ALCHEMIES_REALM,
        DataBaseConstants.Table.USER_ARCHITECTURES_REALM,
        DataBaseConstants.Table.USER_ARTIFACTS_REALM,
        DataBaseConstants.Table.USER_ARTWORKS_REALM,
        DataBaseConstants.Table.USER_AVATARS_REALM,
        DataBaseConstants.Table.USER_BADGES_REALM,
        DataBaseConstants.Table.USER_BEVERAGES_REALM,
        DataBaseConstants.Table.USER_BOOKS_REALM,
        DataBaseConstants.Table.USER_BORDERS_REALM,
        DataBaseConstants.Table.USER_BUILDINGS_REALM,
        DataBaseConstants.Table.USER_CARD_ADMIRALS_REALM,
        DataBaseConstants.Table.USER_CARD_CAPTAINS_REALM,
        DataBaseConstants.Table.USER_CARD_COLONELS_REALM,
        DataBaseConstants.Table.USER_CARD_GENERALS_REALM,
        DataBaseConstants.Table.USER_CARD_HEROES_REALM,
        DataBaseConstants.Table.USER_CARD_LIVES_REALM,
        DataBaseConstants.Table.USER_CARD_MILITARIES_REALM,
        DataBaseConstants.Table.USER_CARD_MONSTERS_REALM,
        DataBaseConstants.Table.USER_CARD_SOLDIERS_REALM,
        DataBaseConstants.Table.USER_CARD_SPELLS_REALM,
        DataBaseConstants.Table.USER_COLLABORATION_EQUIPMENTS_REALM,
        DataBaseConstants.Table.USER_COLLABORATIONS_REALM,
        DataBaseConstants.Table.USER_CORES_REALM,
        DataBaseConstants.Table.USER_EMOJIS_REALM,
        DataBaseConstants.Table.USER_EQUIPMENTS_REALM,
        DataBaseConstants.Table.USER_FASHIONS_REALM,
        DataBaseConstants.Table.USER_FOODS_REALM,
        DataBaseConstants.Table.USER_FORGES_REALM,
        DataBaseConstants.Table.USER_FURNITURES_REALM,
        DataBaseConstants.Table.USER_MAGIC_FORMATION_CIRCLES_REALM,
        DataBaseConstants.Table.USER_MECHA_BEASTS_REALM,
        DataBaseConstants.Table.USER_MEDALS_REALM,
        DataBaseConstants.Table.USER_OUTFITS_REALM,
        DataBaseConstants.Table.USER_PETS_REALM,
        DataBaseConstants.Table.USER_PLANTS_REALM,
        DataBaseConstants.Table.USER_PUPPETS_REALM,
        DataBaseConstants.Table.USER_RELICS_REALM,
        DataBaseConstants.Table.USER_ROBOTS_REALM,
        DataBaseConstants.Table.USER_RUNES_REALM,
        DataBaseConstants.Table.USER_SKILLS_REALM,
        DataBaseConstants.Table.USER_SPIRIT_BEASTS_REALM,
        DataBaseConstants.Table.USER_SPIRIT_CARDS_REALM,
        DataBaseConstants.Table.USER_SYMBOLS_REALM,
        DataBaseConstants.Table.USER_TALISMANS_REALM,
        DataBaseConstants.Table.USER_TECHNOLOGIES_REALM,
        DataBaseConstants.Table.USER_TITLES_REALM,
        DataBaseConstants.Table.USER_VEHICLES_REALM,
        DataBaseConstants.Table.USER_WEAPONS_REALM
    };

    private static readonly HashSet<string> AllowedColumns = new(StringComparer.OrdinalIgnoreCase)
    {
        DataBaseConstants.Column.USER_ACHIEVEMENT_ID,
        DataBaseConstants.Column.USER_ALCHEMY_ID,
        DataBaseConstants.Column.USER_ARCHITECTURE_ID,
        DataBaseConstants.Column.USER_ARTIFACT_ID,
        DataBaseConstants.Column.USER_ARTWORK_ID,
        DataBaseConstants.Column.USER_AVATAR_ID,
        DataBaseConstants.Column.USER_BADGE_ID,
        DataBaseConstants.Column.USER_BEVERAGE_ID,
        DataBaseConstants.Column.USER_BOOK_ID,
        DataBaseConstants.Column.USER_BORDER_ID,
        DataBaseConstants.Column.USER_BUILDING_ID,
        DataBaseConstants.Column.USER_CARD_ADMIRAL_ID,
        DataBaseConstants.Column.USER_CARD_CAPTAIN_ID,
        DataBaseConstants.Column.USER_CARD_COLONEL_ID,
        DataBaseConstants.Column.USER_CARD_GENERAL_ID,
        DataBaseConstants.Column.USER_CARD_HERO_ID,
        DataBaseConstants.Column.USER_CARD_LIFE_ID,
        DataBaseConstants.Column.USER_CARD_MILITARY_ID,
        DataBaseConstants.Column.USER_CARD_MONSTER_ID,
        DataBaseConstants.Column.USER_CARD_SOLDIER_ID,
        DataBaseConstants.Column.USER_CARD_SPELL_ID,
        DataBaseConstants.Column.USER_COLLABORATION_EQUIPMENT_ID,
        DataBaseConstants.Column.USER_COLLABORATION_ID,
        DataBaseConstants.Column.USER_CORE_ID,
        DataBaseConstants.Column.USER_EMOJI_ID,
        DataBaseConstants.Column.USER_EQUIPMENT_ID,
        DataBaseConstants.Column.USER_FASHION_ID,
        DataBaseConstants.Column.USER_FOOD_ID,
        DataBaseConstants.Column.USER_FORGE_ID,
        DataBaseConstants.Column.USER_FURNITURE_ID,
        DataBaseConstants.Column.USER_ITEM_ID,
        DataBaseConstants.Column.USER_MAGIC_FORMATION_CIRCLE_ID,
        DataBaseConstants.Column.USER_MECHA_BEAST_ID,
        DataBaseConstants.Column.USER_MEDAL_ID,
        DataBaseConstants.Column.USER_OUTFIT_ID,
        DataBaseConstants.Column.USER_PET_ID,
        DataBaseConstants.Column.USER_PLANT_ID,
        DataBaseConstants.Column.USER_PUPPET_ID,
        DataBaseConstants.Column.USER_RELIC_ID,
        DataBaseConstants.Column.USER_ROBOT_ID,
        DataBaseConstants.Column.USER_RUNE_ID,
        DataBaseConstants.Column.USER_SKILL_ID,
        DataBaseConstants.Column.USER_SPIRIT_BEAST_ID,
        DataBaseConstants.Column.USER_SPIRIT_CARD_ID,
        DataBaseConstants.Column.USER_SYMBOL_ID,
        DataBaseConstants.Column.USER_TALISMAN_ID,
        DataBaseConstants.Column.USER_TECHNOLOGY_ID,
        DataBaseConstants.Column.USER_TITLE_ID,
        DataBaseConstants.Column.USER_VEHICLE_ID,
        DataBaseConstants.Column.USER_WEAPON_ID
    };

    public async Task<List<UserRealms>> GetAllAsync(
    string userId,
    string objectType,
    CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("userId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(objectType))
            throw new ArgumentException("objectType is required.", nameof(objectType));

        string connectionString = DatabaseConfig.ConnectionString;
        string tableName = DatabaseHelper.GetUserRealmTableNameByObjectType(objectType);
        string objectColumnName = DatabaseHelper.GetUserIdColumnNameByObjectType(objectType);

        if (!AllowedTables.Contains(tableName))
            throw new InvalidOperationException($"Unsupported realm table: {tableName}");
        if (!AllowedColumns.Contains(objectColumnName))
            throw new InvalidOperationException($"Unsupported object column: {objectColumnName}");

        string sql = $@"
    SELECT
        id,
        user_id,
        `{objectColumnName}` AS object_id,
        v_realm_path_id,
        v_realm_branch_id,
        v_realm_step_id,
        v_realm_ascension_id,
        v_realm_major_id,
        s_realm_path_id,
        s_realm_branch_id,
        s_realm_step_id,
        s_realm_ascension_id,
        s_realm_major_id,
        a_realm_path_id,
        a_realm_branch_id,
        a_realm_step_id,
        a_realm_ascension_id,
        a_realm_major_id,
        v_current_experience,
        s_current_experience,
        a_current_experience
    FROM `{tableName}`
    WHERE user_id = @userId;";

        var results = new List<UserRealms>();

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.VarChar, 36).Value = userId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        int ordId = reader.GetOrdinal("id");
        int ordUserId = reader.GetOrdinal("user_id");
        int ordObjectId = reader.GetOrdinal("object_id");
        int ordVPath = reader.GetOrdinal("v_realm_path_id");
        int ordVBranch = reader.GetOrdinal("v_realm_branch_id");
        int ordVStep = reader.GetOrdinal("v_realm_step_id");
        int ordVAsc = reader.GetOrdinal("v_realm_ascension_id");
        int ordVMajor = reader.GetOrdinal("v_realm_major_id");
        int ordSPath = reader.GetOrdinal("s_realm_path_id");
        int ordSBranch = reader.GetOrdinal("s_realm_branch_id");
        int ordSStep = reader.GetOrdinal("s_realm_step_id");
        int ordSAsc = reader.GetOrdinal("s_realm_ascension_id");
        int ordSMajor = reader.GetOrdinal("s_realm_major_id");
        int ordAPath = reader.GetOrdinal("a_realm_path_id");
        int ordABranch = reader.GetOrdinal("a_realm_branch_id");
        int ordAStep = reader.GetOrdinal("a_realm_step_id");
        int ordAAsc = reader.GetOrdinal("a_realm_ascension_id");
        int ordAMajor = reader.GetOrdinal("a_realm_major_id");
        int ordVExp = reader.GetOrdinal("v_current_experience");
        int ordSExp = reader.GetOrdinal("s_current_experience");
        int ordAExp = reader.GetOrdinal("a_current_experience");

        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new UserRealms
            {
                Id = reader.IsDBNull(ordId) ? null : reader.GetString(ordId),
                UserId = reader.IsDBNull(ordUserId) ? null : reader.GetString(ordUserId),
                ObjectId = reader.IsDBNull(ordObjectId) ? null : reader.GetString(ordObjectId),
                VRealmPathId = reader.IsDBNull(ordVPath) ? 0 : reader.GetInt32(ordVPath),
                VRealmBranchId = reader.IsDBNull(ordVBranch) ? 0 : reader.GetInt32(ordVBranch),
                VRealmStepId = reader.IsDBNull(ordVStep) ? 0 : reader.GetInt32(ordVStep),
                VRealmAscensionId = reader.IsDBNull(ordVAsc) ? 0 : reader.GetInt32(ordVAsc),
                VRealmMajorId = reader.IsDBNull(ordVMajor) ? 0 : reader.GetInt32(ordVMajor),
                SRealmPathId = reader.IsDBNull(ordSPath) ? 0 : reader.GetInt32(ordSPath),
                SRealmBranchId = reader.IsDBNull(ordSBranch) ? 0 : reader.GetInt32(ordSBranch),
                SRealmStepId = reader.IsDBNull(ordSStep) ? 0 : reader.GetInt32(ordSStep),
                SRealmAscensionId = reader.IsDBNull(ordSAsc) ? 0 : reader.GetInt32(ordSAsc),
                SRealmMajorId = reader.IsDBNull(ordSMajor) ? 0 : reader.GetInt32(ordSMajor),
                ARealmPathId = reader.IsDBNull(ordAPath) ? 0 : reader.GetInt32(ordAPath),
                ARealmBranchId = reader.IsDBNull(ordABranch) ? 0 : reader.GetInt32(ordABranch),
                ARealmStepId = reader.IsDBNull(ordAStep) ? 0 : reader.GetInt32(ordAStep),
                ARealmAscensionId = reader.IsDBNull(ordAAsc) ? 0 : reader.GetInt32(ordAAsc),
                ARealmMajorId = reader.IsDBNull(ordAMajor) ? 0 : reader.GetInt32(ordAMajor),
                VCurrentExperience = reader.IsDBNull(ordVExp) ? 0 : reader.GetInt64(ordVExp),
                SCurrentExperience = reader.IsDBNull(ordSExp) ? 0 : reader.GetInt64(ordSExp),
                ACurrentExperience = reader.IsDBNull(ordAExp) ? 0 : reader.GetInt64(ordAExp)
            });
        }

        return results;
    }

    public async Task<UserRealmsDTO> SumAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("userId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(objectType))
            throw new ArgumentException("objectType is required.", nameof(objectType));

        string connectionString = DatabaseConfig.ConnectionString;
        string tableName = DatabaseHelper.GetUserRealmTableNameByObjectType(objectType);
        string objectColumnName = DatabaseHelper.GetUserIdColumnNameByObjectType(objectType);

        if (!AllowedTables.Contains(tableName))
            throw new InvalidOperationException($"Unsupported realm table: {tableName}");
        if (!AllowedColumns.Contains(objectColumnName))
            throw new InvalidOperationException($"Unsupported object column: {objectColumnName}");

        // Lưu ý: nếu bảng có cột objectColumnName (vd user_card_hero_id) thì có thể dùng ở JOIN/FILTER mở rộng
        string sql = $@"
        SELECT
            COALESCE(SUM(
                COALESCE(vp.stat_multiplier, 1) * COALESCE(vb.stat_multiplier, 1) *
                COALESCE(vs.stat_multiplier, 1) * COALESCE(va.stat_multiplier, 1) *
                COALESCE(vm.stat_multiplier, 1)
            ), 1) AS sum_v_stat_mult,

            COALESCE(SUM(
                COALESCE(sp.stat_multiplier, 1) * COALESCE(sb.stat_multiplier, 1) *
                COALESCE(ss.stat_multiplier, 1) * COALESCE(sa.stat_multiplier, 1) *
                COALESCE(sm.stat_multiplier, 1)
            ), 1) AS sum_s_stat_mult,

            COALESCE(SUM(
                COALESCE(ap.stat_multiplier, 1) * COALESCE(ab.stat_multiplier, 1) *
                COALESCE(as_t.stat_multiplier, 1) * COALESCE(aa.stat_multiplier, 1) *
                COALESCE(am.stat_multiplier, 1)
            ), 1) AS sum_a_stat_mult,

            COALESCE(SUM(
                COALESCE(r.v_current_experience, 0) *
                COALESCE(vp.exp_multiplier, 1) * COALESCE(vb.exp_multiplier, 1) *
                COALESCE(vs.exp_multiplier, 1) * COALESCE(va.exp_multiplier, 1) *
                COALESCE(vm.exp_multiplier, 1)
            ), 0) AS sum_v_weighted_exp,

            COALESCE(SUM(
                COALESCE(r.s_current_experience, 0) *
                COALESCE(sp.exp_multiplier, 1) * COALESCE(sb.exp_multiplier, 1) *
                COALESCE(ss.exp_multiplier, 1) * COALESCE(sa.exp_multiplier, 1) *
                COALESCE(sm.exp_multiplier, 1)
            ), 0) AS sum_s_weighted_exp,

            COALESCE(SUM(
                COALESCE(r.a_current_experience, 0) *
                COALESCE(ap.exp_multiplier, 1) * COALESCE(ab.exp_multiplier, 1) *
                COALESCE(as_t.exp_multiplier, 1) * COALESCE(aa.exp_multiplier, 1) *
                COALESCE(am.exp_multiplier, 1)
            ), 0) AS sum_a_weighted_exp
        FROM `{tableName}` r
        LEFT JOIN `realm_paths` vp ON vp.id = r.v_realm_path_id
        LEFT JOIN `realm_branches` vb ON vb.id = r.v_realm_branch_id
        LEFT JOIN `realm_steps` vs ON vs.id = r.v_realm_step_id
        LEFT JOIN `realm_ascensions` va ON va.id = r.v_realm_ascension_id
        LEFT JOIN `realm_majors` vm ON vm.id = r.v_realm_major_id

        LEFT JOIN `realm_paths` sp ON sp.id = r.s_realm_path_id
        LEFT JOIN `realm_branches` sb ON sb.id = r.s_realm_branch_id
        LEFT JOIN `realm_steps` ss ON ss.id = r.s_realm_step_id
        LEFT JOIN `realm_ascensions` sa ON sa.id = r.s_realm_ascension_id
        LEFT JOIN `realm_majors` sm ON sm.id = r.s_realm_major_id

        LEFT JOIN `realm_paths` ap ON ap.id = r.a_realm_path_id
        LEFT JOIN `realm_branches` ab ON ab.id = r.a_realm_branch_id
        LEFT JOIN `realm_steps` as_t ON as_t.id = r.a_realm_step_id
        LEFT JOIN `realm_ascensions` aa ON aa.id = r.a_realm_ascension_id
        LEFT JOIN `realm_majors` am ON am.id = r.a_realm_major_id
        WHERE r.user_id = @userId;";

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new MySqlCommand(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.VarChar, 36).Value = userId;

        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return new UserRealmsDTO
            {
                UserId = userId,
                ObjectType = objectType,
                SumVStatMultiplier = 1,
                SumSStatMultiplier = 1,
                SumAStatMultiplier = 1
            };
        }

        return new UserRealmsDTO
        {
            UserId = userId,
            ObjectType = objectType,
            SumVStatMultiplier = reader.IsDBNull(0) ? 1 : reader.GetDouble(0),
            SumSStatMultiplier = reader.IsDBNull(1) ? 1 : reader.GetDouble(1),
            SumAStatMultiplier = reader.IsDBNull(2) ? 1 : reader.GetDouble(2),
            SumVWeightedExp = reader.IsDBNull(3) ? 0 : reader.GetDouble(3),
            SumSWeightedExp = reader.IsDBNull(4) ? 0 : reader.GetDouble(4),
            SumAWeightedExp = reader.IsDBNull(5) ? 0 : reader.GetDouble(5)
        };
    }
}
