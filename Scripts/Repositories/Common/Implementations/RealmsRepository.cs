using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MySqlConnector;

public class RealmsRepository : IRealmsRepository
{
    private MySqlConnection CreateConnection() => new(DatabaseConfig.ConnectionString);

    private static object ToDbValue(string value) =>
        value is null ? DBNull.Value : value;

    // =========================================================
    // 1. realm_paths
    // =========================================================
    public async Task<List<RealmPath>> GetAllPathsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmPath>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, code_name, display_name, order_index, stat_multiplier, exp_multiplier, description, is_active
            FROM realm_paths;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmPath
            {
                Id = reader.GetUInt32("id"),
                CodeName = reader.GetString("code_name"),
                DisplayName = reader.GetString("display_name"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier"),
                Description = reader.GetString("description"),
                IsActive = reader.GetBoolean("is_active")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmPath>> InsertPathAsync(RealmPath model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_paths (code_name, display_name, order_index, stat_multiplier, exp_multiplier, description, is_active)
                VALUES (@code_name, @display_name, @order_index, @stat_multiplier, @exp_multiplier, @description, @is_active);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));
            cmd.Parameters.AddWithValue("@is_active", model.IsActive);

            var rawId = await cmd.ExecuteScalarAsync(ct);
            var id = Convert.ToUInt32(rawId);
            model.Id = id;

            return DatabaseResponseResultDTO<RealmPath>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmPath>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmPath>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmPath>> UpdatePathAsync(RealmPath model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_paths
                SET code_name = @code_name,
                    display_name = @display_name,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier,
                    description = @description,
                    is_active = @is_active
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));
            cmd.Parameters.AddWithValue("@is_active", model.IsActive);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmPath>.Failure("Không tìm thấy bản ghi realm_paths để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmPath>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmPath>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmPath>.Failure(ex.Message);
        }
    }

    public async Task<int> DeletePathAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_paths WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 2. realm_branches
    // =========================================================
    public async Task<List<RealmBranch>> GetAllBranchesAsync(CancellationToken ct = default)
    {
        var list = new List<RealmBranch>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, code_name, display_name, order_index, stat_multiplier, exp_multiplier, description, is_active
            FROM realm_branches;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmBranch
            {
                Id = reader.GetUInt32("id"),
                CodeName = reader.GetString("code_name"),
                DisplayName = reader.GetString("display_name"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier"),
                Description = reader.GetString("description"),
                IsActive = reader.GetBoolean("is_active")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmBranch>> InsertBranchAsync(RealmBranch model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_branches (code_name, display_name, order_index, stat_multiplier, exp_multiplier, description, is_active)
                VALUES (@code_name, @display_name, @order_index, @stat_multiplier, @exp_multiplier, @description, @is_active);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));
            cmd.Parameters.AddWithValue("@is_active", model.IsActive);

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmBranch>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmBranch>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmBranch>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmBranch>> UpdateBranchAsync(RealmBranch model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_branches
                SET code_name = @code_name,
                    display_name = @display_name,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier,
                    description = @description,
                    is_active = @is_active
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));
            cmd.Parameters.AddWithValue("@is_active", model.IsActive);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmBranch>.Failure("Không tìm thấy bản ghi realm_branches để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmBranch>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmBranch>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmBranch>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteBranchAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_branches WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 3. realm_steps
    // =========================================================
    public async Task<List<RealmStep>> GetAllStepsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmStep>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, code_name, display_name, order_index, stat_multiplier, exp_multiplier, description
            FROM realm_steps;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmStep
            {
                Id = reader.GetUInt32("id"),
                CodeName = reader.GetString("code_name"),
                DisplayName = reader.GetString("display_name"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier"),
                Description = reader.GetString("description")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmStep>> InsertStepAsync(RealmStep model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_steps (code_name, display_name, order_index, stat_multiplier, exp_multiplier, description)
                VALUES (@code_name, @display_name, @order_index, @stat_multiplier, @exp_multiplier, @description);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmStep>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmStep>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmStep>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmStep>> UpdateStepAsync(RealmStep model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_steps
                SET code_name = @code_name,
                    display_name = @display_name,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier,
                    description = @description
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmStep>.Failure("Không tìm thấy bản ghi realm_steps để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmStep>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmStep>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmStep>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteStepAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_steps WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 4. realm_ascensions
    // =========================================================
    public async Task<List<RealmAscension>> GetAllAscensionsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmAscension>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, code_name, display_name, order_index, stat_multiplier, exp_multiplier, description
            FROM realm_ascensions;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmAscension
            {
                Id = reader.GetUInt32("id"),
                CodeName = reader.GetString("code_name"),
                DisplayName = reader.GetString("display_name"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier"),
                Description = reader.GetString("description")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmAscension>> InsertAscensionAsync(RealmAscension model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_ascensions (code_name, display_name, order_index, stat_multiplier, exp_multiplier, description)
                VALUES (@code_name, @display_name, @order_index, @stat_multiplier, @exp_multiplier, @description);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmAscension>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmAscension>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmAscension>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmAscension>> UpdateAscensionAsync(RealmAscension model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_ascensions
                SET code_name = @code_name,
                    display_name = @display_name,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier,
                    description = @description
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmAscension>.Failure("Không tìm thấy bản ghi realm_ascensions để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmAscension>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmAscension>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmAscension>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteAscensionAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_ascensions WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 5. realm_majors
    // =========================================================
    public async Task<List<RealmMajor>> GetAllMajorsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmMajor>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, code_name, display_name, order_index, stat_multiplier, exp_multiplier, description
            FROM realm_majors;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmMajor
            {
                Id = reader.GetUInt32("id"),
                CodeName = reader.GetString("code_name"),
                DisplayName = reader.GetString("display_name"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier"),
                Description = reader.GetString("description")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmMajor>> InsertMajorAsync(RealmMajor model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_majors (code_name, display_name, order_index, stat_multiplier, exp_multiplier, description)
                VALUES (@code_name, @display_name, @order_index, @stat_multiplier, @exp_multiplier, @description);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmMajor>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmMajor>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmMajor>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmMajor>> UpdateMajorAsync(RealmMajor model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_majors
                SET code_name = @code_name,
                    display_name = @display_name,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier,
                    description = @description
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@code_name", model.CodeName);
            cmd.Parameters.AddWithValue("@display_name", model.DisplayName);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);
            cmd.Parameters.AddWithValue("@description", ToDbValue(model.Description));

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmMajor>.Failure("Không tìm thấy bản ghi realm_majors để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmMajor>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmMajor>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmMajor>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteMajorAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_majors WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 6. realm_path_branch
    // =========================================================
    public async Task<List<RealmPathBranch>> GetAllPathBranchesAsync(CancellationToken ct = default)
    {
        var list = new List<RealmPathBranch>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, realm_path_id, realm_branch_id, order_index, stat_multiplier, exp_multiplier
            FROM realm_path_branch;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmPathBranch
            {
                Id = reader.GetUInt32("id"),
                RealmPathId = reader.GetUInt32("realm_path_id"),
                RealmBranchId = reader.GetUInt32("realm_branch_id"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmPathBranch>> InsertPathBranchAsync(RealmPathBranch model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_path_branch (realm_path_id, realm_branch_id, order_index, stat_multiplier, exp_multiplier)
                VALUES (@realm_path_id, @realm_branch_id, @order_index, @stat_multiplier, @exp_multiplier);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@realm_path_id", model.RealmPathId);
            cmd.Parameters.AddWithValue("@realm_branch_id", model.RealmBranchId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmPathBranch>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmPathBranch>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmPathBranch>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmPathBranch>> UpdatePathBranchAsync(RealmPathBranch model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_path_branch
                SET realm_path_id = @realm_path_id,
                    realm_branch_id = @realm_branch_id,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@realm_path_id", model.RealmPathId);
            cmd.Parameters.AddWithValue("@realm_branch_id", model.RealmBranchId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmPathBranch>.Failure("Không tìm thấy bản ghi realm_path_branch để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmPathBranch>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmPathBranch>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmPathBranch>.Failure(ex.Message);
        }
    }

    public async Task<int> DeletePathBranchAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_path_branch WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 7. realm_step_ascension
    // =========================================================
    public async Task<List<RealmStepAscension>> GetAllStepAscensionsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmStepAscension>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, realm_step_id, realm_ascension_id, order_index, stat_multiplier, exp_multiplier
            FROM realm_step_ascension;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmStepAscension
            {
                Id = reader.GetUInt32("id"),
                RealmStepId = reader.GetUInt32("realm_step_id"),
                RealmAscensionId = reader.GetUInt32("realm_ascension_id"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmStepAscension>> InsertStepAscensionAsync(RealmStepAscension model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_step_ascension (realm_step_id, realm_ascension_id, order_index, stat_multiplier, exp_multiplier)
                VALUES (@realm_step_id, @realm_ascension_id, @order_index, @stat_multiplier, @exp_multiplier);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@realm_step_id", model.RealmStepId);
            cmd.Parameters.AddWithValue("@realm_ascension_id", model.RealmAscensionId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmStepAscension>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmStepAscension>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmStepAscension>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmStepAscension>> UpdateStepAscensionAsync(RealmStepAscension model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_step_ascension
                SET realm_step_id = @realm_step_id,
                    realm_ascension_id = @realm_ascension_id,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@realm_step_id", model.RealmStepId);
            cmd.Parameters.AddWithValue("@realm_ascension_id", model.RealmAscensionId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmStepAscension>.Failure("Không tìm thấy bản ghi realm_step_ascension để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmStepAscension>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmStepAscension>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmStepAscension>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteStepAscensionAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_step_ascension WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 8. realm_ascension_major
    // =========================================================
    public async Task<List<RealmAscensionMajor>> GetAllAscensionMajorsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmAscensionMajor>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, realm_ascension_id, realm_major_id, order_index, stat_multiplier, exp_multiplier
            FROM realm_ascension_major;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmAscensionMajor
            {
                Id = reader.GetUInt32("id"),
                RealmAscensionId = reader.GetUInt32("realm_ascension_id"),
                RealmMajorId = reader.GetUInt32("realm_major_id"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmAscensionMajor>> InsertAscensionMajorAsync(RealmAscensionMajor model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_ascension_major (realm_ascension_id, realm_major_id, order_index, stat_multiplier, exp_multiplier)
                VALUES (@realm_ascension_id, @realm_major_id, @order_index, @stat_multiplier, @exp_multiplier);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@realm_ascension_id", model.RealmAscensionId);
            cmd.Parameters.AddWithValue("@realm_major_id", model.RealmMajorId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmAscensionMajor>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmAscensionMajor>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmAscensionMajor>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmAscensionMajor>> UpdateAscensionMajorAsync(RealmAscensionMajor model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_ascension_major
                SET realm_ascension_id = @realm_ascension_id,
                    realm_major_id = @realm_major_id,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@realm_ascension_id", model.RealmAscensionId);
            cmd.Parameters.AddWithValue("@realm_major_id", model.RealmMajorId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmAscensionMajor>.Failure("Không tìm thấy bản ghi realm_ascension_major để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmAscensionMajor>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmAscensionMajor>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmAscensionMajor>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteAscensionMajorAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_ascension_major WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }

    // =========================================================
    // 9. realm_branch_step
    // =========================================================
    public async Task<List<RealmBranchStep>> GetAllBranchStepsAsync(CancellationToken ct = default)
    {
        var list = new List<RealmBranchStep>();
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT id, realm_branch_id, realm_step_id, order_index, stat_multiplier, exp_multiplier
            FROM realm_branch_step;";

        await using var cmd = new MySqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            list.Add(new RealmBranchStep
            {
                Id = reader.GetUInt32("id"),
                RealmBranchId = reader.GetUInt32("realm_branch_id"),
                RealmStepId = reader.GetUInt32("realm_step_id"),
                OrderIndex = reader.GetUInt16("order_index"),
                StatMultiplier = reader.GetDouble("stat_multiplier"),
                ExpMultiplier = reader.GetDouble("exp_multiplier")
            });
        }
        return list;
    }

    public async Task<DatabaseResponseResultDTO<RealmBranchStep>> InsertBranchStepAsync(RealmBranchStep model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                INSERT INTO realm_branch_step (realm_branch_id, realm_step_id, order_index, stat_multiplier, exp_multiplier)
                VALUES (@realm_branch_id, @realm_step_id, @order_index, @stat_multiplier, @exp_multiplier);
                SELECT LAST_INSERT_ID();";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@realm_branch_id", model.RealmBranchId);
            cmd.Parameters.AddWithValue("@realm_step_id", model.RealmStepId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            var id = Convert.ToUInt32(await cmd.ExecuteScalarAsync(ct));
            model.Id = id;

            return DatabaseResponseResultDTO<RealmBranchStep>.Inserted(model, affectedRows: 1);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmBranchStep>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmBranchStep>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<RealmBranchStep>> UpdateBranchStepAsync(RealmBranchStep model, CancellationToken ct = default)
    {
        try
        {
            await using var conn = CreateConnection();
            await conn.OpenAsync(ct);

            const string sql = @"
                UPDATE realm_branch_step
                SET realm_branch_id = @realm_branch_id,
                    realm_step_id = @realm_step_id,
                    order_index = @order_index,
                    stat_multiplier = @stat_multiplier,
                    exp_multiplier = @exp_multiplier
                WHERE id = @id;";

            await using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", model.Id);
            cmd.Parameters.AddWithValue("@realm_branch_id", model.RealmBranchId);
            cmd.Parameters.AddWithValue("@realm_step_id", model.RealmStepId);
            cmd.Parameters.AddWithValue("@order_index", model.OrderIndex);
            cmd.Parameters.AddWithValue("@stat_multiplier", model.StatMultiplier);
            cmd.Parameters.AddWithValue("@exp_multiplier", model.ExpMultiplier);

            int affected = await cmd.ExecuteNonQueryAsync(ct);
            if (affected <= 0)
            {
                return DatabaseResponseResultDTO<RealmBranchStep>.Failure("Không tìm thấy bản ghi realm_branch_step để cập nhật.");
            }

            return DatabaseResponseResultDTO<RealmBranchStep>.Updated(model, affectedRows: affected);
        }
        catch (MySqlException ex)
        {
            return DatabaseResponseResultDTO<RealmBranchStep>.Failure(ex.Message, errorCode: ex.ErrorCode.ToString());
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<RealmBranchStep>.Failure(ex.Message);
        }
    }

    public async Task<int> DeleteBranchStepAsync(uint id, CancellationToken ct = default)
    {
        await using var conn = CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = "DELETE FROM realm_branch_step WHERE id = @id;";
        await using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync(ct);
    }
}
