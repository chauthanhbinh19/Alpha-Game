using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HISNsRepository : IHISNsRepository
{
    public async Task<HISNs> GetHISNByIdAsync(string id)
    {
        HISNs hisn = new HISNs();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = "SELECT * FROM hisns where id = @id";

                await using var selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@id", id);
                await using var reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    hisn = new HISNs{
                        Id = reader.GetStringSafe("id"),
                        Name = reader.GetStringSafe("name"),
                        BaseMultiplier = reader.GetDoubleSafe("base_multiplier"),
                        MaxLevel = reader.GetIntSafe("max_level"),
                    };
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        return hisn;
    }
    public async Task<DatabaseResponseResultDTO<HISNs>> InsertHISNAsync(HISNs hisn)
    {
        if (hisn == null || string.IsNullOrEmpty(hisn.Id))
        {
            return DatabaseResponseResultDTO<HISNs>.Failure("Dữ liệu HISN hoặc ID không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;
        string insertSQL = @"INSERT INTO hisns (id, name, base_multiplier, max_level) 
                        VALUES (@id, @name, @base_multiplier, @max_level);";

        await using MySqlConnection connection = new MySqlConnection(connectionString);
        try
        {
            await connection.OpenAsync();
            await using var command = new MySqlCommand(insertSQL, connection);

            command.Parameters.AddWithValue("@id", hisn.Id);
            command.Parameters.AddWithValue("@name", hisn.Name);
            command.Parameters.AddWithValue("@base_multiplier", hisn.BaseMultiplier);
            command.Parameters.AddWithValue("@max_level", hisn.MaxLevel);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0
                ? DatabaseResponseResultDTO<HISNs>.Inserted(hisn)
                : DatabaseResponseResultDTO<HISNs>.Failure("Thêm mới HISN thất bại.");
        }
        catch (Exception ex)
        {
            Debug.LogError("Error InsertHISN: " + ex.Message);
            return DatabaseResponseResultDTO<HISNs>.Failure("Lỗi Insert: " + ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<HISNs>> UpdateHISNAsync(HISNs hisn)
    {
        if (hisn == null || string.IsNullOrEmpty(hisn.Id))
        {
            return DatabaseResponseResultDTO<HISNs>.Failure("Dữ liệu HISN hoặc ID không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;
        string updateSQL = @"UPDATE hisns 
                        SET name = @name, 
                            base_multiplier = @base_multiplier, 
                            max_level = @max_level 
                        WHERE id = @id;";

        await using MySqlConnection connection = new MySqlConnection(connectionString);
        try
        {
            await connection.OpenAsync();
            await using var command = new MySqlCommand(updateSQL, connection);

            command.Parameters.AddWithValue("@id", hisn.Id);
            command.Parameters.AddWithValue("@name", hisn.Name);
            command.Parameters.AddWithValue("@base_multiplier", hisn.BaseMultiplier);
            command.Parameters.AddWithValue("@max_level", hisn.MaxLevel);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0
                ? DatabaseResponseResultDTO<HISNs>.Updated(hisn)
                : DatabaseResponseResultDTO<HISNs>.Failure("Không tìm thấy HISN để cập nhật.");
        }
        catch (Exception ex)
        {
            Debug.LogError("Error UpdateHISN: " + ex.Message);
            return DatabaseResponseResultDTO<HISNs>.Failure("Lỗi Update: " + ex.Message);
        }
    }
}