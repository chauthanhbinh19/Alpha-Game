using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;
using System.Linq;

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
                VRealmPathId = reader.IsDBNull(ordVPath) ? 0 : reader.GetUInt32(ordVPath),
                VRealmBranchId = reader.IsDBNull(ordVBranch) ? 0 : reader.GetUInt32(ordVBranch),
                VRealmStepId = reader.IsDBNull(ordVStep) ? 0 : reader.GetUInt32(ordVStep),
                VRealmAscensionId = reader.IsDBNull(ordVAsc) ? 0 : reader.GetUInt32(ordVAsc),
                VRealmMajorId = reader.IsDBNull(ordVMajor) ? 0 : reader.GetUInt32(ordVMajor),
                SRealmPathId = reader.IsDBNull(ordSPath) ? 0 : reader.GetUInt32(ordSPath),
                SRealmBranchId = reader.IsDBNull(ordSBranch) ? 0 : reader.GetUInt32(ordSBranch),
                SRealmStepId = reader.IsDBNull(ordSStep) ? 0 : reader.GetUInt32(ordSStep),
                SRealmAscensionId = reader.IsDBNull(ordSAsc) ? 0 : reader.GetUInt32(ordSAsc),
                SRealmMajorId = reader.IsDBNull(ordSMajor) ? 0 : reader.GetUInt32(ordSMajor),
                ARealmPathId = reader.IsDBNull(ordAPath) ? 0 : reader.GetUInt32(ordAPath),
                ARealmBranchId = reader.IsDBNull(ordABranch) ? 0 : reader.GetUInt32(ordABranch),
                ARealmStepId = reader.IsDBNull(ordAStep) ? 0 : reader.GetUInt32(ordAStep),
                ARealmAscensionId = reader.IsDBNull(ordAAsc) ? 0 : reader.GetUInt32(ordAAsc),
                ARealmMajorId = reader.IsDBNull(ordAMajor) ? 0 : reader.GetUInt32(ordAMajor),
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

    /// <summary>
    /// Ghi Path, Branch, Step, Ascension, Major trong một lần. id = 0 nghĩa là giữ nguyên.
    /// Path + Branch bắt buộc và chỉ chọn một lần. Ascension cần Step, Major cần Ascension.
    /// </summary>
    // Cần: using System.Linq;
    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateAsync(
        string userId, string objectType, string objectId, string realmType,
        uint pathId, uint branchId, uint stepId, uint ascensionId, uint majorId,
        List<RecipeItemDetailDTO> totalDeductions,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("userId is required.", nameof(userId));
        if (string.IsNullOrWhiteSpace(objectType))
            throw new ArgumentException("objectType is required.", nameof(objectType));
        if (string.IsNullOrWhiteSpace(objectId))
            throw new ArgumentException("objectId is required.", nameof(objectId));
        if (pathId == 0 || branchId == 0)
            throw new ArgumentException("pathId và branchId phải khác 0.");

        string p = realmType switch
        {
            AppConstants.Realm.Type.VITAL => "v",
            AppConstants.Realm.Type.SPIRIT => "s",
            AppConstants.Realm.Type.ARCANE => "a",
            _ => throw new ArgumentException($"Unsupported realmType: {realmType}", nameof(realmType))
        };

        string tableName = DatabaseHelper.GetUserRealmTableNameByObjectType(objectType);
        string objectColumnName = DatabaseHelper.GetUserIdColumnNameByObjectType(objectType);

        if (!AllowedTables.Contains(tableName))
            throw new InvalidOperationException($"Unsupported realm table: {tableName}");
        if (!AllowedColumns.Contains(objectColumnName))
            throw new InvalidOperationException($"Unsupported object column: {objectColumnName}");

        string[] columns =
        {
        $"{p}_realm_path_id", $"{p}_realm_branch_id", $"{p}_realm_step_id",
        $"{p}_realm_ascension_id", $"{p}_realm_major_id"
    };
        uint[] requested = { pathId, branchId, stepId, ascensionId, majorId };
        uint[] current = new uint[columns.Length];
        string[] prefixes = { "v", "s", "a" };

        // Điều kiện: cặp (path, branch) của realm x trùng với cặp đang gửi lên
        string PairMatch(string x) =>
            $"(`{x}_realm_path_id` <=> @pathId AND `{x}_realm_branch_id` <=> @branchId)";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

            void AddKeys(MySqlCommand cmd)
            {
                cmd.Parameters.Add("@userId", MySqlDbType.VarChar, 36).Value = userId;
                cmd.Parameters.Add("@objectId", MySqlDbType.VarChar, 36).Value = objectId;
                cmd.Parameters.Add("@pathId", MySqlDbType.UInt32).Value = pathId;
                cmd.Parameters.Add("@branchId", MySqlDbType.UInt32).Value = branchId;
            }

            // 1. Mỗi vật phẩm chỉ theo 1 Path cho mỗi realmType, nhưng được mở nhiều Branch (mỗi Branch 1 dòng)
            string otherPathSql = $@"
            SELECT id FROM `{tableName}`
            WHERE user_id = @userId AND `{objectColumnName}` = @objectId
              AND `{p}_realm_path_id` <> 0 AND `{p}_realm_path_id` <> @pathId
            LIMIT 1
            FOR UPDATE;";

            await using (var check = new MySqlCommand(otherPathSql, connection, transaction))
            {
                AddKeys(check);
                if (await check.ExecuteScalarAsync(cancellationToken) != null)
                    return DatabaseResponseResultDTO<bool>.Failure("Vật phẩm này đã chọn Path khác.");
            }

            // 2. Tìm và khóa dòng của đúng cặp (pathId, branchId): ưu tiên dòng đã có cặp này ở realm đang nâng,
            //    sau đó tới dòng có cặp này ở realm khác mà cột của realm đang nâng còn trống
            bool exists;
            object rowId = null;

            string emptySlot = $"(COALESCE(`{p}_realm_path_id`, 0) = 0 AND COALESCE(`{p}_realm_branch_id`, 0) = 0)";

            string selectSql = $@"
            SELECT id, {string.Join(", ", columns)}
            FROM `{tableName}`
            WHERE user_id = @userId AND `{objectColumnName}` = @objectId
              AND ({PairMatch(p)} OR ({emptySlot} AND ({string.Join(" OR ", prefixes.Select(PairMatch))})))
            ORDER BY {PairMatch(p)} DESC
            LIMIT 1
            FOR UPDATE;";

            await using (var select = new MySqlCommand(selectSql, connection, transaction))
            {
                AddKeys(select);
                await using var reader = await select.ExecuteReaderAsync(cancellationToken);
                exists = await reader.ReadAsync(cancellationToken);
                if (exists)
                {
                    rowId = reader.GetValue(0);
                    for (int i = 0; i < columns.Length; i++)
                        current[i] = reader.IsDBNull(i + 1) ? 0 : Convert.ToUInt32(reader.GetValue(i + 1));
                }
            }

            // 3. Kiểm tra điều kiện
            if (ascensionId != 0 && stepId == 0 && current[2] == 0)
                return DatabaseResponseResultDTO<bool>.Failure("Chưa mở Step.");

            if (majorId != 0 && ascensionId == 0 && current[3] == 0)
                return DatabaseResponseResultDTO<bool>.Failure("Chưa mở Ascension.");

            // 4. Chỉ ghi những cột thực sự thay đổi. Lên Step/Ascension thì cho phép ghi Major = 0
            bool tierUp = (stepId != 0 && current[2] != 0 && stepId != current[2])
                || (ascensionId != 0 && current[3] != 0 && ascensionId != current[3]);

            var names = new List<string>();
            var values = new List<uint>();
            for (int i = 0; i < columns.Length; i++)
            {
                bool resetMajor = tierUp && i == 4;
                if ((requested[i] == 0 && !resetMajor) || requested[i] == current[i]) continue;
                names.Add(columns[i]);
                values.Add(requested[i]);
            }

            // Không đổi gì thì không trừ nguyên liệu
            if (names.Count == 0)
                return DatabaseResponseResultDTO<bool>.Failure("Không có gì thay đổi.");

            // 5. Trừ nguyên liệu trong cùng transaction
            if (totalDeductions != null && totalDeductions.Count > 0)
            {
                var deductResult = await DeductMaterialsAsync(connection, transaction, userId, totalDeductions, cancellationToken);
                if (!deductResult.IsSuccess)
                {
                    await transaction.RollbackAsync(cancellationToken);
                    return DatabaseResponseResultDTO<bool>.Failure(deductResult.Message);
                }
            }

            // 6. Có dòng thì UPDATE, chưa có thì INSERT
            string writeSql = exists
                ? $@"
                UPDATE `{tableName}`
                SET {string.Join(", ", names.Select((n, i) => $"`{n}` = @value{i}"))}
                WHERE id = @rowId AND user_id = @userId;"
                : $@"
                INSERT INTO `{tableName}` (user_id, `{objectColumnName}`, {string.Join(", ", names)})
                VALUES (@userId, @objectId, {string.Join(", ", names.Select((_, i) => $"@value{i}"))});";

            await using (var write = new MySqlCommand(writeSql, connection, transaction))
            {
                AddKeys(write);
                if (exists) write.Parameters.AddWithValue("@rowId", rowId);
                for (int i = 0; i < values.Count; i++)
                    write.Parameters.Add($"@value{i}", MySqlDbType.UInt32).Value = values[i];

                int affected = await write.ExecuteNonQueryAsync(cancellationToken);
                if (affected != 1)
                {
                    await transaction.RollbackAsync(cancellationToken); // hoàn lại nguyên liệu
                    return DatabaseResponseResultDTO<bool>.Failure("Không cập nhật được dữ liệu realm.");
                }
            }

            await transaction.CommitAsync(cancellationToken);

            return exists
                ? DatabaseResponseResultDTO<bool>.Updated(true, isChangePower: true, affectedRows: 1)
                : DatabaseResponseResultDTO<bool>.Inserted(true, isChangePower: true, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
    }

    private async Task<(bool IsSuccess, string Message)> DeductMaterialsAsync(
    MySqlConnection connection,
    MySqlTransaction transaction,
    string userId,
    List<RecipeItemDetailDTO> totalDeductions,
    CancellationToken cancellationToken)
    {
        if (totalDeductions == null || totalDeductions.Count == 0)
            return (true, string.Empty);

        // Gom theo ObjectType -> (ObjectId -> tổng RequiredQuantity)
        var groupedMap = new Dictionary<string, Dictionary<string, double>>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < totalDeductions.Count; i++)
        {
            RecipeItemDetailDTO item = totalDeductions[i];
            if (item == null || item.RequiredQuantity <= 0)
                continue;

            string rawObjectType = item.ObjectType?.Trim();
            if (string.IsNullOrEmpty(rawObjectType) || string.IsNullOrWhiteSpace(item.ObjectId))
                continue;

            if (!groupedMap.TryGetValue(rawObjectType, out var itemQtyMap))
            {
                itemQtyMap = new Dictionary<string, double>(StringComparer.Ordinal);
                groupedMap[rawObjectType] = itemQtyMap;
            }

            if (itemQtyMap.TryGetValue(item.ObjectId, out double currentReq))
                itemQtyMap[item.ObjectId] = currentReq + item.RequiredQuantity;
            else
                itemQtyMap[item.ObjectId] = item.RequiredQuantity;
        }

        if (groupedMap.Count == 0)
            return (true, string.Empty);

        foreach (var group in groupedMap)
        {
            string rawObjectType = group.Key.ToUpperInvariant();
            Dictionary<string, double> itemQtyMap = group.Value;

            string stockTableName = DatabaseHelper.GetUserTableNameByObjectType(rawObjectType);
            string idColumnName = DatabaseHelper.GetIdColumnNameByObjectType(rawObjectType);

            if (string.IsNullOrWhiteSpace(stockTableName) || string.IsNullOrWhiteSpace(idColumnName))
                continue;

            string safeTableName = stockTableName.Replace("`", "").Trim();
            string safeIdColumn = idColumnName.Replace("`", "").Trim();

            var objectIds = new List<string>(itemQtyMap.Keys);
            var checkInParams = new List<string>(objectIds.Count);
            for (int i = 0; i < objectIds.Count; i++)
                checkInParams.Add($"@chkId{i}");

            string checkStockSql = $@"
            SELECT `{safeIdColumn}` AS object_id, quantity
            FROM `{safeTableName}`
            WHERE user_id = @userId AND `{safeIdColumn}` IN ({string.Join(", ", checkInParams)})
            FOR UPDATE;";

            var currentStockMap = new Dictionary<string, double>(StringComparer.Ordinal);

            await using (var checkCommand = new MySqlCommand(checkStockSql, connection, transaction))
            {
                checkCommand.Parameters.Add("@userId", MySqlDbType.VarChar, 36).Value = userId;
                for (int i = 0; i < objectIds.Count; i++)
                    checkCommand.Parameters.AddWithValue($"@chkId{i}", objectIds[i]);

                await using var reader = await checkCommand.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    string objId = reader.GetStringSafe("object_id");
                    double qty = reader.GetDoubleSafe("quantity");
                    currentStockMap[objId] = qty;
                }
            }

            foreach (var kvp in itemQtyMap)
            {
                string objId = kvp.Key;
                double requiredQty = kvp.Value;
                double ownedQty = currentStockMap.TryGetValue(objId, out double qty) ? qty : 0;

                if (ownedQty < requiredQty)
                {
                    return (
                        false,
                        $"Thất bại: Không đủ nguyên liệu '{objId}' ({rawObjectType}). " +
                        $"Cần: {requiredQty}, Hiện có: {ownedQty}."
                    );
                }
            }

            var caseStatements = new List<string>(objectIds.Count);
            var updInParams = new List<string>(objectIds.Count);
            for (int i = 0; i < objectIds.Count; i++)
            {
                caseStatements.Add($"WHEN `{safeIdColumn}` = @updId{i} THEN quantity - @updQty{i}");
                updInParams.Add($"@updInId{i}");
            }

            string bulkUpdateSql = $@"
            UPDATE `{safeTableName}`
            SET quantity = CASE
                {string.Join(" ", caseStatements)}
                ELSE quantity
            END
            WHERE user_id = @userId AND `{safeIdColumn}` IN ({string.Join(", ", updInParams)});";

            await using (var updateCommand = new MySqlCommand(bulkUpdateSql, connection, transaction))
            {
                updateCommand.Parameters.Add("@userId", MySqlDbType.VarChar, 36).Value = userId;

                for (int i = 0; i < objectIds.Count; i++)
                {
                    string objId = objectIds[i];
                    updateCommand.Parameters.AddWithValue($"@updId{i}", objId);
                    updateCommand.Parameters.AddWithValue($"@updQty{i}", itemQtyMap[objId]);
                    updateCommand.Parameters.AddWithValue($"@updInId{i}", objId);
                }

                int affectedRows = await updateCommand.ExecuteNonQueryAsync(cancellationToken);
                if (affectedRows == 0)
                {
                    return (false, $"Thất bại khi cập nhật số lượng cho loại {rawObjectType}.");
                }
            }
        }

        return (true, string.Empty);
    }
}