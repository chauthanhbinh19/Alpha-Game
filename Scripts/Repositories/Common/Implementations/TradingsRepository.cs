using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MySqlConnector;
using UnityEngine;

public class TradingsRepository : ITradingsRepository
{
    private readonly string _connectionString = DatabaseConfig.ConnectionString;

    public async Task<Tradings> GetTradingAsync(string codeName, string tradingType, string userId)
    {
        Tradings trading = null;

        string sql = @"
        -- 1. Thông tin Trading chính
        SELECT * FROM tradings 
        WHERE code_name = @CodeName AND trading_type = @TradingType AND is_deleted = 0 
        LIMIT 1;

        -- 2. Danh sách Required Materials (chỉ join catalog khi selection_type = 'SPECIFIC')
        SELECT 
            tmr.*,
            CASE 
                WHEN tmr.selection_type = 'SPECIFIC' THEN gic.image 
                ELSE NULL 
            END AS object_image,
            CASE 
                WHEN tmr.selection_type = 'SPECIFIC' THEN COALESCE(ugic.quantity, 0) 
                ELSE 0 
            END AS object_quantity
        FROM trading_materials_required tmr
        INNER JOIN tradings t ON t.id = tmr.trading_id
        LEFT JOIN game_item_catalog gic 
            ON tmr.selection_type = 'SPECIFIC' 
            AND tmr.object_id = gic.object_id 
            AND tmr.object_type = gic.object_type
        LEFT JOIN user_game_item_catalog ugic 
            ON tmr.selection_type = 'SPECIFIC' 
            AND ugic.user_id = @UserId
            AND tmr.object_id = ugic.object_id 
            AND tmr.object_type = ugic.object_type
        WHERE t.code_name = @CodeName AND t.trading_type = @TradingType AND t.is_deleted = 0;

        -- 3. Danh sách Produced Materials (chỉ join catalog khi selection_type = 'SPECIFIC')
        SELECT 
            tmp.*,
            CASE 
                WHEN tmp.selection_type = 'SPECIFIC' THEN gic.image 
                ELSE NULL 
            END AS object_image,
            CASE 
                WHEN tmp.selection_type = 'SPECIFIC' THEN COALESCE(ugic.quantity, 0) 
                ELSE 0 
            END AS object_quantity
        FROM trading_materials_produced tmp
        INNER JOIN tradings t ON t.id = tmp.trading_id
        LEFT JOIN game_item_catalog gic 
            ON tmp.selection_type = 'SPECIFIC' 
            AND tmp.object_id = gic.object_id 
            AND tmp.object_type = gic.object_type
        LEFT JOIN user_game_item_catalog ugic 
            ON tmp.selection_type = 'SPECIFIC' 
            AND ugic.user_id = @UserId
            AND tmp.object_id = ugic.object_id 
            AND tmp.object_type = ugic.object_type
        WHERE t.code_name = @CodeName AND t.trading_type = @TradingType AND t.is_deleted = 0;";

        await using var connection = new MySqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync();
            await using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@CodeName", codeName);
            cmd.Parameters.AddWithValue("@TradingType", tradingType);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await using var reader = await cmd.ExecuteReaderAsync();

            // Đọc Result Set 1: Tradings
            if (await reader.ReadAsync())
            {
                trading = new Tradings
                {
                    Id = reader.GetString("id"),
                    CodeName = reader.GetString("code_name"),
                    Name = reader.GetString("name"),
                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                    TradingType = reader.GetString("trading_type"),
                    MinLevel = reader.GetInt32("min_level"),
                    MaxLevel = reader.GetInt32("max_level"),
                    IsActive = reader.GetBoolean("is_active"),
                    IsDeleted = reader.GetBoolean("is_deleted"),
                    CreatedAt = reader.GetDateTime("created_at"),
                    UpdatedAt = reader.GetDateTime("updated_at"),
                    RequiredMaterials = new List<TradingMaterialsRequired>(),
                    ProducedMaterials = new List<TradingMaterialsProduced>()
                };
            }

            if (trading == null) return null;

            // Đọc Result Set 2: RequiredMaterials
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    string selectionType = reader.GetString("selection_type");
                    bool isSpecific = string.Equals(selectionType, "SPECIFIC", StringComparison.OrdinalIgnoreCase);

                    trading.RequiredMaterials.Add(new TradingMaterialsRequired
                    {
                        Id = reader.GetString("id"),
                        TradingId = reader.GetString("trading_id"),
                        ObjectType = reader.GetString("object_type"),
                        ObjectId = reader.IsDBNull(reader.GetOrdinal("object_id")) ? null : reader.GetString("object_id"),
                        SelectionType = selectionType,
                        ObjectValue = reader.GetDouble("object_value"),
                        RequiredQuantity = reader.GetDouble("required_quantity"),
                        ObjectImage = isSpecific && !reader.IsDBNull(reader.GetOrdinal("object_image"))
                            ? reader.GetString("object_image")
                            : null,
                        ObjectQuantity = isSpecific && !reader.IsDBNull(reader.GetOrdinal("object_quantity"))
                            ? reader.GetDouble("object_quantity")
                            : 0,
                        CreatedAt = reader.GetDateTime("created_at")
                    });
                }
            }

            // Đọc Result Set 3: ProducedMaterials
            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    string selectionType = reader.GetString("selection_type");
                    bool isSpecific = string.Equals(selectionType, "SPECIFIC", StringComparison.OrdinalIgnoreCase);

                    trading.ProducedMaterials.Add(new TradingMaterialsProduced
                    {
                        Id = reader.GetString("id"),
                        TradingId = reader.GetString("trading_id"),
                        ObjectType = reader.GetString("object_type"),
                        ObjectId = reader.IsDBNull(reader.GetOrdinal("object_id")) ? null : reader.GetString("object_id"),
                        SelectionType = selectionType,
                        ObjectValue = reader.GetDouble("object_value"),
                        ProducedQuantity = reader.GetDouble("produced_quantity"),
                        ObjectImage = isSpecific && !reader.IsDBNull(reader.GetOrdinal("object_image"))
                            ? reader.GetString("object_image")
                            : null,
                        ObjectQuantity = isSpecific && !reader.IsDBNull(reader.GetOrdinal("object_quantity"))
                            ? reader.GetDouble("object_quantity")
                            : 0,
                        CreatedAt = reader.GetDateTime("created_at")
                    });
                }
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error GetTradingAsync: " + ex.Message);
        }

        return trading;
    }

    public async Task<List<Tradings>> GetAllAsync()
    {
        var list = new List<Tradings>();

        await using var connection = new MySqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync();
            string sql = "SELECT * FROM tradings WHERE is_deleted = 0;";

            await using var cmd = new MySqlCommand(sql, connection);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Tradings
                {
                    Id = reader.GetString("id"),
                    CodeName = reader.GetString("code_name"),
                    Name = reader.GetString("name"),
                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                    TradingType = reader.GetString("trading_type"),
                    MinLevel = reader.GetInt32("min_level"),
                    MaxLevel = reader.GetInt32("max_level"),
                    IsActive = reader.GetBoolean("is_active"),
                    IsDeleted = reader.GetBoolean("is_deleted"),
                    CreatedAt = reader.GetDateTime("created_at"),
                    UpdatedAt = reader.GetDateTime("updated_at")
                });
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error GetAllAsync: " + ex.Message);
        }

        return list;
    }

    public async Task<DatabaseResponseResultDTO<Tradings>> InsertTradingAsync(Tradings model)
    {
        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            string tradingId = string.IsNullOrWhiteSpace(model.Id) ? Guid.NewGuid().ToString() : model.Id;
            model.Id = tradingId;

            string insertTradingSql = @"
                INSERT INTO tradings (id, code_name, name, description, trading_type, min_level, max_level, is_active, is_deleted, created_at, updated_at)
                VALUES (@Id, @CodeName, @Name, @Description, @TradingType, @MinLevel, @MaxLevel, @IsActive, 0, NOW(), NOW());";

            await using (var cmd = new MySqlCommand(insertTradingSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", tradingId);
                cmd.Parameters.AddWithValue("@CodeName", model.CodeName ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Name", model.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", model.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TradingType", model.TradingType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MinLevel", model.MinLevel);
                cmd.Parameters.AddWithValue("@MaxLevel", model.MaxLevel);
                cmd.Parameters.AddWithValue("@IsActive", model.IsActive);

                await cmd.ExecuteNonQueryAsync();
            }

            await InsertMaterialsAsync(connection, transaction, tradingId, model.RequiredMaterials, model.ProducedMaterials);

            await transaction.CommitAsync();
            return DatabaseResponseResultDTO<Tradings>.Inserted(model, MessageConstants.INSERTED_SUCCESSFULLY);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError("Error InsertTradingAsync: " + ex.Message);
            return DatabaseResponseResultDTO<Tradings>.Failure(ex.Message);
        }
    }

    public async Task<DatabaseResponseResultDTO<Tradings>> UpdateTradingAsync(Tradings model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Id))
        {
            return DatabaseResponseResultDTO<Tradings>.Failure("Trading ID không hợp lệ.");
        }

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            string updateTradingSql = @"
                UPDATE tradings 
                SET name = @Name, 
                    description = @Description, 
                    trading_type = @TradingType, 
                    min_level = @MinLevel, 
                    max_level = @MaxLevel, 
                    is_active = @IsActive, 
                    updated_at = NOW()
                WHERE id = @Id AND is_deleted = 0;";

            int rowsAffected;
            await using (var cmd = new MySqlCommand(updateTradingSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", model.Id);
                cmd.Parameters.AddWithValue("@Name", model.Name ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", model.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TradingType", model.TradingType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MinLevel", model.MinLevel);
                cmd.Parameters.AddWithValue("@MaxLevel", model.MaxLevel);
                cmd.Parameters.AddWithValue("@IsActive", model.IsActive);

                rowsAffected = await cmd.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<Tradings>.Failure("Trading record not found.");
            }

            string deleteReqSql = "DELETE FROM trading_materials_required WHERE trading_id = @Id;";
            await using (var cmd = new MySqlCommand(deleteReqSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", model.Id);
                await cmd.ExecuteNonQueryAsync();
            }

            string deleteProdSql = "DELETE FROM trading_materials_produced WHERE trading_id = @Id;";
            await using (var cmd = new MySqlCommand(deleteProdSql, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@Id", model.Id);
                await cmd.ExecuteNonQueryAsync();
            }

            await InsertMaterialsAsync(connection, transaction, model.Id, model.RequiredMaterials, model.ProducedMaterials);

            await transaction.CommitAsync();
            return DatabaseResponseResultDTO<Tradings>.Updated(model, MessageConstants.UPDATED_SUCCESSFULLY);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError("Error UpdateTradingAsync: " + ex.Message);
            return DatabaseResponseResultDTO<Tradings>.Failure(ex.Message);
        }
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;

        await using var connection = new MySqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync();
            string sql = "UPDATE tradings SET is_deleted = 1, updated_at = NOW() WHERE id = @Id;";

            await using var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@Id", id);
            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error DeleteAsync: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Thực hiện giao dịch Trading:
    /// 1. Gom nhóm nguyên liệu đầu vào (requiredItems) theo ObjectType để trừ trong bảng tương ứng.
    /// 2. Gom nhóm thành phẩm đầu ra (producedItems) theo ObjectType để cộng vào bảng tương ứng.
    /// </summary>
    public async Task<DatabaseResponseResultDTO<TradingDTO>> ExecuteTradingAsync(
        string userId,
        TradingDTO tradingDto,
        IEnumerable<TradingInventoryItemDTO> requiredItems,
        IEnumerable<TradingInventoryItemDTO> producedItems)
    {
        if (string.IsNullOrWhiteSpace(userId) || tradingDto == null)
        {
            return DatabaseResponseResultDTO<TradingDTO>.Failure("Dữ liệu giao dịch không hợp lệ.");
        }

        // Gom nhóm nguyên liệu cần trừ theo ObjectType (chỉ lấy các item có SelectedQuantity > 0)
        var groupedRequired = (requiredItems ?? Enumerable.Empty<TradingInventoryItemDTO>())
            .Where(x => !string.IsNullOrWhiteSpace(x.ObjectType)
                     && !string.IsNullOrWhiteSpace(x.ObjectId)
                     && x.SelectedQuantity > 0)
            .GroupBy(x => x.ObjectType.Trim().ToUpperInvariant())
            .Select(g => new
            {
                ObjectType = g.Key,
                Items = g.GroupBy(item => item.ObjectId.Trim())
                         .Select(itemGroup => new TradingInventoryItemDTO
                         {
                             ObjectType = g.Key,
                             ObjectId = itemGroup.Key,
                             SelectedQuantity = itemGroup.Sum(i => i.SelectedQuantity)
                         })
                         .ToList()
            })
            .ToList();

        // Gom nhóm vật phẩm thành phẩm cần cộng theo ObjectType
        // Nếu caller không truyền producedItems riêng thì fallback từ tradingDto.ProducedMaterials (loại SPECIFIC)
        IEnumerable<TradingInventoryItemDTO> effectiveProduced = producedItems;
        if (effectiveProduced == null && tradingDto.ProducedMaterials != null)
        {
            effectiveProduced = tradingDto.ProducedMaterials
                .Where(p => string.Equals(p.SelectionType, "SPECIFIC", StringComparison.OrdinalIgnoreCase)
                         && !string.IsNullOrWhiteSpace(p.ObjectType)
                         && !string.IsNullOrWhiteSpace(p.ObjectId)
                         && p.TargetQuantity > 0)
                .Select(p => new TradingInventoryItemDTO
                {
                    ObjectType = p.ObjectType,
                    ObjectId = p.ObjectId,
                    SelectedQuantity = p.TargetQuantity
                });
        }

        var groupedProduced = (effectiveProduced ?? Enumerable.Empty<TradingInventoryItemDTO>())
            .Where(x => !string.IsNullOrWhiteSpace(x.ObjectType)
                     && !string.IsNullOrWhiteSpace(x.ObjectId)
                     && x.SelectedQuantity > 0)
            .GroupBy(x => x.ObjectType.Trim().ToUpperInvariant())
            .Select(g => new
            {
                ObjectType = g.Key,
                Items = g.GroupBy(item => item.ObjectId.Trim())
                         .Select(itemGroup => new TradingInventoryItemDTO
                         {
                             ObjectType = g.Key,
                             ObjectId = itemGroup.Key,
                             SelectedQuantity = itemGroup.Sum(i => i.SelectedQuantity)
                         })
                         .ToList()
            })
            .ToList();

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------
            // BƯỚC 1: GOM NHÓM THEO OBJECT_TYPE (REQUIRED) ĐỂ KHẤU TRỪ TRONG TABLE
            // -------------------------------------------------------------------------
            foreach (var group in groupedRequired)
            {
                string tableName = DatabaseHelper.GetUserTableNameByObjectType(group.ObjectType);
                string idColumnName = DatabaseHelper.GetIdColumnNameByObjectType(group.ObjectType);

                if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(idColumnName))
                {
                    await transaction.RollbackAsync();
                    return DatabaseResponseResultDTO<TradingDTO>.Failure($"Không tìm thấy bảng cho loại vật phẩm đầu vào: {group.ObjectType}");
                }

                var distinctIds = group.Items.Select(i => i.ObjectId).Distinct().ToList();
                string inClause = string.Join(",", distinctIds.Select((_, idx) => $"@reqId{idx}"));

                string checkStockSql = $@"
                    SELECT {idColumnName} AS object_id, quantity
                    FROM {tableName}
                    WHERE user_id = @userId AND {idColumnName} IN ({inClause})
                    FOR UPDATE;";

                var stockMap = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

                await using (var checkCmd = new MySqlCommand(checkStockSql, connection, transaction))
                {
                    checkCmd.Parameters.AddWithValue("@userId", userId);
                    for (int i = 0; i < distinctIds.Count; i++)
                    {
                        checkCmd.Parameters.AddWithValue($"@reqId{i}", distinctIds[i]);
                    }

                    await using var reader = await checkCmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        string objId = reader.GetStringSafe("object_id");
                        double qty = reader.GetDoubleSafe("quantity");
                        stockMap[objId] = qty;
                    }
                }

                foreach (var item in group.Items)
                {
                    double owned = stockMap.TryGetValue(item.ObjectId, out var q) ? q : 0;
                    if (owned < item.SelectedQuantity)
                    {
                        await transaction.RollbackAsync();
                        return DatabaseResponseResultDTO<TradingDTO>.Failure(
                            $"Không đủ nguyên liệu '{item.ObjectId}' ({group.ObjectType}). Cần: {item.SelectedQuantity}, hiện có: {owned}.");
                    }
                }

                var caseClauses = new List<string>();
                for (int i = 0; i < group.Items.Count; i++)
                {
                    caseClauses.Add($"WHEN {idColumnName} = @deductId{i} THEN quantity - @deductQty{i}");
                }

                string deductSql = $@"
                    UPDATE {tableName}
                    SET quantity = CASE
                        {string.Join(" ", caseClauses)}
                        ELSE quantity
                    END
                    WHERE user_id = @userId AND {idColumnName} IN ({inClause});";

                await using (var deductCmd = new MySqlCommand(deductSql, connection, transaction))
                {
                    deductCmd.Parameters.AddWithValue("@userId", userId);
                    for (int i = 0; i < group.Items.Count; i++)
                    {
                        deductCmd.Parameters.AddWithValue($"@deductId{i}", group.Items[i].ObjectId);
                        deductCmd.Parameters.AddWithValue($"@deductQty{i}", group.Items[i].SelectedQuantity);
                    }
                    for (int i = 0; i < distinctIds.Count; i++)
                    {
                        deductCmd.Parameters.AddWithValue($"@reqId{i}", distinctIds[i]);
                    }

                    int affected = await deductCmd.ExecuteNonQueryAsync();
                    if (affected == 0)
                    {
                        await transaction.RollbackAsync();
                        return DatabaseResponseResultDTO<TradingDTO>.Failure($"Khấu trừ nguyên liệu thất bại cho loại {group.ObjectType}.");
                    }
                }
            }

            // -------------------------------------------------------------------------
            // BƯỚC 2: GOM NHÓM THEO OBJECT_TYPE (PRODUCED) ĐỂ CỘNG VÀO TABLE
            // -------------------------------------------------------------------------
            foreach (var group in groupedProduced)
            {
                string tableName = DatabaseHelper.GetUserTableNameByObjectType(group.ObjectType);
                string idColumnName = DatabaseHelper.GetIdColumnNameByObjectType(group.ObjectType);

                if (string.IsNullOrEmpty(tableName) || string.IsNullOrEmpty(idColumnName))
                {
                    await transaction.RollbackAsync();
                    return DatabaseResponseResultDTO<TradingDTO>.Failure($"Không tìm thấy bảng cho loại vật phẩm đầu ra: {group.ObjectType}");
                }

                var valueTuples = new List<string>();
                for (int i = 0; i < group.Items.Count; i++)
                {
                    valueTuples.Add($"(@userId, @prodId{i}, @prodQty{i})");
                }

                string addSql = $@"
                    INSERT INTO {tableName} (user_id, {idColumnName}, quantity)
                    VALUES {string.Join(", ", valueTuples)}
                    ON DUPLICATE KEY UPDATE
                        quantity = quantity + VALUES(quantity);";

                await using (var addCmd = new MySqlCommand(addSql, connection, transaction))
                {
                    addCmd.Parameters.AddWithValue("@userId", userId);
                    for (int i = 0; i < group.Items.Count; i++)
                    {
                        addCmd.Parameters.AddWithValue($"@prodId{i}", group.Items[i].ObjectId);
                        addCmd.Parameters.AddWithValue($"@prodQty{i}", group.Items[i].SelectedQuantity);
                    }

                    int affected = await addCmd.ExecuteNonQueryAsync();
                    if (affected == 0)
                    {
                        await transaction.RollbackAsync();
                        return DatabaseResponseResultDTO<TradingDTO>.Failure($"Cộng thành phẩm thất bại cho loại {group.ObjectType}.");
                    }
                }
            }

            await transaction.CommitAsync();
            return DatabaseResponseResultDTO<TradingDTO>.Updated(tradingDto, "Thực hiện giao dịch thành công.");
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[ExecuteTradingAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<TradingDTO>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[ExecuteTradingAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<TradingDTO>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }

    private static async Task InsertMaterialsAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        string tradingId,
        List<TradingMaterialsRequired> requiredMaterials,
        List<TradingMaterialsProduced> producedMaterials)
    {
        if (requiredMaterials != null)
        {
            foreach (var req in requiredMaterials)
            {
                string reqId = string.IsNullOrWhiteSpace(req.Id) ? Guid.NewGuid().ToString() : req.Id;
                string insertReqSql = @"
                    INSERT INTO trading_materials_required (id, trading_id, object_type, object_id, selection_type, object_value, required_quantity, created_at)
                    VALUES (@Id, @TradingId, @ObjectType, @ObjectId, @SelectionType, @ObjectValue, @RequiredQuantity, NOW());";

                await using var cmd = new MySqlCommand(insertReqSql, connection, transaction);
                cmd.Parameters.AddWithValue("@Id", reqId);
                cmd.Parameters.AddWithValue("@TradingId", tradingId);
                cmd.Parameters.AddWithValue("@ObjectType", req.ObjectType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ObjectId", req.ObjectId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SelectionType", req.SelectionType ?? "SPECIFIC");
                cmd.Parameters.AddWithValue("@ObjectValue", req.ObjectValue);
                cmd.Parameters.AddWithValue("@RequiredQuantity", req.RequiredQuantity);

                await cmd.ExecuteNonQueryAsync();
            }
        }

        if (producedMaterials != null)
        {
            foreach (var prod in producedMaterials)
            {
                string prodId = string.IsNullOrWhiteSpace(prod.Id) ? Guid.NewGuid().ToString() : prod.Id;
                string insertProdSql = @"
                    INSERT INTO trading_materials_produced (id, trading_id, object_type, object_id, selection_type, object_value, produced_quantity, created_at)
                    VALUES (@Id, @TradingId, @ObjectType, @ObjectId, @SelectionType, @ObjectValue, @ProducedQuantity, NOW());";

                await using var cmd = new MySqlCommand(insertProdSql, connection, transaction);
                cmd.Parameters.AddWithValue("@Id", prodId);
                cmd.Parameters.AddWithValue("@TradingId", tradingId);
                cmd.Parameters.AddWithValue("@ObjectType", prod.ObjectType ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@ObjectId", prod.ObjectId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SelectionType", prod.SelectionType ?? "SPECIFIC");
                cmd.Parameters.AddWithValue("@ObjectValue", prod.ObjectValue);
                cmd.Parameters.AddWithValue("@ProducedQuantity", prod.ProducedQuantity);

                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}