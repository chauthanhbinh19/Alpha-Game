using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
public class CurrenciesRepository : ICurrenciesRepository
{
    public async Task<List<Currencies>> GetCurrencyListAsync()
    {
        List<Currencies> currencies = new List<Currencies>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = "SELECT * FROM currencies";

                await using (var selectCommand = new MySqlCommand(selectSQL, connection))
                await using (var reader = await selectCommand.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        Currencies currency = new Currencies
                        {
                            Id = reader.GetStringSafe("id"),
                            Name = reader.GetStringSafe("name"),
                            Image = reader.GetStringSafe("image"),
                        };

                        currencies.Add(currency);
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return currencies;
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertCurrencyAsync(Currencies currency)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string insertSQL = @"
                INSERT INTO currencies (
                    id,
                    name,
                    code_name,
                    availability_type,
                    image
                )
                VALUES (
                    @id,
                    @name,
                    @code_name,
                    @availability_type,
                    @image
                );";

                await using (var command = new MySqlCommand(insertSQL, connection))
                {
                    command.Parameters.AddWithValue("@id", currency.Id);
                    command.Parameters.AddWithValue("@name", currency.Name);
                    command.Parameters.AddWithValue("@code_name", (object)currency.CodeName ?? DBNull.Value);
                    command.Parameters.AddWithValue("@availability_type", currency.AvailabilityType ?? "Normal");
                    command.Parameters.AddWithValue("@image", currency.Image);

                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    if (rowsAffected > 0)
                        return DatabaseResponseResultDTO<bool>.Inserted(true);

                    return DatabaseResponseResultDTO<bool>.Failure();
                }
            }
            catch (MySqlException ex)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Error inserting currency: " + ex.Message);
            }
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrencyAsync(Currencies currency)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"
                UPDATE currencies
                SET
                    name = @name,
                    code_name = @code_name,
                    availability_type = @availability_type,
                    image = @image
                WHERE id = @id;";

                await using (var command = new MySqlCommand(updateSQL, connection))
                {
                    command.Parameters.AddWithValue("@id", currency.Id);
                    command.Parameters.AddWithValue("@name", currency.Name);
                    command.Parameters.AddWithValue("@code_name", (object)currency.CodeName ?? DBNull.Value);
                    command.Parameters.AddWithValue("@availability_type", currency.AvailabilityType ?? "Normal");
                    command.Parameters.AddWithValue("@image", currency.Image);

                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    if (rowsAffected > 0)
                        return DatabaseResponseResultDTO<bool>.Updated(true);

                    return DatabaseResponseResultDTO<bool>.Failure("Currency not found or no changes detected.");
                }
            }
            catch (MySqlException ex)
            {
                return DatabaseResponseResultDTO<bool>.Failure("Error updating currency: " + ex.Message);
            }
        }
    }
    public async Task<Currencies> GetCurrencyByIdAsync(string id)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (var connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT *
                FROM currencies
                WHERE id = @id
                LIMIT 1;";

                await using (var command = new MySqlCommand(selectSQL, connection))
                {
                    command.Parameters.AddWithValue("@id", id);

                    await using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Currencies
                            {
                                Id = reader.GetStringSafe("id"),
                                Name = reader.GetStringSafe("name"),
                                CodeName = reader.GetStringSafe("code_name"),
                                AvailabilityType = reader.GetStringSafe("availability_type"),
                                Image = reader.GetStringSafe("image")
                            };
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error getting currency by ID: " + ex.Message);
            }
        }

        return null;
    }
}