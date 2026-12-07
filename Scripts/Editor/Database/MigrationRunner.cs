using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MySqlConnector;
using UnityEngine;

namespace Game.Editor.Database
{
    internal sealed class MigrationFile
    {
        public string Name { get; set; }
        public string Sql { get; set; }

        public bool IsEmpty
        {
            get { return string.IsNullOrWhiteSpace(Sql); }
        }
    }

    internal static class MigrationRunner
    {
        private const string MigrationTableName = "schema_migrations";

        private static string MigrationDirectory
        {
            get { return Path.Combine(Application.dataPath, "Scripts", "Database", "Migrations"); }
        }

        public static List<MigrationFile> ReadMigrations()
        {
            if (!Directory.Exists(MigrationDirectory))
                throw new DirectoryNotFoundException("Migration folder not found: " + MigrationDirectory);

            return Directory.GetFiles(MigrationDirectory, "*.sql", SearchOption.TopDirectoryOnly)
                .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                .Select(path => new MigrationFile
                {
                    Name = Path.GetFileName(path),
                    Sql = File.ReadAllText(path)
                })
                .ToList();
        }

        public static List<string> ApplyPendingMigrations(Action<string> onMigrationApplied = null)
        {
            List<MigrationFile> migrations = ReadMigrations();
            if (!migrations.Any(migration => !migration.IsEmpty))
                return new List<string>();

            var appliedMigrations = new List<string>();
            var connectionStringBuilder =
                new MySqlConnectionStringBuilder(DatabaseConfig.ConnectionString)
                {
                    AllowUserVariables = true
                };
            using (var connection = new MySqlConnection(connectionStringBuilder.ConnectionString))
            {
                connection.Open();
                EnsureMigrationTable(connection);

                Dictionary<string, string> applied = ReadAppliedMigrations(connection);
                foreach (MigrationFile migration in migrations)
                {
                    string checksum = CalculateChecksum(migration.Sql);
                    string appliedChecksum;
                    if (applied.TryGetValue(migration.Name, out appliedChecksum))
                    {
                        if (!string.Equals(appliedChecksum, checksum, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "Applied migration was changed: " + migration.Name
                                + ". Create a new migration instead.");
                        }

                        continue;
                    }

                    if (migration.IsEmpty)
                        continue;

                    try
                    {
                        using (var command = new MySqlCommand(migration.Sql, connection))
                            command.ExecuteNonQuery();

                        RecordAppliedMigration(connection, migration.Name, checksum);
                    }
                    catch (Exception exception)
                    {
                        throw new InvalidOperationException(
                            "Failed applying migration: " + migration.Name + ".",
                            exception);
                    }

                    appliedMigrations.Add(migration.Name);
                    if (onMigrationApplied != null)
                        onMigrationApplied(migration.Name);
                }
            }

            return appliedMigrations;
        }

        private static void EnsureMigrationTable(MySqlConnection connection)
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS `schema_migrations` (
                    `file_name` VARCHAR(255) NOT NULL PRIMARY KEY,
                    `checksum` CHAR(64) NOT NULL,
                    `applied_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                )";

            using (var command = new MySqlCommand(sql, connection))
                command.ExecuteNonQuery();
        }

        private static Dictionary<string, string> ReadAppliedMigrations(MySqlConnection connection)
        {
            var applied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT `file_name`, `checksum` FROM `" + MigrationTableName + "`";

            using (var command = new MySqlCommand(sql, connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string fileName = reader.GetString(reader.GetOrdinal("file_name"));
                    string checksum = reader.GetString(reader.GetOrdinal("checksum"));
                    applied.Add(fileName, checksum);
                }
            }

            return applied;
        }

        private static void RecordAppliedMigration(
            MySqlConnection connection,
            string fileName,
            string checksum)
        {
            const string sql = @"
                INSERT INTO `schema_migrations` (`file_name`, `checksum`)
                VALUES (@fileName, @checksum)";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@fileName", fileName);
                command.Parameters.AddWithValue("@checksum", checksum);
                command.ExecuteNonQuery();
            }
        }

        private static string CalculateChecksum(string sql)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(sql));
                return BitConverter.ToString(hash).Replace("-", string.Empty);
            }
        }
    }
}
