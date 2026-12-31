using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using UnityEngine;

public class ClassesRepository : IClassesRepository
{
    private const string SelectColumns = @"
        SELECT id, sub_type, sub_image, main_type, main_image,
               movement_range, movement_point, attack_range, attack_shape, description
        FROM classes";

    public async Task<List<Classes>> GetClassesAsync()
    {
        List<Classes> classes = new List<Classes>();

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(SelectColumns + " ORDER BY main_type, sub_type", connection);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                classes.Add(MapClasses(reader));
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
        }

        return classes;
    }

    // Trả về null nếu không tìm thấy
    public async Task<Classes> GetClassesByIdAsync(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(SelectColumns + " WHERE id = @id", connection);
            command.Parameters.AddWithValue("@id", id);

            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapClasses(reader);
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
        }

        return null;
    }

    public async Task<DatabaseResponseResultDTO<Classes>> InsertClassesAsync(Classes entity)
    {
        const string sql = @"
            INSERT INTO classes (
                id, sub_type, sub_image, main_type, main_image,
                movement_range, movement_point, attack_range, attack_shape, description
            ) VALUES (
                @id, @sub_type, @sub_image, @main_type, @main_image,
                @movement_range, @movement_point, @attack_range, @attack_shape, @description
            );";

        try
        {
            if (string.IsNullOrEmpty(entity.Id))
            {
                entity.Id = Guid.NewGuid().ToString("N");
            }

            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await using var command = new MySqlCommand(sql, connection);
            AddParameters(command, entity);
            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0
                ? DatabaseResponseResultDTO<Classes>.Inserted(entity)
                : DatabaseResponseResultDTO<Classes>.Failure();
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<Classes>.Failure($"Failed When Insert Classes: {ex.Message}");
        }
    }

    public async Task<DatabaseResponseResultDTO<Classes>> UpdateClassesAsync(Classes entity)
    {
        const string sql = @"
            UPDATE classes SET
                sub_type = @sub_type,
                sub_image = @sub_image,
                main_type = @main_type,
                main_image = @main_image,
                movement_range = @movement_range,
                movement_point = @movement_point,
                attack_range = @attack_range,
                attack_shape = @attack_shape,
                description = @description
            WHERE id = @id;";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await using var command = new MySqlCommand(sql, connection);
            AddParameters(command, entity);
            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0
                ? DatabaseResponseResultDTO<Classes>.Updated(entity)
                : DatabaseResponseResultDTO<Classes>.Failure();
        }
        catch (Exception ex)
        {
            return DatabaseResponseResultDTO<Classes>.Failure($"Failed When Update Classes: {ex.Message}");
        }
    }

    public async Task<bool> DeleteClassesAsync(string id)
    {
        if (string.IsNullOrEmpty(id)) return false;

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand("DELETE FROM classes WHERE id = @id", connection);
            command.Parameters.AddWithValue("@id", id);

            return await command.ExecuteNonQueryAsync() > 0;
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return false;
        }
    }

    private static Classes MapClasses(MySqlDataReader reader)
    {
        return new Classes
        {
            Id = reader.GetStringSafe("id"),
            SubType = reader.GetStringSafe("sub_type"),
            SubImage = reader.GetStringSafe("sub_image"),
            MainType = reader.GetStringSafe("main_type"),
            MainImage = reader.GetStringSafe("main_image"),
            MovementRange = GetInt(reader, "movement_range"),
            MovementPoint = GetInt(reader, "movement_point"),
            AttackRange = GetInt(reader, "attack_range"),
            AttackShape = reader.GetStringSafe("attack_shape"),
            Description = reader.GetStringSafe("description")
        };
    }

    private static int GetInt(MySqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
    }

    private static void AddParameters(MySqlCommand command, Classes entity)
    {
        command.Parameters.AddWithValue("@id", entity.Id ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@sub_type", entity.SubType ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@sub_image", entity.SubImage ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@main_type", entity.MainType ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@main_image", entity.MainImage ?? (object)DBNull.Value);
        command.Parameters.AddWithValue("@movement_range", entity.MovementRange);
        command.Parameters.AddWithValue("@movement_point", entity.MovementPoint);
        command.Parameters.AddWithValue("@attack_range", entity.AttackRange);
        command.Parameters.AddWithValue("@attack_shape", entity.AttackShape ?? "RHOMBUS");
        command.Parameters.AddWithValue("@description", entity.Description ?? (object)DBNull.Value);
    }
}