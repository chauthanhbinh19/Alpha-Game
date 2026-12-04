using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using MySqlConnector;
using UnityEngine;

namespace Game.Editor.Database
{
    internal sealed class SeederFile
    {
        public string Name { get; set; }
        public string FilePath { get; set; }
        public long Length { get; set; }

        public bool IsEmpty
        {
            get { return Length == 0; }
        }
    }

    internal static class SeederRunner
    {
        private const string SeederTableName = "schema_seeders";

        private static string SeederDirectory
        {
            get { return Path.Combine(Application.dataPath, "Scripts", "Database", "Seeders"); }
        }

        public static List<SeederFile> ReadSeeders()
        {
            if (!Directory.Exists(SeederDirectory))
                throw new DirectoryNotFoundException("Seeder folder not found: " + SeederDirectory);

            return Directory.GetFiles(SeederDirectory, "*.sql", SearchOption.TopDirectoryOnly)
                .Select(path => new SeederFile
                {
                    Name = Path.GetFileName(path),
                    FilePath = path,
                    Length = new FileInfo(path).Length
                })
                .OrderBy(seeder => GetSequence(seeder.Name))
                .ThenBy(seeder => seeder.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static List<string> ApplyPendingSeeders()
        {
            List<SeederFile> seeders = ReadSeeders();
            if (!seeders.Any(seeder => !seeder.IsEmpty))
                return new List<string>();

            var appliedSeeders = new List<string>();
            using (var connection = new MySqlConnection(DatabaseConfig.ConnectionString))
            {
                connection.Open();
                EnsureSeederTable(connection);

                Dictionary<string, string> applied = ReadAppliedSeeders(connection);
                foreach (SeederFile seeder in seeders)
                {
                    string checksum = CalculateChecksum(seeder.FilePath);
                    string appliedChecksum;
                    if (applied.TryGetValue(seeder.Name, out appliedChecksum))
                    {
                        if (!string.Equals(appliedChecksum, checksum, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "Applied seeder was changed: " + seeder.Name
                                + ". Create a new seeder instead.");
                        }

                        continue;
                    }

                    if (seeder.IsEmpty)
                        continue;

                    using (MySqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            const int maxBatchStatements = 100;
                            const int maxBatchLength = 1000000;
                            var batch = new StringBuilder();
                            int statementNumber = 0;
                            int batchStart = 1;
                            int batchStatementCount = 0;

                            using (var reader = new StreamReader(seeder.FilePath, Encoding.UTF8, true))
                            {
                                foreach (string statement in SplitStatements(reader))
                                {
                                    statementNumber++;
                                    string commandText = statement + ";" + Environment.NewLine;
                                    if (batchStatementCount > 0
                                        && (batchStatementCount >= maxBatchStatements
                                            || batch.Length + commandText.Length > maxBatchLength))
                                    {
                                        ExecuteBatch(
                                            connection,
                                            transaction,
                                            seeder.Name,
                                            batch.ToString(),
                                            batchStart,
                                            statementNumber - 1);
                                        batch.Length = 0;
                                        batchStart = statementNumber;
                                        batchStatementCount = 0;
                                    }

                                    batch.Append(commandText);
                                    batchStatementCount++;
                                }
                            }

                            if (batchStatementCount > 0)
                            {
                                ExecuteBatch(
                                    connection,
                                    transaction,
                                    seeder.Name,
                                    batch.ToString(),
                                    batchStart,
                                    statementNumber);
                            }

                            RecordAppliedSeeder(connection, transaction, seeder.Name, checksum);
                            transaction.Commit();
                        }
                        catch (Exception exception)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception rollbackException)
                            {
                                throw new AggregateException(
                                    "Seeder failed and its transaction could not be rolled back: " + seeder.Name,
                                    exception,
                                    rollbackException);
                            }

                            throw;
                        }
                    }

                    appliedSeeders.Add(seeder.Name);
                }
            }

            return appliedSeeders;
        }

        private static void EnsureSeederTable(MySqlConnection connection)
        {
            const string sql = @"
                CREATE TABLE IF NOT EXISTS `schema_seeders` (
                    `file_name` VARCHAR(255) NOT NULL PRIMARY KEY,
                    `checksum` CHAR(64) NOT NULL,
                    `applied_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
                )";

            using (var command = new MySqlCommand(sql, connection))
                command.ExecuteNonQuery();
        }

        private static Dictionary<string, string> ReadAppliedSeeders(MySqlConnection connection)
        {
            var applied = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT `file_name`, `checksum` FROM `" + SeederTableName + "`";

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

        private static void RecordAppliedSeeder(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string fileName,
            string checksum)
        {
            const string sql = @"
                INSERT INTO `schema_seeders` (`file_name`, `checksum`)
                VALUES (@fileName, @checksum)";

            using (var command = new MySqlCommand(sql, connection))
            {
                command.Transaction = transaction;
                command.Parameters.AddWithValue("@fileName", fileName);
                command.Parameters.AddWithValue("@checksum", checksum);
                command.ExecuteNonQuery();
            }
        }

        private static string CalculateChecksum(string filePath)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                using (FileStream stream = File.OpenRead(filePath))
                {
                    byte[] hash = sha256.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", string.Empty);
                }
            }
        }

        private static int GetSequence(string fileName)
        {
            Match match = Regex.Match(fileName, @"^seed(?:er)?-(\d+)", RegexOptions.IgnoreCase);
            int sequence;
            return match.Success && int.TryParse(match.Groups[1].Value, out sequence)
                ? sequence
                : int.MaxValue;
        }

        private static void ExecuteBatch(
            MySqlConnection connection,
            MySqlTransaction transaction,
            string seederName,
            string commandText,
            int firstStatement,
            int lastStatement)
        {
            try
            {
                using (var command = new MySqlCommand(commandText, connection))
                {
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception exception)
            {
                throw new InvalidOperationException(
                    "Failed applying " + seederName
                    + " at SQL statements " + firstStatement + "-" + lastStatement + ".",
                    exception);
            }
        }

        private static IEnumerable<string> SplitStatements(TextReader reader)
        {
            var statement = new StringBuilder();
            char quote = '\0';
            bool lineComment = false;
            bool blockComment = false;
            string delimiter = ";";
            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string trimmedLine = line.Trim();
                if (quote == '\0'
                    && !lineComment
                    && !blockComment
                    && string.IsNullOrWhiteSpace(statement.ToString())
                    && trimmedLine.StartsWith("DELIMITER ", StringComparison.OrdinalIgnoreCase))
                {
                    delimiter = trimmedLine.Substring("DELIMITER ".Length).Trim();
                    if (delimiter.Length == 0)
                        throw new FormatException("A SQL DELIMITER directive cannot be empty.");

                    continue;
                }

                for (int i = 0; i < line.Length; i++)
                {
                    char current = line[i];
                    char next = i + 1 < line.Length ? line[i + 1] : '\0';

                    if (lineComment)
                    {
                        statement.Append(current);
                        continue;
                    }

                    if (blockComment)
                    {
                        statement.Append(current);
                        if (current == '*' && next == '/')
                        {
                            statement.Append(next);
                            i++;
                            blockComment = false;
                        }
                        continue;
                    }

                    if (quote != '\0')
                    {
                        statement.Append(current);
                        if (current == '\\' && i + 1 < line.Length)
                        {
                            statement.Append(line[++i]);
                        }
                        else if (current == quote)
                        {
                            if (next == quote)
                            {
                                statement.Append(next);
                                i++;
                            }
                            else
                            {
                                quote = '\0';
                            }
                        }
                        continue;
                    }

                    if (current == '-' && next == '-'
                        && (i + 2 >= line.Length || char.IsWhiteSpace(line[i + 2])))
                    {
                        statement.Append(current).Append(next);
                        i++;
                        lineComment = true;
                        continue;
                    }

                    if (current == '#')
                    {
                        statement.Append(current);
                        lineComment = true;
                        continue;
                    }

                    if (current == '/' && next == '*')
                    {
                        statement.Append(current).Append(next);
                        i++;
                        blockComment = true;
                        continue;
                    }

                    if (current == '\'' || current == '"' || current == '`')
                    {
                        quote = current;
                        statement.Append(current);
                        continue;
                    }

                    if (i + delimiter.Length <= line.Length
                        && string.Compare(
                            line,
                            i,
                            delimiter,
                            0,
                            delimiter.Length,
                            StringComparison.Ordinal) == 0)
                    {
                        string completed = statement.ToString();
                        if (HasSqlContent(completed))
                            yield return completed;

                        statement.Length = 0;
                        i += delimiter.Length - 1;
                        continue;
                    }

                    statement.Append(current);
                }

                statement.Append('\n');
                lineComment = false;
            }

            string finalStatement = statement.ToString();
            if (HasSqlContent(finalStatement))
                yield return finalStatement;
        }

        private static bool HasSqlContent(string statement)
        {
            for (int i = 0; i < statement.Length; i++)
            {
                char current = statement[i];
                char next = i + 1 < statement.Length ? statement[i + 1] : '\0';

                if (char.IsWhiteSpace(current))
                    continue;

                if (current == '-' && next == '-'
                    && (i + 2 >= statement.Length || char.IsWhiteSpace(statement[i + 2])))
                {
                    int lineEnd = statement.IndexOf('\n', i + 2);
                    if (lineEnd < 0)
                        return false;

                    i = lineEnd;
                    continue;
                }

                if (current == '#')
                {
                    int lineEnd = statement.IndexOf('\n', i + 1);
                    if (lineEnd < 0)
                        return false;

                    i = lineEnd;
                    continue;
                }

                if (current == '/' && next == '*')
                {
                    int commentEnd = statement.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    if (commentEnd < 0)
                        return false;

                    i = commentEnd + 1;
                    continue;
                }

                return true;
            }

            return false;
        }
    }
}
